using Newtonsoft.Json;
using S7.Net;
using SqlSugar;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
// 新加tcp服务器 20260113
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Account;
using ViewModels.Base;
using ViewModels.communicate;
using ViewModels.Log;
using ViewModels.MESCom;
using ViewModels.S7Client;
using ViewModels.SQL;
using static System.Net.WebRequestMethods;


namespace ViewModels.MainWindow
{

    /// <summary>
    /// 主函数，补充业务代码
    /// </summary>
    public  class ViewModel : NotifyBase
    {
        /*private  string loginUserName { get; set; } = "789";
        /// <summary>
        /// 登录用户名
        /// </summary>
        public string LoginUserName
        {
            get
            {
                return loginUserName;
            }
            set
            {
                loginUserName = value;
                Notify("LoginUserName");
            }

        }*/
        private MESCom.ViewModel MESCom = new MESCom.ViewModel();
        private communicate.communicateSQL in_communicate = new communicate.communicateSQL();
        LogAdd add = new LogAdd();
        private S7Client.ViewModel S7Client = new S7Client.ViewModel();
        private SQL.SqlServerClient sqlSugarClient = new SqlServerClient();


        // ====================== 新增：TCP服务端核心字段 ======================
        private TcpListener _tcpListener = null;  
        private bool _isTcpListening = false;     
        private const int TcpListenPort = 9999;

        // 新增：定义线程安全的历史记录缓存（静态，全局唯一）
        private static readonly ConcurrentDictionary<string, DateTime> _barrelIdHistory = new ConcurrentDictionary<string, DateTime>();
        private const int DuplicateCheckMinutes = 5; // 5分钟查重窗口
        // 新增：定义与JSON结构匹配的实体类（用于解析tid字段）
        private class RfidData
        {
            public string bid { get; set; }
            public string epc { get; set; }
            public double frequency { get; set; }
            public int[] pc { get; set; }
            public int readCnt { get; set; }
            public string rssi { get; set; }
            public string tid { get; set; } // 核心：需要提取的tid字段
            public string u8Tid { get; set; }
        }

        ///

        // ===================================================================

