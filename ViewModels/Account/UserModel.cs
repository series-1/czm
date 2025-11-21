using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Base;

namespace ViewModels.Account
{
     public class UserModel: NotifyBase
    {
        private static string loginUserName { get; set; }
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
        private string loginPassword { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        public string LoginPassword
        {
            get
            {
                return loginPassword;
            }
            set
            {
                loginPassword = value;
                Notify("LoginPassword");
            }

        }
        private string modifyUserName { get; set; }
        /// <summary>
        /// 修改用户名
        /// </summary>
        public string ModifyUserName
        {
            get
            {
                return modifyUserName;
            }
            set
            {
                modifyUserName = value;
                Notify("ModifyUserName");
            }

        }
        private string modifyOldPassword { get; set; }
        /// <summary>
        /// 修改旧密码
        /// </summary>
        public string ModifyOldPassword
        {
            get
            {
                return modifyOldPassword;
            }
            set
            {
                modifyOldPassword = value;
                Notify("ModifyOldPassword");
            }

        }
        private string modifyNewPassword { get; set; }
        /// <summary>
        /// 修改新密码
        /// </summary>
        public string ModifyNewPassword
        {
            get
            {
                return modifyNewPassword;
            }
            set
            {
                modifyNewPassword = value;
                Notify("ModifyNewPassword");
            }

        }
        private string modifyNewPasswordC { get; set; }
        /// <summary>
        /// 修改新密码确认
        /// </summary>
        public string ModifyNewPasswordC
        {
            get
            {
                return modifyNewPasswordC;
            }
            set
            {
                modifyNewPasswordC = value;
                Notify("ModifyNewPasswordC");
            }

        }
        private static string registerUserName { get; set; }
        /// <summary>
        /// 注册用户名
        /// </summary>
        public string RegisterUserName
        {
            get
            {
                return registerUserName;
            }
            set
            {
                registerUserName = value;
                Notify("RegisterUserName");
            }

        }
        private string registerPassword { get; set; }
        /// <summary>
        /// 注册密码
        /// </summary>
        public string RegisterPassword
        {
            get
            {
                return registerPassword;
            }
            set
            {
                registerPassword = value;
                Notify("RegisterPassword");
            }

        }
        private string registerPasswordC { get; set; }
        /// <summary>
        /// 注册确认密码
        /// </summary>
        public string RegisterPasswordC
        {
            get
            {
                return registerPasswordC;
            }
            set
            {
                registerPasswordC = value;
                Notify("RegisterPasswordC");
            }

        }
    }
}
