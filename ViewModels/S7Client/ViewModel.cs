using S7.Net;
using S7.Net.Types;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static SkiaSharp.HarfBuzz.SKShaper;
using System.Runtime.InteropServices; // 需引用此命名空间（用于结构体序列化特性）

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
        Plc myplc = new Plc(cpu1, ip, rack, slot);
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
                    return ip + " is successed.";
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

        public bool writebool(bool a, string str)
        {
            try
            {
                // 直接用地址字符串写入，效果和上面一致
                myplc.Write(str, a); // 第二个参数传true/false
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
            catch
            {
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
                myplc.Write(targetAddress, state);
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
                byte[] byteData = myplc.ReadBytes(dataType, db, startByteAdr, strLen + 2);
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




        // 20251129 czq
        /// <summary>
        /// 从PLC读取STRING[n]类型数据并直接解析（适配C# 7.3及以下版本）
        /// </summary>
        /// <param name="plc">PLC操作实例（需已连接）</param>
        /// <param name="dataType">数据类型（如DataBlock）</param>
        /// <param name="dbNumber">数据块号</param>
        /// <param name="startByte">起始字节地址</param>
        /// <param name="readLength">读取长度（必须=STRING[n]的n+2，n为PLC中定义的最大长度）</param>
        /// <param name="encoding">字符串编码（默认ASCII，PLC常用Latin-1传Encoding.GetEncoding(28591)）</param>
        /// <param name="throwOnError">解析/读取失败时是否抛出异常（默认true）</param>
        /// <returns>解析后的字符串，失败时返回空字符串（throwOnError=false）</returns>
        public string ReadS7String(
            DataType dataType,
            int dbNumber,
            int startByte,
            int readLength,
            Encoding encoding = null,
            bool throwOnError = true)
        {
            try
            {
                // 1. 从PLC读取字节数组（替换为你的PLC库实际的ReadBytes方法调用）
                byte[] s7Bytes = null;
                s7Bytes = myplc.ReadBytes(dataType, dbNumber, startByte, readLength + 2);

                // 其他PLC库适配示例：
                // else if (plc is S7Client s7Client) 
                // {
                //     s7Bytes = s7Client.ReadArea((int)dataType, dbNumber, startByte, readLength);
                // }

                // 2. 调用解析方法处理S7 STRING字节数组
                return Parse(s7Bytes, encoding, throwOnError);
            }
            catch (Exception ex)
            {
                if (throwOnError)
                    throw new InvalidOperationException("PLC读取或S7字符串解析失败", ex);
                return string.Empty;
            }
        }
        /// 20251119
        /// 
        /// <summary>
        /// 解析S7协议的STRING[n]字节数组（适配C# 7.3及以下版本）
        /// </summary>
        /// <param name="s7Bytes">从PLC读取的STRING[n]字节数组（长度必须为n+2）</param>
        /// <param name="encoding">字符串编码（默认ASCII，PLC常用Latin-1可传Encoding.GetEncoding(28591)）</param>
        /// <param name="throwOnError">解析失败时是否抛出异常（默认true）</param>
        /// <returns>解析后的字符串，失败时返回空字符串（throwOnError=false）</returns>
        public static string Parse(byte[] s7Bytes, Encoding encoding = null, bool throwOnError = true)
        {
            // 修正1：替换C# 8.0+的??=为C# 7.3支持的三元表达式（空合并运算）
            encoding = encoding ?? Encoding.ASCII;

            try
            {
                // 1. 基础校验：字节数组非空且长度≥2（至少包含MaxLength和ActualLength）
                if (s7Bytes == null || s7Bytes.Length < 2)
                {
                    // 修正2：统一InvalidDataException构造函数（仅传错误信息字符串，兼容旧框架）
                    throw new ArgumentException("S7字符串字节数组不能为空，且长度至少为2字节");
                }

                // 2. 读取核心长度字段（无符号字节）
                byte maxLen = s7Bytes[0];  // STRING[n]的n
                byte actualLen = s7Bytes[1];  // 真实字符数

                // 3. 数据完整性校验：字节数组总长度必须=maxLen+2（S7 STRING固定长度）
                if (s7Bytes.Length != maxLen + 2)
                {
                    //throw new InvalidDataException(
                    //    $"数据不完整：期望长度{maxLen + 2}，实际长度{s7Bytes.Length}");
                }

                // 4. 实际长度合法性校验（不能超过最大长度）
                if (actualLen > maxLen)
                {
                    //throw new InvalidDataException(
                    //    $"实际长度{actualLen}超过最大长度{maxLen}");
                }

                // 5. 提取字符数据并解码（无字符时返回空串）
                if (actualLen == 0)
                    return string.Empty;

                byte[] charBytes = new byte[actualLen];
                Array.Copy(s7Bytes, 2, charBytes, 0, actualLen);  // 从索引2开始取实际长度的字节
                return encoding.GetString(charBytes);
            }
            catch (Exception ex)
            {
                if (throwOnError)
                    throw new InvalidOperationException("S7字符串解析失败", ex);
                return string.Empty;
            }
        }

        //20251130 czq
        /// <summary>
        /// 将字符串转换为float（适配PLC场景，支持自定义小数点分隔符）
        /// </summary>
        /// <param name="input">输入字符串（如"123.45"或"123,45"）</param>
        /// <param name="decimalSeparator">小数点分隔符（默认'.'，PLC常用','可传','）</param>
        /// <param name="throwOnError">转换失败是否抛异常（默认true）</param>
        /// <returns>转换后的float，失败时返回float.NaN（throwOnError=false）</returns>
        public float StringToFloat(string input, char decimalSeparator = '.', bool throwOnError = true)
        {
            try
            {
                // 1. 预处理：空串/纯空格直接判定失败
                if (string.IsNullOrWhiteSpace(input))
                {
                    if (throwOnError)
                        throw new ArgumentException("输入字符串为空或仅含空格，无法转换为float", nameof(input));
                    return float.NaN;
                }

                // 2. 统一小数点分隔符（适配PLC可能的','分隔符）
                string normalizedInput = input.Trim().Replace(decimalSeparator, '.');

                // 3. 尝试转换（使用InvariantCulture确保格式兼容）
                if (float.TryParse(normalizedInput, NumberStyles.Any, CultureInfo.InvariantCulture, out float result))
                {
                    // 4. 校验float数值范围（避免超出float极限）
                    if (result < float.MinValue || result > float.MaxValue)
                    {
                        if (throwOnError)
                            throw new OverflowException($"数值超出float范围（{result}），float取值范围：{float.MinValue:F2} ~ {float.MaxValue:F2}");
                        return float.NaN;
                    }
                    return result;
                }
                else
                {
                    if (throwOnError)
                        throw new FormatException($"字符串格式错误，无法转换为float（输入：{input}，标准化后：{normalizedInput}）");
                    return float.NaN;
                }
            }
            catch (Exception ex)
            {
                if (throwOnError)
                    throw new InvalidOperationException("字符串转float失败", ex);
                return float.NaN;
            }
        }



        //         //20251130 czq
        /// <summary>
        /// 将字符串转换为decimal（适配PLC场景，支持自定义小数点分隔符，高精度无丢失）
        /// </summary>
        /// <param name="input">输入字符串（如"123.45"或"123,45"）</param>
        /// <param name="decimalSeparator">小数点分隔符（默认'.'，PLC常用','可传','）</param>
        /// <param name="throwOnError">转换失败是否抛异常（默认true）</param>
        /// <returns>转换后的decimal，失败时返回decimal.MinValue（throwOnError=false，需通过返回值判断）</returns>
        public decimal StringToDecimal(string input, char decimalSeparator = '.', bool throwOnError = true)
        {
            try
            {
                // 1. 预处理：空串/纯空格直接判定失败（保持原逻辑）
                if (string.IsNullOrWhiteSpace(input))
                {
                    if (throwOnError)
                        throw new ArgumentException("输入字符串为空或仅含空格，无法转换为decimal", nameof(input));
                    return decimal.MinValue; // decimal无NaN，用MinValue作为失败标识
                }

                // 2. 统一小数点分隔符（适配PLC的','分隔符，保持原逻辑）
                string normalizedInput = input.Trim().Replace(decimalSeparator, '.');

                // 3. 尝试转换（decimal.TryParse + InvariantCulture，确保跨环境兼容）
                if (decimal.TryParse(
                    s: normalizedInput,
                    style: NumberStyles.Any, // 支持正负号、千分位等格式
                    provider: CultureInfo.InvariantCulture,
                    result: out decimal result))
                {
                    // 4. 校验decimal数值范围（decimal范围远大于float，仍保留防护逻辑）
                    if (result < decimal.MinValue || result > decimal.MaxValue)
                    {
                        if (throwOnError)
                            throw new OverflowException($"数值超出decimal范围（{result}），decimal取值范围：{decimal.MinValue} ~ {decimal.MaxValue}");
                        return decimal.MinValue;
                    }

                    // 可选：PLC场景常用固定小数位（如2位），需开启则取消注释（根据业务调整）
                    // result = Math.Round(result, 2, MidpointRounding.AwayFromZero);

                    return result;
                }
                else
                {
                    if (throwOnError)
                        throw new FormatException($"字符串格式错误，无法转换为decimal（输入：{input}，标准化后：{normalizedInput}）");
                    return decimal.MinValue;
                }
            }
            catch (Exception ex)
            {
                if (throwOnError)
                    throw new InvalidOperationException("字符串转decimal失败", ex);
                return decimal.MinValue;
            }



        }




        //20251130 czq
        /// <summary>
        /// 从S7 PLC读取的字节数组中解析Real值，并转换为高精度decimal（适配工业场景无精度丢失存储）
        /// </summary>
        /// <param name="byteData">PLC读取的字节数组（Real类型为4字节大端序）</param>
        /// <param name="startIndex">Real值在字节数组中的起始偏移量（需确保后续4字节有效）</param>
        /// <returns>解析后的高精度decimal（保留Real类型原始精度，后续计算无丢失）</returns>
        /// <exception cref="ArgumentNullException">字节数组为空</exception>
        /// <exception cref="ArgumentOutOfRangeException">起始偏移量非法（数组长度不足4个字节）</exception>
        public static decimal ParseRealToDecimal(byte[] byteData, int startIndex = 0)
        {
            // 1. 参数校验（保持原逻辑，确保输入合法）
            if (byteData == null)
                throw new ArgumentNullException(nameof(byteData), "字节数组不能为空");
            if (startIndex < 0 || startIndex + 3 >= byteData.Length) // 4字节：startIndex ~ startIndex+3
                throw new ArgumentOutOfRangeException(nameof(startIndex),
                    $"起始偏移量非法，剩余字节不足4个（数组长度：{byteData.Length}，起始偏移量：{startIndex}）");

            // 2. 提取PLC Real类型的4字节（S7 Real为大端序存储）
            byte[] realBytes = new byte[4];
            realBytes[0] = byteData[startIndex];    // 第1字节（最高位）
            realBytes[1] = byteData[startIndex + 1];
            realBytes[2] = byteData[startIndex + 2];
            realBytes[3] = byteData[startIndex + 3]; // 第4字节（最低位）

            // 3. 字节序转换（S7大端序 → .NET系统字节序，保持原逻辑兼容跨平台）
            if (BitConverter.IsLittleEndian)
                Array.Reverse(realBytes); // Windows默认小端序，需反转字节

            // 4. 解析为IEEE 754单精度浮点数（Real类型本质是float）
            float realValue = BitConverter.ToSingle(realBytes, 0);

            // 5. 转换为decimal（高精度存储，避免后续计算精度丢失）
            // 注意：Real类型本身是单精度，转换后无法恢复超出float精度的部分，但后续操作无额外丢失
            decimal decimalValue = Convert.ToDecimal(realValue);

            // 可选优化：PLC场景常用固定小数位（如2位/3位），根据业务需求开启（示例保留2位小数）
            // decimalValue = Math.Round(decimalValue, 2, MidpointRounding.AwayFromZero);

            return decimalValue;
        }

        //20251130 czq
        /// 从PLC读取Real类型数据
        /// </summary>
        /// <param name="dbNumber">DB块号（如1 → DB1）</param>
        /// <param name="startByteAddress">起始字节地址（如0 → DBD0）</param>
        /// <returns>解析后的Real值</returns>
        public decimal ReadS7Real(int dbNumber, int startByteAddress)
        {
            try
            {
                // 读取DB块中指定地址的4字节数据（Real类型固定4字节）
                // 参数说明：数据类型（DataBlock）、DB块号、起始字节地址、读取长度（4字节）
                byte[] plcBytes = myplc.ReadBytes(DataType.DataBlock, dbNumber, startByteAddress, 4);

                // 调用解析函数转换为Real值
                return ParseRealToDecimal(plcBytes, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取Real失败：{ex.Message}");
                throw; // 抛出异常供上层处理
            }
        }

        //20251130 czq
        /// <summary>
        /// 字符串转int（适配PLC场景，容错性强）
        /// </summary>
        /// <param name="input">输入字符串（可能含空格、小数、非数字字符）</param>
        /// <param name="defaultValue">转换失败时的默认值（默认0）</param>
        /// <param name="allowDecimalTruncate">是否允许舍弃小数位（默认true，如"123.45"→123）</param>
        /// <param name="throwOnError">转换失败是否抛异常（默认false，工业场景建议false）</param>
        /// <returns>转换后的int，失败返回默认值或抛异常</returns>
        public int StringToInt(string input, int defaultValue = 0, bool allowDecimalTruncate = false, bool throwOnError = false)
        {
            // 1. 基础预处理：空值/纯空格直接返回默认值
            string processed = input?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(processed))
            {
                if (throwOnError)
                    throw new ArgumentException("输入字符串为空或仅含空格，无法转换为int", nameof(input));
                return defaultValue;
            }

            // 2. 处理小数位（PLC可能返回带小数点的字符串，如"123.45"）
            if (allowDecimalTruncate && (processed.Contains('.') || processed.Contains(',')))
            {
                // 取小数点前的整数部分（如"123.45"→"123"，"123,45"→"123"）
                processed = processed.Split(new[] { '.', ',' }, StringSplitOptions.None)[0].Trim();
                // 分割后可能为空（如".45"→""），需再次校验
                if (string.IsNullOrWhiteSpace(processed))
                {
                    if (throwOnError)
                        throw new FormatException($"输入字符串仅含小数部分，无法转换为int（原始值：{input}）");
                    return defaultValue;
                }
            }

            // 3. 过滤非数字字符（仅保留正负号和数字，适配PLC可能的乱码/特殊字符）
            processed = System.Text.RegularExpressions.Regex.Replace(processed, @"[^-0-9]", "");
            if (string.IsNullOrWhiteSpace(processed) || processed == "-") // 过滤后仅剩负号，无效
            {
                if (throwOnError)
                    throw new FormatException($"输入字符串无有效数字（原始值：{input}，处理后：{processed}）");
                return defaultValue;
            }

            // 4. 安全解析（int.TryParse不会抛异常）
            if (int.TryParse(processed, out int result))
            {
                return result;
            }
            else
            {
                // 5. 处理超出int范围的情况（如"2147483648"，int最大值是2147483647）
                if (long.TryParse(processed, out long longResult))
                {
                    string errorMsg = $"数值超出int范围（{longResult}），int取值范围：{int.MinValue}~{int.MaxValue}";
                    if (throwOnError)
                        throw new OverflowException(errorMsg);
                    Console.WriteLine($"警告：{errorMsg}，已返回默认值{defaultValue}");
                    return defaultValue;
                }
                else
                {
                    string errorMsg = $"无法将字符串转换为int（原始值：{input}，处理后：{processed}）";
                    if (throwOnError)
                        throw new FormatException(errorMsg);
                    Console.WriteLine($"警告：{errorMsg}，已返回默认值{defaultValue}");
                    return defaultValue;
                }
            }
        }

        // 20251201 czq
        /// <summary>
        /// 通用写入 Int 类型 PLC 点位
        /// </summary>
        /// <param name="targetAddress">PLC 点位地址（如 DB29.56.0）</param>
        /// <param name="value">要写入的 Int 类型值</param>
        /// <returns>写入成功返回 true，失败返回 false</returns>
        public bool WriteIntToPlc(string targetAddress, int value)
        {
            if (string.IsNullOrEmpty(targetAddress))
            {
                Console.WriteLine("PLC 点位地址不能为空！");
                return false;
            }

            try
            {
                myplc.Write(targetAddress, value);
                Console.WriteLine($"写入 Int 点位 {targetAddress}，值：{value} 成功");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入 Int 点位 {targetAddress}，值：{value} 失败：{ex.Message}");
                return false;
            }
        }

        // 20251201
        /// <summary>
        /// 用于包装 int 类型的结构体（适配 PLC WriteClass 序列化）
        /// </summary>
        // LayoutKind.Sequential：确保字段按顺序序列化，Pack=1：避免内存对齐导致字节偏移错误
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct Int32Data
        {
            // 存储要写入的 int 值（32位，4字节）
            // 若 PLC 是 16位 Int（short），可改为 public short Value;（对应 2字节）
            public short Value;
        }

        /// <summary>
        /// 写入 int 类型值到 PLC DB29.56.0 点位
        /// </summary>
        /// <param name="intValue">要写入的 int 数值</param>
        /// <returns>写入成功返回 true，失败返回 false</returns>
        public bool WriteIntToDB29_56(short intValue)
        {
            try
            {
                // 1. 包装 int 值到结构体（适配 WriteClass 要求）
                Int32Data data = new Int32Data
                {
                    Value = intValue
                };

                // 2. 调用 WriteClass 写入：DB号=29，起始字节地址=56（对应 DB29.56.0）
                // DB29.56.0 含义：DB29=数据块29，56=起始字节，0=位地址（int 是字节对齐，位地址0可忽略）
                myplc.WriteClass(data, db: 29, startByteAdr: 56);

                Console.WriteLine($"写入 int 值 {intValue} 到 DB29.56.0 成功");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入 int 值到 DB29.56.0 失败：{ex.Message}");
                return false;
            }
        }


        // 20251201

        /// <summary>
        /// 底层方法：直接写16位字节到PLC（绕开WriteClass，适配C# 7.3+，必试！）
        /// </summary>
        /// <param name="in_PressFaultCode">输入的int类型故障码（需在16位范围：-32768~32767）</param>
        /// <returns>写入成功返回true，失败返回false</returns>
        public void Write16BitDirect(int in_PressFaultCode, int db, int startByte)
        {
            try
            {
                // 1. int→16位short（C#7.3兼容：用逻辑运算符替换关系模式匹配）
                short press16;
                // 原C#9.0语法：in_PressFaultCode is >= short.MinValue and <= short.MaxValue
                // 改为C#7.3支持的逻辑与（&&）判断
                if (in_PressFaultCode >= short.MinValue && in_PressFaultCode <= short.MaxValue)
                {
                    press16 = (short)in_PressFaultCode; // 安全强转
                }
                else
                {
                    // 超出范围抛异常（C#7.3支持throw表达式在else中）
                    throw new OverflowException($"数值{in_PressFaultCode}超出16位int范围（-32768~32767）");
                }

                // 2. short→2字节数组（大端序，PLC必须依赖此格式，核心不变）
                byte[] bytes = BitConverter.GetBytes(press16);
                if (BitConverter.IsLittleEndian)
                {
                    Array.Reverse(bytes); // 关键步骤：C#默认小端序，转为PLC需要的大端序
                }
                Console.WriteLine($"要写入的字节（大端序）：{BitConverter.ToString(bytes)}"); // 示例：1234→4D-04

                if (!myplc.IsConnected)
                {
                    Console.WriteLine("PLC连接失败！请检查IP、端口或PLC状态");
                    
                }

                // 4. 调用PLC库底层写字节方法（以S7NetPlus为例，其他库需按手册调整方法名/参数）
                // 核心参数说明：数据块类型=DataBlock，DB编号=29，起始字节=56，要写入的字节数组
                myplc.WriteBytes(DataType.DataBlock, db, startByte, bytes);

 
            }
            catch (OverflowException ex)
            {
                // 捕获数值溢出异常（单独捕获，便于排查）
                Console.WriteLine($"int转16位short异常：{ex.Message}");
                
            }
            catch (Exception ex)
            {
                // 捕获其他异常（如通信异常、方法不存在等）
                Console.WriteLine($"底层写入异常：{ex.Message}");
                
            }
        }


    }
    


}
