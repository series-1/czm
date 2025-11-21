using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using RestSharp;
using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Windows.Input;
using System.Data;
using Org.BouncyCastle.Asn1.Ocsp;
using System.IO;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using static ViewModels.Http.ViewModel;
using ViewModels.GlobalData;
using ViewModels.Log;

namespace ViewModels.Http
{
    public class ViewModel : INotifyPropertyChanged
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
        private RestClient client;
        private RestRequest request;

        
        public ViewModel()
        {
            var options = new RestClientOptions()
            {
                ThrowOnAnyError = true,  //设置不然不会报异常
                MaxTimeout = 2000
            };
            client = new RestClient(options);
        }

        #region 校验桶信息
        /// <summary>
        /// 查询接口类，用于生成json
        /// </summary>
        public class checkRfidRequest
        {
            
            [JsonProperty("packingCode")]
            public string PackingCode { get; set; }
        }


        public class UpdateWaitClearRequest
        {
            [JsonProperty("packingCode")]  // 注意：根据接口实际字段是否有空格调整（文档示例有空格，需确认）
            public string PackingCode { get; set; }
        }

        public class UpdateWaitClearData
        {
            [JsonProperty("packingCode")]
            public string PackingCode { get; set; }
        }

        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        /// <summary>
        /// 查询RFID数据
        /// </summary>
        /// <param name="barrelID"></param>
        /// <returns></returns>
        public String checkRfidPost(string barrelID)
        {

            checkRfidRequest checkRfidDataRequestData = new checkRfidRequest();
            checkRfidDataRequestData.PackingCode = barrelID;
            //校验桶号信息接口
            string url = "http://172.23.34.27:8080/apps/tt-api/api/checkRfid";
            //测试接口
            //string url = "https://mock.apifox.com/m1/3655150-0-default/checkRfidPost";

            string str = JsonConvert.SerializeObject(checkRfidDataRequestData);
            try
            {
                return Post(url, str);
                //CheckRfidBackData = JsonConvert.DeserializeObject<checkRfidFromMes>(CheckRfidData);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"失败:网络错误:{ex.ToString()}");
                return "false";

            }
        }
        /// <summary>
        /// 上传压残数据接口
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public String UpdatePressDataPost(string str)
        {


            //上传压残数据接口
            string url = "http://172.23.34.27:8080/apps/tt-api/api/externalUpdatePackingData";
            
            

            try
            {
                return Post(url, str);



            }
            catch (Exception ex)
            {
                Console.WriteLine($"失败:网络错误:{ex.ToString()}");
                return "false";

            }
        }

        /// <summary>
        /// 上传润洗数据接口
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public String UpdateRinseDataPost(string str)
        {


            //上传润洗数据接口
            string url = "http://172.23.34.27:8080/apps/tt-api/api/updateClearData";
            //测试接口
            //string url = "https://mock.apifox.com/m1/3655150-0-default/clearLineUpdateData";

            try
            {
                return Post(url, str);
                


            }
            catch (Exception ex)
            {
                Console.WriteLine($"失败:网络错误:{ex.ToString()}");
                return "false";

            }
        }

        #endregion


        /// <summary>
        /// 上传待清洗数据
        /// </summary>
        /// <param name="barrelID"></param>
        /// <returns></returns>
        public String updateWaitCleanPost(string barrelID)
        {
            UpdateWaitClearRequest updateWaitClean = new UpdateWaitClearRequest();
            updateWaitClean.PackingCode = barrelID;
            //校验桶号信息接口
            string url = "http://172.23.34.27:8080/apps/tt-api/api/updatewaitclearl";

            string str = JsonConvert.SerializeObject(updateWaitClean);
            try
            {
                return Post(url, str);
                //CheckRfidBackData = JsonConvert.DeserializeObject<checkRfidFromMes>(CheckRfidData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"失败:网络错误:{ex.ToString()}");
                return "false";

            }
        }




        public string Post(string url, string str, string content_type = "application/json; charset=UTF-8")
        {
            try
            {

                this.request = new RestRequest(url)
                    .AddHeader("Content-Type", $"{content_type}; charset=UTF-8")
                    .AddStringBody(str, DataFormat.Json);

                var response = client.Post(request);
                Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(response.Content);


                return jo.ToString();
            }
            catch (Exception ex)
            {
                LogAdd.textLogAdd("post错误，" + url+ "\r\n"+ex.Message); ;
                return "false";
                //return "连接服务器出错：\r\n" + ex.Message;
            }

        }

        public string Get(string url, string content_type = "application/json; charset=UTF-8")
        {
            try
            {
                request = new RestRequest(url);
                var response = client.Get(request);

               



                JObject jo = JObject.Parse(response.Content);
                return jo.ToString();

                //Dictionary<string, object> dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(jo.ToString());
                //print("name=" + dict["name"] + ", sex=" + dict["sex"] + ", age=" + dict["age"]);
            }
            catch (Exception ex)
            {
                return "连接服务器出错：\r\n" + ex.Message;
            }
        }
 

       






        /// <summary>
        /// 命令绑定实现
        /// </summary>
        public class RelayCommand : ICommand
        {
            private readonly Action<object> m_execute;
            private readonly Predicate<object> m_canExecute;

            public RelayCommand(Action<object> execute)
            {
                this.m_execute = execute;
            }

            public RelayCommand(Action<object> execute, Predicate<object> canExecute)
            {
                this.m_execute = execute;
                this.m_canExecute = canExecute;
            }

            public bool CanExecute(object parameter)
            {
                if (m_canExecute == null)
                    return true;

                return m_canExecute(parameter);
            }

            public event EventHandler CanExecuteChanged
            {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }

            public void Execute(object parameter)
            {
                this.m_execute(parameter);
            }
        }
    }
}




        

   

