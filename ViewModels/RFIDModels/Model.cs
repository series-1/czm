using Newtonsoft.Json;
using S7.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using static ViewModels.Http.ViewModel;

namespace ViewModels.RFIDModels
{
    public class Model : INotifyPropertyChanged
    {

        /// <summary>
        /// INotifyPropertyChanged,接口实现
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged; //实现接口

        /// <summary>
        /// 判断属性改变，并通知
        /// </summary>
        /// <param name="propertyName"></param>
        protected virtual void Notify(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            //PropertyChangedEventHandler handler = this.PropertyChanged;
            //if (handler != null)
            //    handler(this, new PropertyChangedEventArgs(propertyName));
        }
        /// <summary>
        /// 一次触发存储
        /// </summary>
        public Boolean checkRFIDTrigger { get; set; }
        public Boolean GetS7RequstTrigger { get; set; }

        public string CheckRfidBarrelNumTrigger { get; set; }

        // 20251118 czq
        public int CheckRfidRetryCount { get; set; } = 0; // 重试计数器
        public bool IsProcessingCheck { get; set; } = false; // 是否正在处理中

        public string currentDataNums { get; set; } = ""; //  当前在什么plc运行到什么位置

        public string currentBarrelNum { get; set; } = "";// 当前手动扫码的桶号
        /// <summary>
        /// 查询RFID位置
        /// </summary>
        private Boolean _checkRFIDFromSQL { get; set; }
        public Boolean checkRFIDFromSQL
        {
            get
            {
                return _checkRFIDFromSQL;
            }
            set
            {
                _checkRFIDFromSQL = value;
                Notify("checkRFIDFromSQL");
            }

        }

        /// <summary>
        /// PLC链接状态
        /// </summary>
        private Boolean _plcConState { get; set; }
        public Boolean plcConState
        {
            get
            {
                return _plcConState;
            }
            set
            {
                _plcConState = value;
                Notify("plcConState");
            }

        }
        /// <summary>
        /// PLC链接状态
        /// </summary>
        private String _plcConStateStr { get; set; }
        public String plcConStateStr
        {
            get
            {
                return _plcConStateStr;
            }
            set
            {
                _plcConStateStr = value;
                Notify("plcConStateStr");
            }

        }
        #region 查询RFID接口数据
        /// <summary>
        /// 查询成功统计
        /// </summary>
        private int _checkCount { get; set; }
        public int checkCount
        {
            get
            {
                return _checkCount;
            }
            set
            {
                _checkCount = value;
                Notify("checkCount");
            }

        }

        private string checkRfidBarrelNum { get; set; }
        public string CheckRfidBarrelNum
        {
            get
            {
                return checkRfidBarrelNum;
            }
            set
            {
                checkRfidBarrelNum = value;
                Notify("CheckRfidBarrelNum");
            }

        }
        /// <summary>
        /// plc心跳
        /// </summary>
        private Boolean plcBit { get; set; } = false;
        public Boolean PlcBit
        {
            get
            {
                return plcBit;
            }
            set
            {
                plcBit = value;
                Notify("PlcBit");
            }

        }

        //查询请求
        private bool _CheckRFIDRequest { get; set; } = false;
        public bool CheckRFIDRequest
        {
            get
            {
                return _CheckRFIDRequest;
            }
            set
            {
                _CheckRFIDRequest = value;
                Notify("CheckRFIDRequest");
            }

        }
        //查询执行
        private bool _CheckRFIDRun { get; set; } = false;
        public bool CheckRFIDRun
        {
            get
            {
                return _CheckRFIDRun;
            }
            set
            {
                _CheckRFIDRun = value;
                Notify("CheckRFIDRun");
            }

        }
        //查询执行完成
        private bool _CheckRFIDDone { get; set; } = false;
        public bool CheckRFIDDone
        {
            get
            {
                return _CheckRFIDDone;
            }
            set
            {
                _CheckRFIDDone = value;
                Notify("CheckRFIDDone");
            }

        }

