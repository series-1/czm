using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MaterialDesignThemes.Wpf;
using ViewModels.Helper.ViewModel;

namespace WpfMES.Views.Account
{
    /// <summary>
    /// Login.xaml 的交互逻辑
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
            
            WindowManager.Register<MainWindow>("MainWindow");
        }
        public bool IsDarkTheme { get; set; }
        private readonly PaletteHelper paletteHelper=new PaletteHelper();
        private void themeToggle_Click(object sender, RoutedEventArgs e)
        {

        }

        private void toggleTheme(object sender, RoutedEventArgs e)
        {
            ITheme theme=paletteHelper.GetTheme();
            if(IsDarkTheme=theme.GetBaseTheme() ==BaseTheme.Dark)
            {
                IsDarkTheme=false;
                theme.SetBaseTheme(Theme.Light);
            }
            else
            {
                IsDarkTheme =true;
                theme.SetBaseTheme(Theme.Dark);

            }
            paletteHelper.SetTheme(theme);
        }

        private void exitApp(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
            System.Environment.Exit(0);
        }
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        private void BtnLogin(object sender, RoutedEventArgs e)
        {
            MainWindow mainW = new MainWindow(); //这是新窗口的类
            this.Close();                                    
            mainW.Show(); //无模式，弹出！
        }
        private void BtnModifyPassword(object sender, RoutedEventArgs e)
        {
            ModifyPassword ModifyPasswordW = new ModifyPassword(); //这是新窗口的类
            this.Close();
            ModifyPasswordW.Show(); //无模式，弹出！
        }


        
    }
}
