using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Log;

namespace ViewModels.Base
{
    public class ThemeSet: NotifyBase
    {
        private Boolean _isDarkTheme { get; set; }

        public Boolean IsDarkTheme
        {
            get { return _isDarkTheme; }
            set
            {
                _isDarkTheme = value; Notify("IsDarkTheme"); 
            }
        }
        
        private readonly PaletteHelper paletteHelper = new PaletteHelper();
        public void changeTheme()
        {
            try
            {
                ITheme theme = paletteHelper.GetTheme();
                if (IsDarkTheme == false)
                {
                    IsDarkTheme = false;
                    saveTheme();
                    theme.SetBaseTheme(Theme.Light);

                }
                else
                {
                    IsDarkTheme = true;
                    saveTheme();
                    theme.SetBaseTheme(Theme.Dark);

                }
                paletteHelper.SetTheme(theme);
            }
            catch (Exception)
            {

                //throw;
            }
           
        }
        public RelayCommandBase ChangeTheme
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    changeTheme();

                });
            }


        }

        public void getTheme()
        {
            string baesePath = AppDomain.CurrentDomain.BaseDirectory;

            string path = string.Format(@"{0}{1}.INI", baesePath, "Confi");

            //声明INI文件类路径
            IniFiles ini = new IniFiles(path);//@使转义字符\有效
            
            if (ini.ExistINIFile())
            {
                //读取数据库登陆信息
                IsDarkTheme = Convert.ToBoolean(ini.IniReadValue("SetData", "IsDarkTheme"));

            }
            else
            {
                string msg = string.Format("{0}路径下的文件未找到 ", path);
                throw new FileNotFoundException(msg);
            }

        }
        public void saveTheme()
        {
            string baesePath = AppDomain.CurrentDomain.BaseDirectory;

            string path = string.Format(@"{0}{1}.INI", baesePath, "Confi");

            //声明INI文件类路径
            IniFiles ini = new IniFiles(path);//@使转义字符\有效
            
            if (ini.ExistINIFile())
            {
                ini.IniWriteValue("SetData", "IsDarkTheme", IsDarkTheme.ToString());
                
               

            }
            else
            {
                string msg = string.Format("{0}路径下的文件未找到 ", path);
                throw new FileNotFoundException(msg);
            }
        }
    }
}