        //查询执行错误
        private bool _CheckRFIDError { get; set; } = false;
        public bool CheckRFIDError
        {
            get
            {
                return _CheckRFIDError;
            }
            set
            {
                _CheckRFIDError = value;
                Notify("CheckRFIDError");
            }

        }
        //查询执行完成确认
        private bool _CheckRFIDDoneACK { get; set; } = false;
        public bool CheckRFIDDoneACK
        {
            get
            {
                return _CheckRFIDDoneACK;
            }
            set
            {
                _CheckRFIDDoneACK = value;
                Notify("CheckRFIDDoneACK");
            }

        }

        public int MyProperty { get; set; }


        public class checkRfidFromMes
        {
            /// <summary>
            /// 参数信息
            /// </summary>
            [JsonProperty("Data", NullValueHandling = NullValueHandling.Ignore)]
            public checkRfidDataFromMes[] Data { get; set; } = new checkRfidDataFromMes[0];

            /// <summary>
            /// 接口调用提示
            /// </summary>
            [JsonProperty("info")]
            public string Info { get; set; }

            /// <summary>
            /// 接口调用结果
            /// </summary>
            [JsonProperty("Result", NullValueHandling = NullValueHandling.Ignore)]
            public bool? Result { get; set; }
        }

        /// <summary>
        /// 参数信息
        /// </summary>
        public class checkRfidDataFromMes
        {
            /// <summary>
            /// 桶号
            /// </summary>
            [JsonProperty("PACKING_CODE")]
            public string PackingCode { get; set; }


            /// <summary>
            /// 购买日期
            /// </summary>
            [JsonProperty("BUY_TIME")]
            public string BuyTime { get; set; }

            /// <summary>
            /// 周期数
            /// </summary>
            [JsonProperty("SERVICE_INTERVAL")]
            public string ServiceInterval { get; set; }



            /// <summary>
            /// 桶厂家
            /// </summary>
            [JsonProperty("SUPPLIER")]
            public string Supplier { get; set; }

            /// <summary>
            /// 皮重
            /// </summary>
            [JsonProperty("TARE")]
            public string Tare { get; set; }

            /// <summary>
            /// 桶规格
            /// </summary>
            [JsonProperty("PACKING_SIZE")]
            public string PackingSize { get; set; }

            /// <summary>
            /// 产品编码
            /// </summary>
            [JsonProperty("PRODUCT_CODE")]
            public string ProductCode { get; set; }

            /// <summary>
            /// 产品批号
            /// </summary>
            [JsonProperty("BATCH_NUMBER")]
            public string BatchNumber { get; set; }

            /// <summary>
            /// 桶清洗状态
            /// </summary>
            [JsonProperty("TEST_CONCLUSION")]
            public string TestConclusion { get; set; }

            /// <summary>
            /// 润洗次数
            /// </summary>
            [JsonProperty("RWASH_NUM")]
            public string RwashNum { get; set; }


            /// <summary>
            /// 故障代码
            /// </summary>
            [JsonProperty("FAULT_CODES")]
            public string FaultCodes { get; set; }

            /// <summary>
            /// 客户名称
            /// </summary>
            [JsonProperty("name")]
            public string Name { get; set; }

        }


        private checkRfidFromMes checkRfidBackData { get; set; } = new checkRfidFromMes();
        /// <summary>
        /// 查询桶信息返回桶数据
        /// </summary>
        public checkRfidFromMes CheckRfidBackData
        {
            get
            {
                return checkRfidBackData;
            }
            set
            {
                checkRfidBackData = value;
                Notify("CheckRfidBackData");

               
            }

        }
        

        private string postData { get; set; }
        /// <summary>
        /// 校验桶接口返回报文
        /// </summary>
        public string PostData
        {
            get
            {
                return postData;
            }
            set
            {
                postData = value;
                Notify("PostData");
            }

        }

        #endregion

        #region PLCData
        /// <summary>
        /// RFID数据
        /// </summary>
        public class RFIDDataClass
        {
            //桶号
            //桶生产日期
            //使用周期
            //桶生产厂家
            //桶皮重
            //桶规格D2常规吨桶
            //产品编码
            //产品批号
            //清洗状态E＝2代表水洗桶；E=1代表润洗桶；E＝0代表未清洗桶；F＝1代表合格桶；F＝0代表不合格桶
            //润洗次数
            //故障代码
            //客户名称

