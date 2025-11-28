using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Account;
using ViewModels.Base;
using ViewModels.MESCom;
using ViewModels.communicate;
using ViewModels.Log;
using static System.Net.WebRequestMethods;
using S7.Net;
using SqlSugar;
using ViewModels.SQL;
using ViewModels.S7Client;
namespace ViewModels.MainWindow
{

    /// <summary>
    /// 主函数，补充业务代码
    /// </summary>
    public  class ViewModel : NotifyBase
    {
        private  string loginUserName { get; set; } = "789";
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

        }
        private MESCom.ViewModel MESCom = new MESCom.ViewModel();
        private communicate.communicateSQL in_communicate = new communicate.communicateSQL();
        LogAdd add = new LogAdd();
        private S7Client.ViewModel S7Client = new S7Client.ViewModel();
        private SQL.SqlServerClient sqlSugarClient = new SqlServerClient();
        public ViewModel()
        {
            LoginUserName = UserModelStatic.LoginUserName;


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
                        string processName = "上线任务";
                        try
                        {
                            string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 92, 6, 10);//获取上线的桶号

                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空。");
                            }

                            // 创建一个Data 对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                LiquidWeight = S7Client.ReadReal(DataType.DataBlock, 92, 68), // 净重
                                PressUpdateTime = DateTime.Now, //时间戳
                            };
                            bool isSuccess = sqlSugarClient.InsertProduceData(dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                            }
                            else
                            {
                                add.textLogAdd($"失败：{processName}处理未找到记录或数据库操作失败。桶号: {targetBarrelID}");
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

                        try
                        {
                            // 从PLC中读取所有需要的数据
                            string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 91, 8, 10); // 获取压残的桶号 (String[10] at Byte 8)
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            int pressOutStation = S7Client.ReadInt(DataType.DataBlock, 91, 6); // 压残站号 
                            float pressBeforePush = S7Client.ReadReal(DataType.DataBlock, 91, 20); // 压残前压力 
                            long pressOutTime = S7Client.ReadLInt(DataType.DataBlock, 91, 24); // 压残时长 
                            float pressAfterPush = S7Client.ReadReal(DataType.DataBlock, 91, 32); // 压残后压力 
                            string pressOutProcessFault = S7Client.ReadString(DataType.DataBlock, 91, 36, 2); // 压残流程错误

                            // 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                PressOutStation = pressOutStation,
                                PressBeforePush = pressBeforePush,
                                PressOutTime = (float)pressOutTime, // 假设数据库字段是float
                                PressAfterPush = pressAfterPush,
                                PressFaultCode = string.IsNullOrEmpty(pressOutProcessFault) ? 0 : int.Parse(pressOutProcessFault), // 将错误字符串转为数字
                                PressUpdateTime = DateTime.Now, // 由MES系统记录上传时间
                            };

                            // 更新数据库
                            bool isSuccess = sqlSugarClient.UpdatePressDataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                                //向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX0.2", true); // 置位 "上传完成" (done) 标志位
                            }
                            else
                            {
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

                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 91, 8, 10); // 获取压残的桶号 (String[10] at Byte 8)

                            // 为了代码健壮性，检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            int pressOutStation = S7Client.ReadInt(DataType.DataBlock, 91, 46); // 压残站号 
                            float pressBeforePush = S7Client.ReadReal(DataType.DataBlock, 91, 60); // 压残前压力 
                            long pressOutTime = S7Client.ReadLInt(DataType.DataBlock, 91, 64); // 压残时长 
                            float pressAfterPush = S7Client.ReadReal(DataType.DataBlock, 91, 72); // 压残后压力 
                            string pressOutProcessFault = S7Client.ReadString(DataType.DataBlock, 91, 76, 2); // 压残流程错误

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                PressOutStation = pressOutStation,
                                PressBeforePush = pressBeforePush,
                                PressOutTime = (float)pressOutTime, // 假设数据库字段是float
                                PressAfterPush = pressAfterPush,
                                PressFaultCode = string.IsNullOrEmpty(pressOutProcessFault) ? 0 : int.Parse(pressOutProcessFault), // 将错误字符串转为数字
                                PressUpdateTime = DateTime.Now, // 由MES系统记录上传时间
                            };

                            // 更新数据库
                            bool isSuccess = sqlSugarClient.UpdatePressDataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}");
                                //向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX40.2", true); // 置位 "上传完成" (done) 标志位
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

                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            // 桶号 (String[10] at DB91, Byte 86)
                            string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 91, 86, 10);

                            // 为了代码健壮性，检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            // 毛重 (Real at DB91, Byte 98)
                            float barrelLiquidWeight = S7Client.ReadReal(DataType.DataBlock, 91, 98);
                            // 净重 (Real at DB91, Byte 102)
                            float liquidWeight = S7Client.ReadReal(DataType.DataBlock, 91, 102);

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                BarrelLiquidWeight = barrelLiquidWeight,  // 更新毛重
                                LiquidWeight = liquidWeight,              // 更新净重
                            };

                            // 3. 调用数据库更新函数
                            bool isSuccess = sqlSugarClient.UpdateC106DataByBarrelID(targetBarrelID, dataToUpdate);

                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}, 毛重: {barrelLiquidWeight}, 净重: {liquidWeight}");
                                // 4. 向PLC写回成功结果
                                S7Client.WriteUpdataState("DB91.DBX80.2", true); // 置位 "上传完成" (done) 标志位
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

                        // 检查当前站的上传请求标志位
                        if (S7Client.CheckPlcUpdateFlags(requestAddress))
                        {
                            string processName = $"{currentStationNum}号清洗站数据上传";
                            add.textLogAdd($"检测到PLC {processName}请求，开始处理...");

                            try
                            {
                                // 1. 从PLC中读取所有需要的数据 (地址都基于 currentDataStartByte 计算)
                                int washStationNum = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 0);   // WashStationNum
                                string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 90, currentDataStartByte + 2, 10); // barrelID
                                int solventType = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 14); // solventType
                                float pressBeforeRinse = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 16); // pressBeforeRinse
                                int flushFillTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 20); // FlushFillTime
                                float flushMainPipeDown = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 22); // FlushMainPipeDown
                                float flushFillFlow = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 26); // FlushFillFlow
                                int flushPressInTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 30); // FlushPressInTime
                                float flushPress = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 32); // FlushPress
                                int flushDischargeTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 36); // FlushDischargeTime
                                int flushTimes = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 38); // FlushTimes
                                int sprayFillTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 40); // SprayFillTime
                                float sprayMainPipeDown = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 42); // SprayMainPipeDown
                                float sprayFillFlow = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 46); // SprayFillFlow
                                float sprayColor = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 50); // SprayColor
                                int sprayPressInTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 54); // SprayPressInTime
                                float sprayPress = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 56); // SprayPress
                                int sprayDischargeTime = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 60); // SprayDischargeTime
                                int sprayTimes = S7Client.ReadInt(DataType.DataBlock, 90, currentDataStartByte + 62); // SprayTimes
                                float pressEnd = S7Client.ReadReal(DataType.DataBlock, 90, currentDataStartByte + 64); // pressEnd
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
                                }
                                else
                                {
                                    add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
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

                    // 检查C302段数据上传请求标志位
                    if (S7Client.CheckPlcUpdateFlags("DB29.DBX0.0")) // 检查 "request" 标志位 (DB29, Byte 0, Bit 0)
                    {
                        string processName = "C302段至立库主数据上传";
                        add.textLogAdd($"检测到PLC {processName}请求，开始处理...");

                        try
                        {
                            // 1. 从PLC中读取所有需要的数据
                            string targetBarrelID = S7Client.ReadString(DataType.DataBlock, 29, 6, 10);   // 桶号
                            float barrelLiquidWeight = S7Client.ReadReal(DataType.DataBlock, 29, 18);     // 毛重
                            float liquidWeight = S7Client.ReadReal(DataType.DataBlock, 29, 22);           // 净重

                            // 为了代码健壮性，检查桶号是否有效
                            if (string.IsNullOrEmpty(targetBarrelID))
                            {
                                throw new Exception("从PLC读取的桶号为空，无法进行数据库更新。");
                            }

                            // 2. 创建并填充数据对象
                            var dataToUpdate = new ProduceData
                            {
                                BarrelID = targetBarrelID,
                                BarrelLiquidWeight = barrelLiquidWeight,  // 更新毛重
                                LiquidWeight = liquidWeight,              // 更新净重
                            };

                            // 3. 调用数据库更新函数
                            bool isSuccess = sqlSugarClient.UpdateC302DataByBarrelID(targetBarrelID, dataToUpdate);
                            if (isSuccess)
                            {
                                add.textLogAdd($"成功完成{processName}。桶号: {targetBarrelID}, 毛重: {barrelLiquidWeight}, 净重: {liquidWeight}");
                                // 4. 向PLC写回成功结果
                                S7Client.WriteUpdataState("DB29.DBX0.2", true); // 置位 "done" 标志位
                            }
                            else
                            {
                                add.textLogAdd($"失败：{processName}未找到记录或数据库操作失败。桶号: {targetBarrelID}");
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
                            }
                        }
                    }
                }
            }

            Thread CheckPlcFlagsSendData2SqlServerThread = new Thread(CheckPlcFlagsSendData2SqlServer);
            CheckPlcFlagsSendData2SqlServerThread.Name = nameof(CheckPlcFlagsSendData2SqlServer);
            CheckPlcFlagsSendData2SqlServerThread.Start();
        }


    }
}
