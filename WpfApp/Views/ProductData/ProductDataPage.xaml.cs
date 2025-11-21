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
using WpfMES.Views.Produce;

namespace WpfMES.Views.ProductData
{
    /// <summary>
    /// ProductData.xaml 的交互逻辑
    /// </summary>
    public partial class ProductDataPage : Page
    {
        public ProductDataPage()
        {
            InitializeComponent();
        }

        private void PrintText(object sender, SelectionChangedEventArgs e)
        {

        }
        private void btnEditClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                string barrtlID = Convert.ToString(btn.Tag);
                EditProductDataWindow isw = new EditProductDataWindow(barrtlID);
                isw.Title = "编辑";
                isw.Owner = Window.GetWindow(this);//设置父窗口，这样可以在父窗口中居中
                isw.ShowDialog();//模式，弹出！

            }
        }
    }
}
