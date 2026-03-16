using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
using ViewModels.Account;
using WpfMES.Views;

using WpfMES.Views.Account;

// 20251204

namespace WpfMES
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        public MainWindow()
        {
            InitializeComponent();
        
            

            this.MaxHeight = SystemParameters.WorkArea.Height;
            
            this.frmMain.Navigate(new Uri("Views/Produce/produceDataPage" + ".xaml", UriKind.Relative));

     
        }

        
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            try
            {
                DragMove();
            }
            catch (Exception)
            {

                //throw;
            }
            
        }


        private void btnChangePage(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            this.frmMain.Refresh();
            this.frmMain.Navigate(new Uri(btn.Tag.ToString() + ".xaml", UriKind.Relative));
        }

        private void BtnWin(object sender, RoutedEventArgs e)
        {

            Button btn = sender as Button;
            if (btn.Tag.ToString() == "btnMini")
            {
                
                    this.WindowState = WindowState.Minimized;
                ResizeMode = ResizeMode.CanResize;

            }
            if (btn.Tag.ToString() == "btnMax")
            {
                this.MaxHeight = SystemParameters.WorkArea.Height;
                ResizeMode = ResizeMode.NoResize;
                this.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
                
            }
            if (btn.Tag.ToString() == "btnClose")
            {
                System.Environment.Exit(0);
                this.Close();


            }



        }

        private bool __isLeftHide = false;
        private void spliter_MouseLeftButtonDown(object sender, RoutedEventArgs e)
        {
            //Left Bar hide and show
            __isLeftHide = !__isLeftHide;
            if (__isLeftHide)
            {
                this.g0.RowDefinitions[0].Height = new GridLength(1d);
                this.gridForm.ColumnDefinitions[0].Width = new GridLength(1d);
            }
            else
            {
                this.g0.RowDefinitions[0].Height = new GridLength(30d);
                this.gridForm.ColumnDefinitions[0].Width = new GridLength(150d);
            }
        }

        private void BtnLoginOut(object sender, RoutedEventArgs e)
        {
           //Login loginW = new Login();
            
            //this.Close();
            //loginW.Show();
            
        }

    }
}
