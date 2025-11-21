using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ViewModels.Base;
using ViewModels.Helper.ViewModel;
using ViewModels.Log;
using ViewModels.SQL;



namespace ViewModels.Account
{
    public class ViewModel : NotifyBase
    {
       public ViewModel()
        {
            themeSet.getTheme();
            themeSet.changeTheme();
        }
        public ThemeSet themeSet { get; set; } = new ThemeSet();
        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();

        private LogAdd LogAdd = new LogAdd();
       


        public UserModel UserModel { get; set; } = new UserModel();
        /// <summary>
        /// 登录
        /// </summary>
        public bool login()
        {
            if (String.IsNullOrEmpty(UserModel. LoginUserName) || String.IsNullOrEmpty(UserModel.LoginPassword))
            {
                MessageBox.Show("请输入完整信息", "错误", MessageBoxButton.OK);
                //LoginUserName = "";
                //LoginPassword = "";
                return false;
            }
            else
            {
                try
                {
                    string sql = string.Format("select count(*) from userData where username ='{0}' and  password='{1}'", UserModel.LoginUserName, UserModel.LoginPassword);

                    SQLOprate op = new SQLOprate();
                    op.OpenConnection();
                    DataTable dt = op.GetTable(sql);
                    if (int.Parse(dt.Rows[0]["Column1"].ToString()) > 0)
                    {

                        //委托事件执行
                        //登录成功

                        //LoginOK();

                        //txtUserName.Text = "";
                        UserModel.LoginPassword = "";
                        //写入日志
                        LogAdd add = new LogAdd();
                        add.textLogAdd("用户登录：" + UserModel.LoginUserName);
                        UserModelStatic.LoginUserName = UserModel.LoginUserName;

                        return true;

                    }
                    else
                    {

                        MessageBox.Show("用户名密码输入错误", "提示", MessageBoxButton.OK);
                        //LoginUserName = "";
                        //LoginPassword = "";
                        return false;
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("数据库连接失败，请检查网络连接" + ex);
                    return false;
                }


            }
        }
        /// <summary>
        /// 更改密码
        /// </summary>
        public void changePassword()
        {
            if (UserModel.ModifyUserName == "" || UserModel.ModifyUserName == null)
            {
                MessageBox.Show("用户名不能为空！");
            }
            else if (UserModel.ModifyOldPassword == "" || UserModel.ModifyOldPassword == null)
            {
                MessageBox.Show("原密码不能为空!");
            }
            else if (UserModel.ModifyNewPassword == "" || UserModel.ModifyNewPassword == null)
            {
                MessageBox.Show("新密码不能为空!");
            }
            else if (UserModel.ModifyNewPasswordC == "" || UserModel.ModifyNewPasswordC == null)
            {
                MessageBox.Show("确认密码不能为空!");
            }
            else if (UserModel.ModifyNewPassword != UserModel.ModifyNewPasswordC && (UserModel.ModifyNewPassword != "" || UserModel.ModifyNewPassword != null))
            {
                MessageBox.Show("密码和确认密码不相符!");
                
            }
            else if(UserModel.ModifyOldPassword == UserModel.ModifyNewPassword && (UserModel.ModifyOldPassword != "" || UserModel.ModifyOldPassword != null))
            {
                MessageBox.Show("新密码和原密码不能相同!");
                
            }
            if (UserModel.ModifyUserName !=null && UserModel.ModifyOldPassword !=null && UserModel.ModifyNewPassword !=null && UserModel.ModifyNewPasswordC !=null && UserModel.ModifyOldPassword != UserModel.ModifyNewPassword && UserModel.ModifyNewPassword == UserModel.ModifyNewPasswordC)
            {
                try
                {
                    string sql = string.Format("select count(*) from userData where userName='{0}' and password='{1}'", UserModel.ModifyUserName, UserModel.ModifyOldPassword);
                    SQLOprate op = new SQLOprate();
                    op.OpenConnection();
                    DataTable dt = op.GetTable(sql);

                    if (int.Parse(dt.Rows[0]["Column1"].ToString()) > 0)
                    {

                        string sql2 = string.Format("update userData set password='{0}' where userName='{1}'", UserModel.ModifyNewPassword, UserModel.ModifyUserName);

                        int returnS = op.OperateDate(sql2);
                        if (returnS > 0)
                        {
                            MessageBox.Show("更改成功！", "提示");
                        }

                    }
                    else
                    {
                        MessageBox.Show("账户或密码错误！", "提示");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    //Application.Exit();
                }
                finally
                {

                }
            }
            
        }
        /// <summary>
        /// 更改密码
        /// </summary>
        public void registerUser()
        {
            if (UserModel.RegisterUserName == "" || UserModel.RegisterUserName == null)
            {
                MessageBox.Show("用户名不能为空！");
            }
            else if (UserModel.RegisterPassword == "" || UserModel.RegisterPassword == null)
            {
                MessageBox.Show("密码不能为空!");
            }

            else if (UserModel.RegisterPasswordC == "" || UserModel.RegisterPasswordC == null)
            {
                MessageBox.Show("确认密码不能为空!");
            }
            else if (UserModel.RegisterPassword != UserModel.RegisterPasswordC && (UserModel.RegisterPassword != "" || UserModel.RegisterPassword != null))
            {
                MessageBox.Show("密码和确认密码不相符!");
            }

            if (UserModel.RegisterUserName != null && UserModel.RegisterPassword != null && UserModel.RegisterPassword != null && UserModel.RegisterPasswordC != null  && UserModel.RegisterPassword == UserModel.RegisterPasswordC)
            {
                try
                {
                    string sql = string.Format("select count(*) from userData where userName='{0}'", UserModel.RegisterUserName);
                    SQLOprate op = new SQLOprate();
                    op.OpenConnection();
                    DataTable dt = op.GetTable(sql);

                    if (int.Parse(dt.Rows[0]["Column1"].ToString()) == 0)
                    {

                        string sql2 = string.Format("insert into  userData   (userName,password) values ('{0}' ,'{1}')", UserModel.RegisterUserName, UserModel.RegisterPassword);

                        int returnS = op.OperateDate(sql2);
                        if (returnS > 0)
                        {
                            MessageBox.Show("注册成功！", "提示");
                        }

                    }
                    else
                    {
                        MessageBox.Show("账户已存在！", "提示");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    //Application.Exit();
                }
                finally
                {

                }
            }
        }


        /// <summary>
        /// 创建计划命令，RelayCommand类
        /// </summary>

            //public DelegateCommand<System.Windows.Controls.PasswordBox> Login
            //{
            //    get
            //    {
            //        //return new DelegateCommand<string>((Window) =>
            //        //{
            //        //    Window.Close();

            //        //    MessageBox.Show("Window");

            //        //});
            //        return new DelegateCommand<System.Windows.Controls.PasswordBox>((arg) =>
            //        {
            //            //Window.GetWindow(arg).Close();
            //            //new DelegateCommand<System.Windows.Controls.PasswordBox>(Login)).Value;

            //        });




            //    }
            //}

            /// <summary>
            /// 更改密码
            /// </summary>
        public RelayCommand ChangePassword
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    changePassword();
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        public RelayCommand RegisterUser
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    registerUser();
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        /// <summary>
        /// 登录事件
        /// </summary>
        public DelegateCommand<Window> Login
        { 
            get
            {
                
                
                    return new DelegateCommand<Window>(CloseWindow);
                


            }

        }

        //public MainViewModel()
        //{
        //    CloseWindowCommand = new DelegateCommand<Window>(CloseWindow);
        //}
        /// <summary>
        /// 跳转到主窗口
        /// </summary>
        /// <param name="window"></param>
        private void CloseWindow(Window window)
        {
            bool loginS = login();
        if (loginS)
            {
                if (window != null)
                {
                    //打开主窗口
                    WindowManager.Show("MainWindow", null);
                    //关闭当前窗口
                    window.Close();
                    
                    
                }
                //Window wdw = new Window(WpfMES.Views.Account.Login);
                //ShowWindow(wdw);
            }
                
  
        }
  
    }
        public static class PasswordHelper
        {

            public static readonly DependencyProperty PasswordProperty =
                DependencyProperty.RegisterAttached("Password",
                typeof(string), typeof(PasswordHelper),
                new FrameworkPropertyMetadata(string.Empty, OnPasswordPropertyChanged));

            public static readonly DependencyProperty AttachProperty =
                DependencyProperty.RegisterAttached("Attach",
                typeof(bool), typeof(PasswordHelper), new PropertyMetadata(false, Attach));

            private static readonly DependencyProperty IsUpdatingProperty =
               DependencyProperty.RegisterAttached("IsUpdating", typeof(bool),
               typeof(PasswordHelper));


            public static void SetAttach(DependencyObject dp, bool value)
            {
                dp.SetValue(AttachProperty, value);
            }

            public static bool GetAttach(DependencyObject dp)
            {
                return (bool)dp.GetValue(AttachProperty);
            }

            public static string GetPassword(DependencyObject dp)
            {
                return (string)dp.GetValue(PasswordProperty);
            }

            public static void SetPassword(DependencyObject dp, string value)
            {
                dp.SetValue(PasswordProperty, value);
            }

            private static bool GetIsUpdating(DependencyObject dp)
            {
                return (bool)dp.GetValue(IsUpdatingProperty);
            }

            private static void SetIsUpdating(DependencyObject dp, bool value)
            {
                dp.SetValue(IsUpdatingProperty, value);
            }

            private static void OnPasswordPropertyChanged(DependencyObject sender,
                DependencyPropertyChangedEventArgs e)
            {
                PasswordBox passwordBox = sender as PasswordBox;
                if (passwordBox != null)
                {
                    passwordBox.PasswordChanged -= PasswordChanged;

                    if (!(bool)GetIsUpdating(passwordBox))
                    {
                        passwordBox.Password = (string)e.NewValue;
                    }
                    passwordBox.PasswordChanged += PasswordChanged;
                }
            }

            private static void Attach(DependencyObject sender,
                DependencyPropertyChangedEventArgs e)
            {
                PasswordBox passwordBox = sender as PasswordBox;

                if (passwordBox == null)
                    return;

                if ((bool)e.OldValue)
                {
                    passwordBox.PasswordChanged -= PasswordChanged;
                }

                if ((bool)e.NewValue)
                {
                    passwordBox.PasswordChanged += PasswordChanged;
                }
            }

            private static void PasswordChanged(object sender, RoutedEventArgs e)
            {
                PasswordBox passwordBox = sender as PasswordBox;
                if (passwordBox != null)
                {
                    SetIsUpdating(passwordBox, true);
                    SetPassword(passwordBox, passwordBox.Password);
                    SetIsUpdating(passwordBox, false);
                }
            }
        }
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

        public class DelegateCommand<T> : ICommand
        {
            private readonly Action<T> _executeMethod = null;
            private readonly Func<T, bool> _canExecuteMethod = null;

            public DelegateCommand(Action<T> executeMethod)
                : this(executeMethod, null)
            { }

            public DelegateCommand(Action<T> executeMethod, Func<T, bool> canExecuteMethod)
            {
                if (executeMethod == null)
                    throw new ArgumentNullException("executeMetnod");
                _executeMethod = executeMethod;
                _canExecuteMethod = canExecuteMethod;
            }

            #region ICommand 成员
            /// <summary>
            ///  Method to determine if the command can be executed
            /// </summary>
            public bool CanExecute(T parameter)
            {
                if (_canExecuteMethod != null)
                {
                    return _canExecuteMethod(parameter);
                }
                return true;

            }

            /// <summary>
            ///  Execution of the command
            /// </summary>
            public void Execute(T parameter)
            {
                if (_executeMethod != null)
                {
                    _executeMethod(parameter);
                }
            }

            #endregion


            event EventHandler ICommand.CanExecuteChanged
            {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }

            #region ICommand 成员

            public bool CanExecute(object parameter)
            {
                if (parameter == null && typeof(T).IsValueType)
                {
                    return (_canExecuteMethod == null);

                }

                return CanExecute((T)parameter);
            }

            public void Execute(object parameter)
            {
                Execute((T)parameter);
            }

            #endregion


        }

    
}

