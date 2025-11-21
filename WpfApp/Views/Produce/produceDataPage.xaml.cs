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

namespace WpfMES.Views
{
 
    public partial class produceDataPage : Page
    {
        public produceDataPage()
        {
            InitializeComponent();
            this.aList = new List<object>();
            dataBingding();
          
        }
        public struct GrourpValue
        {
            public int ID { get; set; }
            public string num { get; set; }
            public string txt { get; set; }
        }
        public List<object> aList { get; set; }


        public void dataBingding()
        {
            
            GrourpValue ps1 = new GrourpValue();//单行数据
            ps1.ID = 111;
            ps1.num = "20180907";
            aList.Add(ps1);
            ps1.ID = 111;
            ps1.num = "20180907";
            aList.Add(ps1);





        }

        private void PrintText(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnEditClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                int id = Convert.ToInt32(btn.Tag);
                EditProduceDataWindow isw = new EditProduceDataWindow(id);
                isw.Title = "编辑";
                isw.Owner = Window.GetWindow(this);//设置父窗口，这样可以在父窗口中居中
                isw.ShowDialog();//模式，弹出！

            }
        }
    }
}
