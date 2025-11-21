using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using ViewModels.Plan;

namespace WpfMES.Views.ProductData
{
    /// <summary>
    /// CreatPlan.xaml 的交互逻辑
    /// </summary>
    public partial class EditProductDataWindow : Window
    {
        public  string ids;
        public EditProductDataWindow(string  barrelID)
        {
            

            ids = barrelID;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;//在父窗口中居中
            InitializeComponent();

            //这个赋值像屎一样
            txtBarrelID.Text = ids.ToString();

        }
        public void setID()
        {
            txtBarrelID.Text = ids.ToString();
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

        private void BtnCancelClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
