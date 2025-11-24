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
        private bool CheckPlcUpdateFlags(string targetAddress)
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




    }


    


}