            public string barrelID { get; set; } = "";
            public string buyTime { get; set; } = "";
            public string serviceTime { get; set; } = "";
            public string supplier { get; set; } = "";
            public string barrelWeight { get; set; } = "";
            public string barrelSize { get; set; } = "";
            public string productCode { get; set; } = "";
            public string batchNum { get; set; } = "";
            public string washState { get; set; } = "";
            public string rinseTimes { get; set; } = "";
            public string faultCodes { get; set; } = "";
            public string costumeName { get; set; } = "";

        }
        /// <summary>
        /// 发送数据
        /// </summary>
        public class SendS7Class
        {
            public bool run { get; set; } = false;  // 8

            public bool Done { get; set; } = false; //8
            public bool Error { get; set; } = false; //8

            public bool bit { get; set; } = false; // 8

            public byte[] barrelMessage { get; set; } = new byte[128];




        }
        /// <summary>
        /// 发送数据   20251118czq
        /// 
        /// </summary>
        public class SendS7Class2
        {
            public bool ok { get; set; } = false;
        }
        /// <summary>
        /// 发送数据   20251118czq
        /// 
        /// </summary>
        public class SendS7Class3
        {

            //public string barrelID { get; set; } = "";
            public byte[] barrelID { get; set; } = new byte[6];
        }
        public class MyPlcData
        {
            // 字符串：起始字节0，长度8（和PLC侧String类型长度一致）
            public string MyString { get; set; } = "";

            // 整数：起始字节8（紧跟字符串的8个字节），16位整数（S7DataType.Int）
            public int MyInt { get; set; } = 0;
        }

        public UpdateWaitClearResponse updatewaitClear { get; set; } = new UpdateWaitClearResponse();
        public class UpdateWaitClearResponse
        {
            [JsonProperty("Code")]
            public int Code { get; set; }

            [JsonProperty("Result")]
            public bool Result { get; set; }

            [JsonProperty("Data")]
            public List<UpdateWaitClearData> Data { get; set; }


            [JsonProperty("Info")]
            public string Info { get; set; }
        }

        private SendS7Class sendS7ClassData { get; set; } = new SendS7Class();
        public SendS7Class SendS7ClassData
        {
            get
            {
                return sendS7ClassData;
            }
            set
            {

                sendS7ClassData = value;
                Notify("SendS7ClassData");
            }


        }

        // 20251118 czq
        private SendS7Class2 sendS7ClassData2 { get; set; } = new SendS7Class2();
        public SendS7Class2 SendS7ClassData2
        {
            get
            {
                return sendS7ClassData2;
            }
            set
            {

                sendS7ClassData2 = value;
                Notify("SendS7ClassData2");
            }

        }


        // 20251118 czq
        private SendS7Class3 sendS7ClassData3 { get; set; } = new SendS7Class3();
        public SendS7Class3 SendS7ClassData3
        {
            get
            {
                return sendS7ClassData3;
            }
            set
            {

                sendS7ClassData3 = value;
                Notify("SendS7ClassData2");
            }

        }


        /// <summary>
        /// 获得数据
        /// </summary>
        public class GetS7Class 
        {
            public bool Request { get; set; } = false;
            public bool DoneACK { get; set; } = false;
            public bool Bit { get; set; } = false;
            public byte[] rfidByte { get; set; }= new byte[10];
            
        }

        private GetS7Class getS7ClassData { get; set; } = new GetS7Class();
        /// <summary>
        /// 获得数据
        /// </summary>
        public GetS7Class GetS7ClassData
        {
            get
            {
                return getS7ClassData;
            }
            set
            {
                //仅改变其中一个变量无法通知界面
                getS7ClassData = value;
                Notify("GetS7ClassData");
            }

        }


        private RFIDDataClass _RFIDData { get; set; }=new RFIDDataClass();
        public RFIDDataClass RFIDData
        {
            get
            {
                return _RFIDData;
            }
            set
            {
                //仅改变其中一个变量无法通知界面
                _RFIDData = value;
                Notify("RFIDData");
            }

        }


        #endregion
    }
}