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
using System.Windows.Threading;
using WpfMES.Views.Produce;
//20251204 czq 
using ViewModels.RFIDModels;
using ViewModels.GlobalData;

namespace WpfMES.Views
{
 
    public partial class produceDataPage : Page
    {
        public produceDataPage()
        {
            InitializeComponent();
            this.aList = new List<object>();
            dataBingding();

            //20251204
            this.aList2 = new List<object>();
            GrourpValue2 data1 = new GrourpValue2();
            if (ViewModels.GlobalData.Model.RFIDModel.currentDataNums != "")
            {
                data1.num = ViewModels.GlobalData.Model.RFIDModel.currentDataNums;
            }
            aList2.Add(data1); // 关键：把数据加入aList2
            InitRealTimeTimer();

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



        // 20251204

        // 定义定时器字段（避免被GC回收）
        private DispatcherTimer _realTimeTimer;

        // 初始化实时更新定时器
        private void InitRealTimeTimer()
        {
            _realTimeTimer = new DispatcherTimer();
            _realTimeTimer.Interval = TimeSpan.FromSeconds(1); // 1秒更新一次
            _realTimeTimer.Tick += RealTimeTimer_Tick;
            _realTimeTimer.Start();
        }

        // 定时器触发的实时更新逻辑
        private void RealTimeTimer_Tick(object sender, EventArgs e)
        {
            // 修复：class类型可以正常使用as和!=null判断
            if (aList.Count > 0)
            {
                var latestData = aList2[0] as GrourpValue2; // 现在GrourpValue是class，可正常使用as
                if (latestData != null) // 引用类型可正常和null比较
                {
                    // 给Label赋值实时数据（RealTimeInfo是XAML中Label的x:Name）
                    RealTimeInfo.Content = $"实时：{latestData.num}";
                }
            }
            else
            {
                RealTimeInfo.Content = "暂无实时数据";
            }
        }

        // 修复：将struct改为class（引用类型），解决as和null比较问题
        public class GrourpValue2
        {
            //public int ID { get; set; }
            public string num { get; set; }
            //public string txt { get; set; }
        }

        public List<object> aList2 { get; set; }
    }
}
