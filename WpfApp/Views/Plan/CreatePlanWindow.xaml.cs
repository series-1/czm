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


namespace WpfMES.Views.Plan
{
    /// <summary>
    /// CreatPlan.xaml 的交互逻辑
    /// </summary>
    public partial class CreatePlanWindow : Window
    {
        public CreatePlanWindow()
        {
            InitializeComponent();
            



        }
      
        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnCreatClick(object sender, RoutedEventArgs e)
        {
            
        }

        private void BtnCancelClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cboClassNameChange(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnNewClassPopupClick(object sender, RoutedEventArgs e)
        {
            pop1.IsOpen = false;
            pop1.IsOpen = true;
        }

        private void btnNewClassClick(object sender, RoutedEventArgs e)
        {
            if (txtNewClass.Text!="")
            {
                ClassItems.Add(txtNewClass.Text);
            }
            
            pop1.IsOpen = false;
        }



        /// <summary>
        /// 品类
        /// </summary>
        public static List<string> ClassItems { get; set; }= new List<string>
            {
                "苹果",
                "梨",
                "桔子",
                "桃子"
            };


    }
}
