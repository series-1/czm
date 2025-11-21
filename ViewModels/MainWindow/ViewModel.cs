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
namespace ViewModels.MainWindow
{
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

        }


    }
}
