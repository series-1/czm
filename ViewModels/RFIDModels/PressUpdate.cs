using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ViewModels.RFIDModels.RinseUpdate;

namespace ViewModels.RFIDModels
{
    public class PressUpdate : INotifyPropertyChanged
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



        #region 上传mes数据

        /// <summary>
        /// 上传统计
        /// </summary>
        private int _updateCount { get; set; }
        public int updateCount
        {
            get
            {
                return _updateCount;
            }
            set
            {
                _updateCount = value;
                Notify("updateCount");
            }

        }

        //上传请求
        private bool _Request { get; set; } = false;
        public bool Request
        {
            get
            {
                return _Request;
            }
            set
            {
                _Request = value;
                Notify("Request");
            }

        }
        //查询执行
        private bool _Run { get; set; } = false;
        public bool Run
        {
            get
            {
                return _Run;
            }
            set
            {
                _Run = value;
                Notify("Run");
            }

        }
        //查询执行完成
        private bool _Done { get; set; } = false;
        public bool Done
        {
            get
            {
                return _Done;
            }
            set
            {
                _Done = value;
                Notify("Done");
            }

        }

        //查询执行错误
        private bool _Error { get; set; } = false;
        public bool Error
        {
            get
            {
                return _Error;
            }
            set
            {
                _Error = value;
                Notify("Error");
            }

        }
        //查询执行完成确认
        private bool _DoneACK { get; set; } = false;
        public bool DoneACK
        {
            get
            {
                return _DoneACK;
            }
            set
            {
                _DoneACK = value;
                Notify("DoneACK");
            }

        }

        private string returnJson { get; set; }
        /// <summary>
        /// 返回报文
        /// </summary>
        public string ReturnJson
        {
            get
            {
                return returnJson;
            }
            set
            {
                returnJson = value;
                Notify("ReturnJson");
            }

        }
        private string requestJson { get; set; }
        /// <summary>
        /// 请求报文
        /// </summary>
        public string RequestJson
        {
            get
            {
                return requestJson;
            }
            set
            {
                requestJson = value;
                Notify("RequestJson");
            }

        }



        private string barrelID { get; set; } = "未获取";
        /// <summary>
        /// 桶号
        /// </summary>
        public string BarrelID
        {
            get
            {
                return barrelID;
            }
            set
            {
                barrelID = value;
                Notify("BarrelID");
            }
        }

        private string barrelWeight { get; set; }
        /// <summary>
        /// 空桶重
        /// </summary>
        public string BarrelWeight
        {
            get
            {
                return barrelWeight;
            }
            set
            {
                barrelWeight = value;
                Notify("BarrelWeight");
            }
        }



        private string weight { get; set; }
        /// <summary>
        /// 计划创建，重量
        /// </summary>
        public string Weight
        {
            get
            {
                return weight;
            }
            set
            {
                weight = value;
                Notify("Weight");
            }
        }


        private string materialCode { get; set; } = "未获取";
        /// <summary>
        /// 计划创建，重量
        /// </summary>
        public string MaterialCode
        {
            get
            {
                return materialCode;
            }
            set
            {
                materialCode = value;
                Notify("MaterialCode");
            }
        }
        private int getStatus { get; set; } = 0;
        /// <summary>
        /// 获取状态
        /// </summary>
        public int GetStatus
        {
            get
            {
                return getStatus;
            }
            set
            {
                getStatus = value;
                Notify("GetStatus");
            }
        }
        private string iD { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public string ID
        {
            get
            {
                return iD;
            }
            set
            {
                iD = value;
                Notify("ID");
            }
        }

        //<summary>
        /// 压残数据上传到mes格式
        /// </summary>
        public class ToMes
        {
            /// <summary>
            /// 包装物编码RFID
            /// </summary>
            [JsonProperty("packingCode", NullValueHandling = NullValueHandling.Ignore)]
            public string barrelID { get; set; }

   
            /// <summary>
            /// 压残时间
            /// </summary>
            [JsonProperty("ycTime", NullValueHandling = NullValueHandling.Ignore)]
            public string pushUpdateTime { get; set; }

            /// <summary>
            /// 压残残夜重量
            /// </summary>
            [JsonProperty("ycWeight", NullValueHandling = NullValueHandling.Ignore)]
            public string liquidWeight { get; set; }

            /// <summary>
            /// 压残后压力
            /// </summary>
            [JsonProperty("ycyl", NullValueHandling = NullValueHandling.Ignore)]
            public string pressAfterPush { get; set; }

            /// <summary>
            /// 压残时长
            /// </summary>
            [JsonProperty("ycLongTime", NullValueHandling = NullValueHandling.Ignore)]
            public string pressOutTime { get; set; }

            /// <summary>
            /// 压残后重量
            /// </summary>
            [JsonProperty("yweight", NullValueHandling = NullValueHandling.Ignore)]
            public string barrelLiquidWeightAfterPress { get; set; }


            /// <summary>
            /// 压残结果，1合格，0状态改为水洗待洗桶
            /// </summary>
            [JsonProperty("ycresult", NullValueHandling = NullValueHandling.Ignore)]
            public string pressResult { get; set; }




            /// <summary>
            /// 调用类型：1:清洗线；2:立库入库；3:立库出库；4:故障调用
            /// </summary>
            [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
            public string type { get; set; } = "1";
            /// <summary>
            /// 调用接口的来源信息
            /// </summary>
            [JsonProperty("source", NullValueHandling = NullValueHandling.Ignore)]
            public string source { get; set; } = "润洗线";

        }
        public class FromMes
        {

            /// <summary>
            /// code
            /// </summary>
            [JsonProperty("Code", NullValueHandling = NullValueHandling.Ignore)]
            public string Code { get; set; }
            /// <summary>
            /// 接口调用结果
            /// </summary>
            [JsonProperty("Result", NullValueHandling = NullValueHandling.Ignore)]
            public bool Result { get; set; }

            /// <summary>
            /// 参数信息
            /// </summary>
            [JsonProperty("Data", NullValueHandling = NullValueHandling.Ignore)]
            public ToMes[] Data { get; set; } = new ToMes[0];
            /// <summary>
            /// 接口调用提示
            /// </summary>
            [JsonProperty("Info")]
            public string Info { get; set; }


        }

        private ToMes _ToMesData { get; set; } = new ToMes();
        /// <summary>
        /// 压残上传到mes数据
        /// </summary>
        public ToMes ToMesData
        {
            get
            {
                return _ToMesData;
            }
            set
            {
                _ToMesData = value;
                Notify("ToMesData");
            }
        }

        private FromMes _FromMesData { get; set; } = new FromMes();
        /// <summary>
        /// 压残上传mes数据反馈
        /// </summary>
        public FromMes FromMesData
        {
            get
            {
                return _FromMesData;
            }
            set
            {
                _FromMesData = value;
                Notify("FromMesData");
            }
        }

        #endregion

    }
}
