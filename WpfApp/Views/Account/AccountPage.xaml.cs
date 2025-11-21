using MaterialDesignThemes.Wpf;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfMES.Views.Account;

namespace WpfMES.Views
{
    /// <summary>
    /// PlanPage.xaml 的交互逻辑
    /// </summary>
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
            
            
        
        }
        private void BtnRegister(object sender, RoutedEventArgs e)
        {
            Register RegisterW = new Register(); //这是新窗口的类

            RegisterW.Show(); //无模式，弹出！
        }
        private void BtnModifyPassword(object sender, RoutedEventArgs e)
        {
            ModifyPassword2 ModifyPasswordW = new ModifyPassword2(); //这是新窗口的类
            
            ModifyPasswordW.Show(); //无模式，弹出！
        }

    }
}
