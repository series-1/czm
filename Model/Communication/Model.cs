using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Model.Com
{
    public  class Model 
    {

        public static event PropertyChangedEventHandler StaticPropertyChanged; //实现接口

        /// <summary>
        /// 判断属性改变，并通知
        /// </summary>
        /// <param name="propertyName"></param>
        protected static  void Notify(string propertyName)
        {
            StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(propertyName));
            //PropertyChangedEventHandler handler = this.PropertyChanged;
            //if (handler != null)
            //    handler(this, new PropertyChangedEventArgs(propertyName));
        }
        public static string LoginUserName { get; set; }
        /// <summary>
        /// 登录用户名
        /// </summary>


        public partial class checkRfidFromMes
        {
            /// <summary>
            /// 参数信息
            /// </summary>
            [JsonProperty("data", NullValueHandling = NullValueHandling.Ignore)]
            public checkRfidDataFromMes Data { get; set; }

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
        ///
        /// barrel
        /// </summary>
        public  partial class checkRfidDataFromMes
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
            /// 周期单位
            /// </summary>
            [JsonProperty("code")]
            public string Code { get; set; }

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


        private static checkRfidFromMes checkRfidBackData { get; set; } = new checkRfidFromMes();
        /// <summary>
        /// 查询桶信息返回桶数据
        /// </summary>
        public static checkRfidFromMes CheckRfidBackData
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
    }
}
