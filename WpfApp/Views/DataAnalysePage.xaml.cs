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
using ViewModels.Analysis;

namespace WpfMES.Views
{
    /// <summary>
    /// DataAnalysePage.xaml 的交互逻辑
    /// </summary>
    public partial class DataAnalysePage : Page
    {
        public DataAnalysePage()
        {
            InitializeComponent();
            Update();
        }
        public async void Update()
        {
            var vm = (ViewModel)DataContext;
            while (true)
            {
                Application.Current.Dispatcher.Invoke(vm.RefersData);
                await Task.Delay(4500);
            }
        }
    }
}