        public ViewModel()
        {
            //LoginUserName = UserModelStatic.LoginUserName;


            Thread thread = new Thread(threadfunc);
            thread.Name = nameof(threadfunc);
            thread.Start();
            /// <summary>
            /// 通讯进程
            /// </summary>
            void threadfunc()
            {
                while (true)
                {

                    MESCom.checkRFID();
                    Thread.Sleep(100);
                    //Thread.Sleep(TimeSpan.FromSeconds(5));
                }

            }

            Thread thread1 = new Thread(threadfunc1);
            thread1.Name = nameof(threadfunc1);
            thread1.Start();
            /// <summary>
            /// 通讯进程
            /// </summary>
            void threadfunc1()
            {
                while (true)
                {

                    MESCom.connectPLC();

                    MESCom.PressUpdateMes();

                    MESCom.RinseUpdateMes();

                    Thread.Sleep(10000);
                    //Thread.Sleep(TimeSpan.FromSeconds(5));
                }

            }

            // ====================== 新增：启动TCP监听线程 ======================
            Thread tcpListenerThread = new Thread(StartTcpServerLoop);
            tcpListenerThread.Name = "TCP服务端监听线程";
            tcpListenerThread.IsBackground = true; // 后台线程，避免阻塞程序退出
            tcpListenerThread.Start();
            // ===================================================================



            //  code add by czq 20251218

            const int baseUpdateStartByte = 24;   // G1站 update 结构的起始字节
            const int stationOffset = 102;        // 每个站之间的字节偏移量
            const int dataAreaOffset = 6;         // Data结构在update结构之后的偏移量 (30 - 24 = 6)



            /// <summary>
            /// 查询PLC点位并写入数据库进程
            /// </summary>
            void CheckPlcFlagsSendData2SqlServer()
            {
                // 建议将 LogAdd 实例化放在循环外部，避免重复创建
                LogAdd add = new LogAdd();

                while (true)
                {
                    Thread.Sleep(100);
                    try
                    {
                        S7Client.connectPLC();
                    }
                    catch (Exception ex)
                    {
                        add.textLogAdd($"连接PLC失败: {ex.Message}");
                        // 如果连接失败，跳过本次循环，等待下一次重试
                        continue;
                    }

                    // 检查上线的标志位,并且进行数据上传操作
                    if (S7Client.CheckPlcUpdateFlags("DB92.DBX0.0"))
                    {
                        GlobalData.Model.RFIDModel.currentDataNums = "检测到桶上线";
                        add.textLogAdd("上线:  检测到桶上线");
                        string processName = "上线任务";
                        S7Client.writebool(true, "DB92.DBX0.1");
                        try
                        {
                            string targetBarrelID = S7Client.ReadS7String(DataType.DataBlock, 92, 6, 12);//获取上线的桶号

                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                add.textLogAdd("上线:  从PLC读取的桶号为空。");
                                throw new Exception("上线:  从PLC读取的桶号为空。");
                            }

                            // 创建一个Data 对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                BarrelWeight = S7Client.StringToDecimal(S7Client.ReadS7String(DataType.DataBlock, 92, 18, 6), '.', true), //获取桶皮重
                                ProductCode = S7Client.ReadS7String(DataType.DataBlock, 92, 26, 16),//产品编号
                                WashState = S7Client.ReadS7String(DataType.DataBlock, 92, 44, 2),//桶状态
                                RinseTimes = S7Client.StringToInt(S7Client.ReadS7String(DataType.DataBlock, 92, 48, 2)),//润洗次数
                                OnlineTime = DateTime.Now, //时间戳
                                BarrelLiquidWeight = S7Client.ReadS7Real(92, 64), // 毛重
                                LiquidWeight = S7Client.ReadS7Real(92, 68), // 净重
                            };
                            bool isSuccess = sqlSugarClient.InsertProduceData(dataToUpdate);

                            if (isSuccess)
                            {
                                S7Client.writebool(false, "DB92.DBX0.1");
                                S7Client.writebool(true, "DB92.DBX0.2");
                                add.textLogAdd($"上线:  成功获取上线{processName}。桶号: {targetBarrelID}");
                                GlobalData.Model.RFIDModel.currentDataNums = ($"上线:  成功获取上线{processName}。桶号: {targetBarrelID}");
                                if (S7Client.CheckPlcUpdateFlags("DB92.DBX0.3"))
                                {
                                    add.textLogAdd($"上线: 查询doneack = true 将done改成false");
                                    S7Client.writebool(false, "DB92.DBX0.2");
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB92.DBX0.3"))
                                {
                                    add.textLogAdd($"上线第二次查询: 查询doneack = true 将done改成false");
                                    S7Client.writebool(false, "DB92.DBX0.2");
                                }

                            }
                            else
                            {
                                GlobalData.Model.RFIDModel.currentDataNums = ($"失败：{processName}上线: 处理未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                add.textLogAdd($"失败：{processName}上线: 处理未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                        }
                    }

                    // 检查压残工位1的标志位,并且进行数据上传操作
                    if (S7Client.CheckPlcUpdateFlags("DB91.DBX0.0")) // 检查 "请求上传" (request) 标志位
                    {
                        string processName = "压残工位1数据上传";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                        GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                        try
                        {
                            // 从PLC中读取所有需要的数据
                            string targetBarrelID = S7Client.ReadS7String(DataType.DataBlock, 91, 8, 12); // 获取压残的桶号 (String[10] at Byte 8)
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                GlobalData.Model.RFIDModel.currentDataNums = ("从PLC读取的桶号为空，无法进行数据库更新。");
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            int pressOutStation = S7Client.ReadInt(DataType.DataBlock, 91, 6); // 压残站号 
                            decimal pressBeforePush = S7Client.ReadS7Real(91, 20); // 压残前压力 
                            long pressOutTime = S7Client.ReadLInt(DataType.DataBlock, 91, 24); // 压残时长 
                            decimal pressAfterPush = S7Client.ReadS7Real(91, 32); // 压残后压力 
                            string pressOutProcessFault = S7Client.ReadS7String(DataType.DataBlock, 91, 36, 2); // 压残流程错误

                            // 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                PressOutStation = pressOutStation,
                                PressBeforePush = pressBeforePush,
                                PressOutTime = (float)pressOutTime, // 假设数据库字段是float
                                PressAfterPush = pressAfterPush,
                                PressFaultCode = S7Client.StringToInt(pressOutProcessFault), // 将错误字符串转为数字int
                                PressUpdateTime = DateTime.Now, // 由MES系统记录上传时间
                            };

                            // 更新数据库
                            bool isSuccess = sqlSugarClient.UpdatePressDataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                GlobalData.Model.RFIDModel.currentDataNums = ($"成功完成{processName}。桶号: {targetBarrelID}压残数据更新数据库");
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                                //向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX0.2", true); // 置位 "上传完成" (done) 标志位
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX0.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX0.2", false);
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX0.3"))
                                {
                                    add.textLogAdd($": {processName} 第二次查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX0.2", false);
                                }
                            }
                            else
                            {
                                GlobalData.Model.RFIDModel.currentDataNums = ($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                //向PLC写回失败结果
                                S7Client.WriteUpdataState("DB91.DBX0.1", true); // 置位 "上传错误" (error) 标志位
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                            // 如果发生异常，也向PLC写回错误标志
                            try
                            {
                                S7Client.WriteUpdataState("DB91.DBX0.1", true); // 置位 "上传错误" (error) 标志位
                            }
                            catch (Exception writeEx)
                            {
                                add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                            }
                        }
                    }

                    // 检查压残工位2的标志位,并且进行数据上传操作
                    if (S7Client.CheckPlcUpdateFlags("DB91.DBX40.0")) // 检查 "请求上传" (request) 标志位
                    {
                        string processName = "压残工位2数据上传";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                        GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            string targetBarrelID = S7Client.ReadS7String(DataType.DataBlock, 91, 8, 12); // 获取压残的桶号 (String[10] at Byte 8)

                            // 为了代码健壮性，检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            int pressOutStation = S7Client.ReadInt(DataType.DataBlock, 91, 46); // 压残站号 
                            decimal pressBeforePush = S7Client.ReadS7Real(91, 60); // 压残前压力 
                            long pressOutTime = S7Client.ReadLInt(DataType.DataBlock, 91, 64); // 压残时长 
                            decimal pressAfterPush = S7Client.ReadS7Real(91, 72); // 压残后压力 
                            string pressOutProcessFault = S7Client.ReadS7String(DataType.DataBlock, 91, 76, 2); // 压残流程错误

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                PressOutStation = pressOutStation,
                                PressBeforePush = pressBeforePush,
                                PressOutTime = (float)pressOutTime, // 假设数据库字段是float
                                PressAfterPush = pressAfterPush,
                                PressFaultCode = S7Client.StringToInt(pressOutProcessFault), // 将错误字符串转为数字
                                PressUpdateTime = DateTime.Now, // 由MES系统记录上传时间
                            };

                            // 更新数据库
                            bool isSuccess = sqlSugarClient.UpdatePressDataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                                //向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX40.2", true); // 置位 "上传完成" (done) 标志位
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX40.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX40.2", false); // 置位 "上传完成" (done) 标志位
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX40.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX40.2", false); // 置位 "上传完成" (done) 标志位
                                }
                            }
                            else
                            {
                                add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                //向PLC写回失败结果
                                S7Client.WriteUpdataState("DB91.DBX40.1", true); // 置位 "上传错误" (error) 标志位
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                            // 如果发生异常，也向PLC写回错误标志
                            try
                            {
                                S7Client.WriteUpdataState("DB91.DBX40.1", true); // 置位 "上传错误" (error) 标志位
                            }
                            catch (Exception writeEx)
                            {
                                add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                            }
                        }
                    }

                    // 检查C106段运输的标志位,并且进行数据上传操作
                    if (S7Client.CheckPlcUpdateFlags("DB91.DBX80.0")) // 检查 "请求上传" (request) 标志位
                    {
                        string processName = "C106段运输数据上传";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                        GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            // 桶号 (String[10] at DB91, Byte 86)
                            string targetBarrelID = S7Client.ReadS7String(DataType.DataBlock, 91, 86, 12);

                            // 为了代码健壮性，检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            // 毛重 (Real at DB91, Byte 98)
                            decimal barrelLiquidWeightAfterPress = S7Client.ReadS7Real(91, 98);
                            // 净重 (Real at DB91, Byte 102)
                            decimal liquidWeightAfterPress = S7Client.ReadS7Real(91, 102);

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                BarrelLiquidWeightAfterPress = barrelLiquidWeightAfterPress,  // 更新毛重
                                LiquidWeightAfterPress = liquidWeightAfterPress,              // 更新净重
                                AfterPressFaultCode = 0,              // 压残错误代码
                                UpdateStateAfterPress = 1,             //修改 压残上传状态 为  1
                                UpdateTimeAfterPress = DateTime.Now // 压残后上传时间，可空

                            };

                            // 3. 调用数据库更新函数
                            bool isSuccess = sqlSugarClient.UpdateC106DataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}, 毛重: {barrelLiquidWeightAfterPress}, 净重: {liquidWeightAfterPress}");
                                // 4. 向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX80.2", true); // 置位 "上传完成" (done) 标志位
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX80.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX80.2", false); // 置位 "上传完成" (done) 标志位
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB91.DBX80.3"))
                                {
                                    add.textLogAdd($": {processName} 第二次查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB91.DBX80.2", false); // 置位 "上传完成" (done) 标志位
                                }
                            }
                            else
                            {
                                add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                // 4. 向PLC写回失败结果
                                S7Client.WriteUpdataState("DB91.DBX80.1", true); // 置位 "上传错误" (error) 标志位
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                            // 如果发生异常，也向PLC写回错误标志
                            try
                            {
                                S7Client.WriteUpdataState("DB91.DBX80.1", true); // 置位 "上传错误" (error) 标志位
                            }
                            catch (Exception writeEx)
                            {
                                add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                            }
                        }
                    }

                    // 循环检查8个润洗站的状态
                    for (int i = 0; i < 8; i++)
                    {
                        // 3. 动态计算当前站的相关地址
                        int currentStationNum = i + 1;
                        int currentUpdateStartByte = baseUpdateStartByte + i * stationOffset;
                        int currentDataStartByte = currentUpdateStartByte + dataAreaOffset;

                        string requestAddress = $"DB90.DBX{currentUpdateStartByte}.0";
                        string runAddress = $"DB90.DBX{currentUpdateStartByte}.1"; // 假设runAddress对应error
                        string doneAddress = $"DB90.DBX{currentUpdateStartByte}.2";
                        string doneAckAddress = $"DB90.DBX{currentUpdateStartByte}.3";

                        // 检查当前站的上传请求标志位
                        if (S7Client.CheckPlcUpdateFlags(requestAddress))
                        {
                            string processName = $"{currentStationNum}号清洗站数据上传";
                            add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                            GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                            try
                            {
                                // 1. 从PLC中读取所有需要的数据 (地址都基于 currentDataStartByte 计算)
                                int washStationNum = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 0);   // WashStationNum
                                string targetBarrelID = S7Client.ReadS7String(DataType.DataBlock, 90, currentDataStartByte + 2, 10); // barrelID
                                int solventType = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 14); // solventType
                                decimal pressBeforeRinse = S7Client.ReadS7Real(90, currentDataStartByte + 16); // pressBeforeRinse
                                int flushFillTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 20); // FlushFillTime
                                decimal flushMainPipeDown = S7Client.ReadS7Real(90, currentDataStartByte + 22); // FlushMainPipeDown
                                decimal flushFillFlow = S7Client.ReadS7Real(90, currentDataStartByte + 26); // FlushFillFlow
                                int flushPressInTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 30); // FlushPressInTime
                                decimal flushPress = S7Client.ReadS7Real(90, currentDataStartByte + 32); // FlushPress
                                int flushDischargeTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 36); // FlushDischargeTime
                                int flushTimes = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 38); // FlushTimes
                                int sprayFillTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 40); // SprayFillTime
                                decimal sprayMainPipeDown = S7Client.ReadS7Real(90, currentDataStartByte + 42); // SprayMainPipeDown
                                decimal sprayFillFlow = S7Client.ReadS7Real(90, currentDataStartByte + 46); // SprayFillFlow
                                decimal sprayColor = S7Client.ReadS7Real(90, currentDataStartByte + 50); // SprayColor
                                int sprayPressInTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 54); // SprayPressInTime
                                decimal sprayPress = S7Client.ReadS7Real(90, currentDataStartByte + 56); // SprayPress
                                int sprayDischargeTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 60); // SprayDischargeTime
                                int sprayTimes = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 62); // SprayTimes
                                decimal pressEnd = S7Client.ReadS7Real(90, currentDataStartByte + 64); // pressEnd
                                int processTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 68); // processTime
                                int faultCode = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 70); // faultCode

                                if (string.IsNullOrEmpty(targetBarrelID))
                                {
                                    throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                                }

                                // 2. 创建并填充数据对象
                                var dataToUpdate = new ProduceData
                                {
                                    BarrelID = targetBarrelID,
                                    WashStationNum = washStationNum,
                                    SolventType = solventType,
                                    PressBeforeRinse = pressBeforeRinse,
                                    FlushFillTime = flushFillTime,
                                    FlushMainPipeDown = flushMainPipeDown,
                                    FlushFillFlow = flushFillFlow,
                                    FlushPressInTime = flushPressInTime,
                                    FlushPress = flushPress,
                                    FlushDischargeTime = flushDischargeTime,
                                    FlushTimes = flushTimes,
                                    SprayFillTime = sprayFillTime,
                                    SprayMainPipeDown = sprayMainPipeDown,
                                    SprayFillFlow = sprayFillFlow,
                                    SprayColor = sprayColor,
                                    SprayPressInTime = sprayPressInTime,
                                    SprayPress = sprayPress,
                                    SprayDischargeTime = sprayDischargeTime,
                                    SprayTimes = sprayTimes,
                                    PressEnd = pressEnd,
                                    RinseProcessTime = processTime,
                                    RinseFaultCode = faultCode,
                                    RinseUpdateTime = DateTime.Now
                                };

                                // 3. 调用数据库更新函数
                                bool isSuccess = sqlSugarClient.UpdateRinseDataByBarrelID(targetBarrelID, dataToUpdate);

                                if (isSuccess)
                                {
                                    add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                                    S7Client.WriteUpdataState(doneAddress, true); // 置位 "done" 标志位
                                    GlobalData.Model.RFIDModel.currentDataNums = ($"成功完成{processName}。桶号: {targetBarrelID}");
                                    if (S7Client.CheckPlcUpdateFlags(doneAckAddress))
                                    {
                                        add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                        S7Client.WriteUpdataState(doneAddress, false); // 置位 "done" 标志位
                                    }
                                    if (S7Client.CheckPlcUpdateFlags(doneAckAddress))
                                    {
                                        add.textLogAdd($": {processName} 第二次查询doneack = true 将done改成false");
                                        S7Client.WriteUpdataState(doneAddress, false); // 置位 "done" 标志位
                                    }
                                }
                                else
                                {
                                    add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                    GlobalData.Model.RFIDModel.currentDataNums = ($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
                                    S7Client.WriteUpdataState(runAddress, true); // 置位 "run" 标志位 (错误)
                                }
                            }
                            catch (Exception ex)
                            {
                                add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                                try
                                {
                                    S7Client.WriteUpdataState(runAddress, true); // 置位 "run" 标志位 (错误)
                                }
                                catch (Exception writeEx)
                                {
                                    add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                                }
                            }
                        }
                    }

                    // C302 根据同一个桶号 来进行查询
                    // 检查C302段数据上传请求标志位
                    if (S7Client.CheckPlcUpdateFlags("DB29.DBX0.0")) // 检查 "request" 标志位 (DB29, Byte 0, Bit 0)
                    {
                        string processName = "C302段至立库主数据上传";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                        GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            string targetBarrelIDC302 = S7Client.ReadS7String(DataType.DataBlock, 29, 6, 10);   // 桶号
                            decimal barrelLiquidWeightAfterRinse = S7Client.ReadS7Real(29, 18);     // 润洗后毛重
                            decimal liquidWeightAfterRinse = S7Client.ReadS7Real(29, 22);           // 润洗后净重
                            int in_WeightStatesAfterRinse = 0;
                            if (barrelLiquidWeightAfterRinse != (decimal)0 && liquidWeightAfterRinse != (decimal)0)
                            {
                                in_WeightStatesAfterRinse = 1;           // 更新润洗后的重量状态 

                            }
                            else
                            {
                                in_WeightStatesAfterRinse = 0;
                            }

                            // 检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelIDC302))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelIDC302,
                                BarrelLiquidWeightAfterRinse = barrelLiquidWeightAfterRinse,  // 更新毛重
                                LiquidWeightAfterRinse = liquidWeightAfterRinse,              // 更新净重
                                AfterRinseUpdateTime = DateTime.Now,              // 更新上传时间
                                WeightStatesAfterRinse = in_WeightStatesAfterRinse,
                            };
                            // 3. 调用数据库更新函数
                            bool isSuccess = sqlSugarClient.UpdateC302DataByBarrelID(targetBarrelIDC302, dataToUpdate);
                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成润洗后{processName}。桶号: {targetBarrelIDC302}, 毛重: {barrelLiquidWeightAfterRinse}, 净重: {liquidWeightAfterRinse}");
                                GlobalData.Model.RFIDModel.currentDataNums = ($"成功完成润洗后{processName}。桶号: {targetBarrelIDC302}, 毛重: {barrelLiquidWeightAfterRinse}, 净重: {liquidWeightAfterRinse}");
                                // 4. 向PLC写回成功结果
                                S7Client.WriteUpdataState("DB29.DBX0.2", true); // 置位 "done" 标志位
                                if (S7Client.CheckPlcUpdateFlags("DB29.DBX0.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB29.DBX0.2", false); // 置位 "done" 标志位
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB29.DBX0.3"))
                                {
                                    add.textLogAdd($": {processName} 第二次查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB29.DBX0.2", false); // 置位 "done" 标志位
                                }
                            }
                            else
                            {
                                add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelIDC302}");
                                // 4. 向PLC写回失败结果
                                S7Client.WriteUpdataState("DB29.DBX0.1", true); // 置位 "error" 标志位
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                            // 如果发生异常，也向PLC写回失败结果
                            try
                            {
                                S7Client.WriteUpdataState("DB29.DBX0.1", true); // 置位 "error" 标志位
                            }
                            catch (Exception writeEx)
                            {
                                add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                                GlobalData.Model.RFIDModel.currentDataNums = ($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                            }
                        }
                    }

                    // 检查C302段数据下载请求标志位
                    if (S7Client.CheckPlcUpdateFlags("DB29.DBX26.0")) // 检查 "request" 标志位 (DB29, Byte 26, Bit 0)
                    {
                        string targetBarrelIDC302 = S7Client.ReadS7String(DataType.DataBlock, 29, 32, 10);   // 桶号
                        string processName = "C302段至立库主数据下载";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");
                        GlobalData.Model.RFIDModel.currentDataNums = ($"检测到PLC {processName}请求，开始处理...");
                        try
                        {
                            {
                                //先判断压残线的的异常情况
                                // pressOutStation
                                int in_PressFaultCode = sqlSugarClient.QueryFieldByConditionAndTodayDate<ProduceData, string, int>(
                                    conditionFieldExpr: p => p.BarrelID,    // 条件字段（string类型）
                                    conditionValue: targetBarrelIDC302,               // 条件值（与字段类型一致）
                                    timeFieldExpr: p => p.OnlineTime, // 时间字段（可空DateTime）
                                    targetFieldExpr: p => p.PressFaultCode // 目标字段（decimal类型）
                                );

                                //先判断润洗线的的异常情况
                                // pressOutStation
                                int in_RinseFaultCode = sqlSugarClient.QueryFieldByConditionAndTodayDate<ProduceData, string, int>(
                                    conditionFieldExpr: p => p.BarrelID,    // 条件字段（string类型）
                                    conditionValue: targetBarrelIDC302,               // 条件值（与字段类型一致）
                                    timeFieldExpr: p => p.OnlineTime, // 时间字段（可空DateTime）
                                    targetFieldExpr: p => p.RinseFaultCode // 目标字段（decimal类型）
                                );
                                if (in_PressFaultCode != 0)
                                {
                                    add.textLogAdd($"{processName}查询数据库有异常压残桶");
                                    GlobalData.Model.RFIDModel.currentDataNums = ($"{processName}查询数据库有异常压残桶");
                                }
                                if (in_RinseFaultCode != 0)
                                {
                                    add.textLogAdd($"{processName}查询数据库有异常润洗桶");
                                    GlobalData.Model.RFIDModel.currentDataNums = ($"{processName}查询数据库有异常润洗桶");
                                }

                                // 直接上传当前查询到的桶的异常情况
                                //pressFaultCode DB29.56.0   Int 压残异常
                                //raiseFaultCode DB29.58.0   Int 润洗异常
                                //S7Client.WriteBytes(DataType.DataBlock, 29, 56, in_PressFaultCode);
                                //S7Client.WriteClass(in_PressFaultCode, 29, 56);
                                //S7Client.WriteClass(in_PressFaultCode, 29, 58);
                                //S7Client.WriteIntToDB29_56((short)in_PressFaultCode);
                                S7Client.Write16BitDirect(in_PressFaultCode, 29, 56);
                                S7Client.Write16BitDirect(in_PressFaultCode, 29, 58);
                                S7Client.WriteString(targetBarrelIDC302, 10, 29, 44);
                                S7Client.WriteUpdataState("DB29.DBX26.2", true); // 置位 "done" 标志位
                                if (S7Client.CheckPlcUpdateFlags("DB29.DBX26.3"))
                                {
                                    add.textLogAdd($": {processName} 查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB29.DBX26.2", false); // 置位 "done" 标志位
                                }
                                if (S7Client.CheckPlcUpdateFlags("DB29.DBX26.3"))
                                {
                                    add.textLogAdd($": {processName} 第二次查询doneack = true 将done改成false");
                                    S7Client.WriteUpdataState("DB29.DBX26.2", false); // 置位 "done" 标志位
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            add.textLogAdd($"处理{processName}时发生严重错误: {ex.Message}");
                            GlobalData.Model.RFIDModel.currentDataNums = ($"处理{processName}时发生严重错误: {ex.Message}");
                            // 如果发生异常，也向PLC写回失败结果
                            try
                            {
                                S7Client.WriteUpdataState("DB29.DBX0.1", true); // 置位 "error" 标志位
                            }
                            catch (Exception writeEx)
                            {
                                add.textLogAdd($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                                GlobalData.Model.RFIDModel.currentDataNums = ($"向PLC写入{processName}错误标志时也发生错误: {writeEx.Message}");
                            }
                        }
                    }

                }
            }

            //Thread CheckPlcFlagsSendData2SqlServerThread = new Thread(CheckPlcFlagsSendData2SqlServer);
            //CheckPlcFlagsSendData2SqlServerThread.Name = nameof(CheckPlcFlagsSendData2SqlServer);
            //CheckPlcFlagsSendData2SqlServerThread.Start();
        }




             // ====================== 新增：TCP服务端核心方法 ======================
            /// <summary>
            /// TCP服务端监听主循环（后台线程执行）
            /// </summary>
        private void StartTcpServerLoop()
        {
            try
            {
                // 初始化TCP监听器，监听所有网卡的9004端口
                _tcpListener = new TcpListener(IPAddress.Any, TcpListenPort);
                _tcpListener.Start();
                _isTcpListening = true;
                add.textLogAdd($"TCP服务端已启动，监听端口：{TcpListenPort}");
                GlobalData.Model.RFIDModel.currentDataNums = $"TCP服务端已启动，监听端口：{TcpListenPort}";

                // 持续监听客户端连接（死循环，直到停止监听）
                while (_isTcpListening)
                {
                    try
                    {
                        // 等待客户端连接（阻塞，但在独立线程中，不影响主线程）
                        TcpClient client = _tcpListener.AcceptTcpClient();
                        add.textLogAdd("TCP新客户端已连接");
                        GlobalData.Model.RFIDModel.currentDataNums = "TCP新客户端已连接";

                        // 为每个客户端启动独立线程处理通信（避免阻塞监听）
                        Thread clientHandlerThread = new Thread(() => HandleTcpClient(client));
                        clientHandlerThread.Name = $"TCP客户端处理线程-{client.Client.RemoteEndPoint}";
                        clientHandlerThread.IsBackground = true;
                        clientHandlerThread.Start();
                    }
                    catch (SocketException ex)
                    {
                        // 监听器停止时会触发此异常，属于正常退出
                        if (_isTcpListening)
                        {
                            add.textLogAdd($"TCP监听异常：{ex.Message}");
                            GlobalData.Model.RFIDModel.currentDataNums = $"TCP监听异常：{ex.Message}";
                        }
                    }
                    catch (Exception ex)
                    {
                        add.textLogAdd($"TCP监听未知异常：{ex.Message}");
                        GlobalData.Model.RFIDModel.currentDataNums = $"TCP监听未知异常：{ex.Message}";
                    }
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"TCP服务端启动失败：{ex.Message}");
                GlobalData.Model.RFIDModel.currentDataNums = $"TCP服务端启动失败：{ex.Message}";
            }
            finally
            {
                // 停止监听时释放资源
                if (_tcpListener != null)
                {
                    _tcpListener.Stop();
                    add.textLogAdd("TCP服务端已停止监听");
                    GlobalData.Model.RFIDModel.currentDataNums = "TCP服务端已停止监听";
                }
            }
        }

        /// <summary>
        /// 处理单个TCP客户端的通信逻辑
        /// </summary>
        /// <param name="client">已连接的TCP客户端</param>
        private void HandleTcpClient(TcpClient client)
        {
            NetworkStream networkStream = null;
            try
            {
                networkStream = client.GetStream();
                byte[] buffer = new byte[1024]; // 数据接收缓冲区

                // 持续接收该客户端的数据
                while (_isTcpListening && client.Connected)
                {
                    // 检查流是否有可读数据，避免阻塞
                    if (!networkStream.DataAvailable)
                    {
                        Thread.Sleep(10); // 短暂休眠，降低CPU占用
                        continue;
                    }

                    // 读取客户端发送的数据
                    int bytesRead = networkStream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0)
                    {
                        // 客户端断开连接
                        add.textLogAdd("TCP客户端已断开连接");
                        GlobalData.Model.RFIDModel.currentDataNums = "TCP客户端已断开连接";
                        break;
                    }

                    // 1. 读取完整的JSON字符串
                    string receivedJson = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                    add.textLogAdd($"TCP收到JSON数据：{receivedJson}");

                    string tidHex = string.Empty;
                    string asciiResult = string.Empty;
                    try
                    {
                        // 2. 解析JSON，提取tid字段的值
                        RfidData rfidData = JsonConvert.DeserializeObject<RfidData>(receivedJson);
                        if (rfidData != null && !string.IsNullOrEmpty(rfidData.tid))
                        {
                            tidHex = rfidData.tid;
                            add.textLogAdd($"从JSON中提取的TID十六进制：{tidHex}");

                            // 3. 将tid的十六进制字符串转换为ASCII
                            asciiResult = ConvertHexStringToAscii(tidHex);
                            add.textLogAdd($"TID转ASCII结果：{asciiResult}");

                            // ====================== 新增：5分钟内查重逻辑 ======================
                            // 第一步：清理超过5分钟的过期记录（避免内存泄漏）
                            var expiredKeys = _barrelIdHistory
                                .Where(kvp => DateTime.Now - kvp.Value > TimeSpan.FromMinutes(DuplicateCheckMinutes))
                                .Select(kvp => kvp.Key)
                                .ToList();
                            foreach (var key in expiredKeys)
                            {
                                _barrelIdHistory.TryRemove(key, out _);
                                add.textLogAdd($"清理过期桶号记录：{key}（超过{DuplicateCheckMinutes}分钟）");
                            }

                            // 第二步：检查当前桶号是否在5分钟内重复
                            if (_barrelIdHistory.ContainsKey(asciiResult))
                            {
                                // 重复：记录日志，不更新全局变量
                                add.textLogAdd($"【重复检测】桶号{asciiResult}在{DuplicateCheckMinutes}分钟内已出现，跳过更新");
                                GlobalData.Model.RFIDModel.currentDataNums = $"【重复】{asciiResult}（5分钟内已存在）";

                                // 跟plc交互
                                // 第一步：确保PLC连接正常
                                try
                                {
                                    S7Client.connectPLC();
                                }
                                catch (Exception ex){
                                    add.textLogAdd($"连接PLC失败: {ex.Message}");
                                    // 如果连接失败，跳过本次循环，等待下一次重试
                                    continue;
                                }

                                // 第二步：向PLC置位「重复标志位」（告知PLC桶号重复）
                                S7Client.writebool(true, "DB87.DBX328.2");
                            }
                            else
                            {
                                // 不重复：添加到历史记录，更新全局变量
                                _barrelIdHistory.TryAdd(asciiResult, DateTime.Now);
                                add.textLogAdd($"【首次检测】桶号{asciiResult}已加入5分钟查重缓存");

                                // 跟plc交互
                                // 第一步：确保PLC连接正常
                                try
                                {
                                    S7Client.connectPLC();
                                }
                                catch (Exception ex)
                                {
                                    add.textLogAdd($"连接PLC失败: {ex.Message}");
                                    // 如果连接失败，跳过本次循环，等待下一次重试
                                    continue;
                                }
                                // 发送当前扫码的桶号
                                S7Client.WriteString(asciiResult, 10, 87, 72);
                                //发送成功按钮
                                S7Client.writebool(true, "DB87.DBX328.0");
                                //接收完成信号
                                if (S7Client.CheckPlcUpdateFlags("DB87.DBX328.1"))
                                {
                                    // 置位
                                    S7Client.writebool(false, "DB87.DBX328.1");
                                }

                                GlobalData.Model.RFIDModel.currentBarrelNum = asciiResult;
                                GlobalData.Model.RFIDModel.currentDataNums = asciiResult;
                            }
                        }
                        else
                        {
                            add.textLogAdd("JSON解析成功，但tid字段为空或不存在");
                            GlobalData.Model.RFIDModel.currentDataNums = "未提取到有效TID数据";
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        // JSON解析失败的异常处理
                        add.textLogAdd($"JSON解析失败：{jsonEx.Message}，使用原始数据");
                        GlobalData.Model.RFIDModel.currentDataNums = $"TCP收到数据：{receivedJson}";
                    }
                    catch (Exception convertEx)
                    {
                        // TID转ASCII失败的异常处理
                        add.textLogAdd($"TID转ASCII失败：{convertEx.Message}，TID原始值：{tidHex}");
                        GlobalData.Model.RFIDModel.currentDataNums = $"TID原始值：{tidHex}（转换失败）";
                    }

                    // 可选：向客户端发送响应（包含解析和转换结果）
                    string response = BuildResponse(receivedJson, tidHex, asciiResult);
                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    networkStream.Write(responseBytes, 0, responseBytes.Length);
                }
            }
            catch (IOException ex)
            {
                add.textLogAdd($"TCP客户端通信异常：{ex.Message}");
                GlobalData.Model.RFIDModel.currentDataNums = $"TCP客户端通信异常：{ex.Message}";
            }
            catch (Exception ex)
            {
                add.textLogAdd($"TCP客户端处理异常：{ex.Message}");
                GlobalData.Model.RFIDModel.currentDataNums = $"TCP客户端处理异常：{ex.Message}";
            }
            finally
            {
                // 释放客户端资源
                networkStream?.Dispose();
                client?.Close();
                client?.Dispose();
            }
        }


        /// <summary>
        /// 构建向TCP客户端返回的响应信息
        /// </summary>
        private string BuildResponse(string originalJson, string tidHex, string asciiResult)
        {
            if (string.IsNullOrEmpty(tidHex))
            {
                return $"服务端已接收JSON：{originalJson}（未提取到TID）";
            }
            if (string.IsNullOrEmpty(asciiResult))
            {
                return $"服务端已接收JSON，提取TID：{tidHex}（ASCII转换失败）";
            }
            return $"服务端已处理：原始JSON={originalJson}，提取TID={tidHex}，ASCII结果={asciiResult}";
        }


        /// <summary>
        /// 将十六进制字符串转换为ASCII字符
        /// </summary>
        /// <param name="hexString">待转换的十六进制字符串（无空格、长度为偶数）</param>
        /// <returns>转换后的ASCII字符串</returns>
        static string ConvertHexStringToAscii(string hexString)
        {
            // 验证输入：不能为空且长度为偶数（每2个字符对应1个字节）
            if (string.IsNullOrEmpty(hexString))
                throw new ArgumentNullException(nameof(hexString), "十六进制字符串不能为空");
            if (hexString.Length % 2 != 0)
                throw new ArgumentException("十六进制字符串长度必须为偶数", nameof(hexString));

            // 存储转换后的字节数组
            byte[] byteArray = new byte[hexString.Length / 2];

            // 逐2个字符拆分，转换为字节
            for (int i = 0; i < hexString.Length; i += 2)
            {
                // 截取2个字符（1个字节的十六进制表示）
                string hexByte = hexString.Substring(i, 2);
                // 将十六进制字符串转为字节
                byteArray[i / 2] = Convert.ToByte(hexByte, 16);
            }

            // 将字节数组转换为ASCII字符串
            return Encoding.ASCII.GetString(byteArray);
        }



        /// <summary>
        /// 停止TCP服务端（可外部调用，比如程序退出时）
        /// </summary>
        public void StopTcpServer()
        {
            _isTcpListening = false;
            if (_tcpListener != null)
            {
                _tcpListener.Stop(); // 停止监听器，触发AcceptTcpClient的异常，退出监听循环
            }
        }
        // ===================================================================

    }

}
