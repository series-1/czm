using S7.Net;
using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace ViewModels.S7Client
{
    public class ViewModel
    {
        public ViewModel() 
        { 


        }
        /// <summary>
        /// PLC连接
        /// </summary>
        Plc myplc=new Plc(cpu1, ip, rack, slot);
        /// <summary>
        /// CPU信息
        /// </summary>
        static S7.Net.CpuType cpu1 { get; set; } = CpuType.S71500;
        static string ip { get; set; } = "192.168.1.111";
        static short rack { get; set; } = 0;
        static short slot { get; set; } = 1;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="cpu"></param>
        /// <param name="ip"></param>
        /// <param name="rack"></param>
        /// <param name="slot"></param>
        public string connectPLC()
        {

            try
            {
                if (myplc.IsConnected)
                {
                   return  ip + " is successed.";
                }
                else
                {
                    myplc.Open();
                    return ip + " is failed.";
                    
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
                //MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// 桶数据结构体
        /// </summary>
        public struct barrelDataStruct
        {
          
        }

        public barrelDataStruct barrelDataS7 = new barrelDataStruct();

        /// <summary>
        /// 读取结构体
        /// </summary>
        private bool getReadStruct()
        {
            try
            {
                barrelDataS7 = (barrelDataStruct)myplc.ReadStruct(typeof(barrelDataStruct), 1, 0);
                return true;
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }
            
        }

        
        /// <summary>
        /// 写Class
        /// </summary>
        public bool WriteClass(object classValue, int db, int startByteAdr = 0)
        {
            try
            {
                myplc.WriteClass(classValue, db, startByteAdr);
                //myplc.WriteStruct(typeof(structValue), 1, 0);
                return true;
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }

        }

        // 步骤2：修正后的WriteClass方法
        public bool WriteClass2<T>(T classValue, int db, int startByteAdr = 0) where T : class, new()
        {
            try
            {
                // 2. 校验类实例不为空
                if (classValue == null)
                {
                    Console.WriteLine("类实例不能为空");
                    return false;
                }

                // 3. 写入PLC（此时classValue是带[S7Attribute]的类实例）
                myplc.WriteClass(classValue, db, startByteAdr);
                Console.WriteLine("类数据写入成功");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入失败：{ex.Message}");
                return false;
            }
        }


        /// <summary>
        /// 写Class
        /// </summary>
        public bool WriteBytes(DataType dataType, int db, int startByteAdr, byte[] value)
        {
            try
            {
                myplc.WriteBytes(dataType, db, startByteAdr, value);
                //myplc.WriteStruct(typeof(structValue), 1, 0);
                return true;
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }

        }
        public bool writebits(bool a)
        { 
            try
            {
                // 直接用地址字符串写入，效果和上面一致
                myplc.Write("DB105.DBX1862.0", a); // 第二个参数传true/false
                //myplc.WriteStruct(typeof(structValue), 1, 0);
                return true;
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }
        }

        public bool writebits2(string a)
        {
            try
            {
                // 直接用地址字符串写入，效果和上面一致
                myplc.Write("DB105.DBX1596.0", a); // 第二个参数传true/false
                //myplc.WriteStruct(typeof(structValue), 1, 0);
                return true;
            }
            catch (Exception ex)
            {

                //MessageBox.Show(ex.Message);
                return false;
            }
        }


        public bool ReadClass(object sourceClass, int db, int startByteAdr = 0)
        {
            try
            {
                myplc.ReadClass(sourceClass, db, startByteAdr);
                return true;
                
            }
            catch (Exception ex)
            {
                return false;
                //MessageBox.Show(ex.Message);
            }
        }



        public bool WriteString(string sendStr, int maxStringLength, int dbNumber, int startByte)
        {

            try
            {
                // 4. 将 C# 字符串转换为 PLC String 格式的字节数组
                byte[] plcStringBytes = ConvertToPlcStringBytes(sendStr, maxStringLength);

                // 5. 发送字节数组到 PLC（写入 DB 块）
                myplc.WriteBytes(DataType.DataBlock, dbNumber, startByte, plcStringBytes);
                return true;
            }
            catch {
                return false;
            }

        }

        /// <summary>
        /// 将 C# 字符串转换为 PLC String（ASCII）格式的字节数组
        /// </summary>
        /// <param name="csharpStr">要转换的字符串</param>
        /// <param name="maxLength">PLC String 最大长度</param>
        /// <returns>PLC 可识别的字节数组</returns>
        public static byte[] ConvertToPlcStringBytes(string csharpStr, int maxLength)
        {
            // 校验字符串长度（超过最大长度则截断）
            if (csharpStr.Length > maxLength)
                csharpStr = csharpStr.Substring(0, maxLength);

            // 构造 PLC String 字节数组：总长度 = 最大长度 + 2（前2字节为长度信息）
            byte[] result = new byte[maxLength + 2];

            // 第1字节：最大长度
            result[0] = (byte)maxLength;

            // 第2字节：实际长度
            result[1] = (byte)csharpStr.Length;

            // 第3~n字节：字符串ASCII码（不足补0）
            byte[] asciiBytes = Encoding.ASCII.GetBytes(csharpStr);
            Array.Copy(asciiBytes, 0, result, 2, asciiBytes.Length);

            return result;
        }
        /// <summary>
        /// 20251119 czq
        /// </summary>
        /// <returns></returns>
        public bool ReadDB92Datas()
        {
            try
            {
                ///  在这里进行数据的验证操作
                ///  
                string targetAddress = "DB1.DBX92.0"; // 目标地址（DB[块号].DBX92.0）
                object result = myplc.Read(targetAddress);

                // 4. 转换结果并输出（result 为 bool 类型，直接强转）
                if (result is bool boolValue)
                {
                    Console.WriteLine($"读取成功！{targetAddress} 的值：{boolValue}（True=1 / False=0）");
                }
                else
                {
                    Console.WriteLine("读取失败：返回值不是 BOOL 类型");
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 检查PLC的上传点位信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public bool CheckPlcUpdateFlags(string targetAddress)
        {
            try
            {
                // 读取点位值
                object isTriggered = myplc.Read(targetAddress);
                if (isTriggered is bool boolValue)
                {
                    return (bool)isTriggered;
                }
                else 
                {
                    
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"轮询上传点位{targetAddress}失败：{ex.Message}"); 
                return false;
            }
        }

        /// <summary>
        /// 检查PLC的下载点位信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private bool CheckPlcDownloadFlags(string targetAddress)
        {
            try
            {
                // 读取点位值
                object isTriggered = myplc.Read(targetAddress);
                if (isTriggered is bool boolValue)
                {
                    return (bool)isTriggered;
                }
                else
                {

                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"轮询下载点位{targetAddress}失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入上传状态
        /// </summary>
        /// <param name="targetAddress"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool WriteUpdataState(string targetAddress, bool state)
        {

            try
            {
                //写入某地址状态
                myplc.Write(targetAddress,state);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入上传状态点位{targetAddress},{state} 失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 从PLC的指定数据块(DB)DataBlock地址读取字符串
        /// </summary>
        /// <param name="dataType">数据类型，对于DB块，这里应传入 DataType.DB</param>
        /// <param name="db">数据块编号，例如 DB1 则传入 1</param>
        /// <param name="startByteAdr">起始字节地址，例如从 DB1.DBB20 开始，则传入 20</param>
        /// <param name="strLen">要读取的字节长度，即字符串的最大长度</param>
        /// <returns>读取到的字符串，如果读取失败则返回 null</returns>
        public string ReadString(DataType dataType, int db, int startByteAdr, int strLen)
        {
            // 输入参数验证
            if (strLen <= 0)
            {
                Console.WriteLine("错误：字符串长度必须大于0");
                return null;
            }
            // 通常读取字符串是从DB块，这里可以加一个提醒，但不强制限制
            if (dataType != DataType.DataBlock)
            {
                Console.WriteLine("非DB块读取字符串");
            }

            try
            {
                byte[] byteData = myplc.ReadBytes(dataType, db, startByteAdr, strLen);
                if (byteData == null || byteData.Length == 0)
                {
                    Console.WriteLine($"读取失败：从 {dataType} {db}, 字节 {startByteAdr} 未获取到任何数据。");
                    return null;
                }
                // 将字节数组转换为字符串,猜测为ASCII
                string resultString = Encoding.ASCII.GetString(byteData);
                // 截取掉空字符
                int nullIndex = resultString.IndexOf('\0');
                if (nullIndex != -1)
                {
                    resultString = resultString.Substring(0, nullIndex);
                }
                resultString = resultString.Trim();
                Console.WriteLine($"读取成功！地址: {dataType} {db}.DBB{startByteAdr}, 长度: {strLen}, 值: \"{resultString}\"");
                return resultString;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取字符串时发生异常: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// 读取字节并转换为指定类型，处理字节序
        /// </summary>
        /// <typeparam name="T">目标数据类型</typeparam>
        /// <param name="dataType">数据类型</param>
        /// <param name="db">DB块号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="converter">转换委托</param>
        /// <returns>转换后的值</returns>
        private T ReadBytesAndConvert<T>(DataType dataType, int db, int startByteAdr, Func<byte[], T> converter)
        {
            int size = System.Runtime.InteropServices.Marshal.SizeOf<T>();
            try
            {
                byte[] byteData = myplc.ReadBytes(dataType, db, startByteAdr, size);

                if (byteData == null || byteData.Length == 0)
                {
                    Console.WriteLine($"读取失败：从 {dataType} {db}, 字节 {startByteAdr} 未获取到任何数据。");
                    // 假设你的类有错误码和错误信息属性
                    // LastErrorCode = -1; 
                    // LastErrorString = "未获取到数据";
                    return default(T);
                }

                // PLC (S7) 通常是大端序，PC是小端序，需要反转字节
                if (BitConverter.IsLittleEndian)
                {
                    Array.Reverse(byteData);
                }

                return converter(byteData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取数据时发生异常: {ex.Message}");
                // LastErrorCode = -2;
                // LastErrorString = ex.Message;
                return default(T);
            }
        }
        /// <summary>
        /// 读取16位整数 (Int / Word)
        /// </summary>
        public int ReadInt(DataType dataType, int db, int startByteAdr)
        {
            return ReadBytesAndConvert(dataType, db, startByteAdr, (bytes) => BitConverter.ToInt16(bytes, 0));
        }

        /// <summary>
        /// 读取32位整数 (DInt / Double Word)
        /// </summary>
        public int ReadDInt(DataType dataType, int db, int startByteAdr)
        {
            return ReadBytesAndConvert(dataType, db, startByteAdr, (bytes) => BitConverter.ToInt32(bytes, 0));
        }

        /// <summary>
        /// 读取64位整数 (LInt)
        /// </summary>
        public long ReadLInt(DataType dataType, int db, int startByteAdr)
        {
            return ReadBytesAndConvert(dataType, db, startByteAdr, (bytes) => BitConverter.ToInt64(bytes, 0));
        }

        /// <summary>
        /// 读取32位浮点数 (Real)
        /// </summary>
        public float ReadReal(DataType dataType, int db, int startByteAdr)
        {
            return ReadBytesAndConvert(dataType, db, startByteAdr, (bytes) => BitConverter.ToSingle(bytes, 0));
        }

        /// <summary>
        /// 读取布尔值 (Bool)
        /// </summary>
        /// <param name="dataType">数据类型，通常是 DataType.DataBlock</param>
        /// <param name="db">数据块编号</param>
        /// <param name="startByteAdr">起始字节地址</param>
        /// <param name="bitNumber">位编号 (0-7)</param>
        /// <returns>读取到的布尔值，如果失败则返回 false</returns>
        public bool ReadBool(DataType dataType, int db, int startByteAdr, int bitNumber)
        {
            if (bitNumber < 0 || bitNumber > 7)
            {
                Console.WriteLine($"错误：位编号 {bitNumber} 超出范围 (0-7)。");
                return false;
            }

            try
            {
                // 布尔值存储在一个字节中，所以只需要读取1个字节
                byte[] byteData = myplc.ReadBytes(dataType, db, startByteAdr, 1);

                if (byteData == null || byteData.Length == 0)
                {
                    Console.WriteLine($"读取失败：从 {dataType} {db}, 字节 {startByteAdr} 未获取到任何数据。");
                    return false;
                }

                // 通过位运算判断指定位是否为1
                bool result = (byteData[0] & (1 << bitNumber)) != 0;

                Console.WriteLine($"读取成功！地址: {dataType} {db}.DBX{startByteAdr}.{bitNumber}, 值: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取布尔值时发生异常: {ex.Message}");
                return false;
            }
        }
    }


    


}
