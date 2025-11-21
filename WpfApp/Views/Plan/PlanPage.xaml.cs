using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;



namespace WpfMES.Views.Plan
{
    /// <summary>
    /// PlanPage.xaml 的交互逻辑
    /// </summary>
    public partial class PlanPage : Page 
    {
        public PlanPage()
        {
            InitializeComponent();

            
  
           

        }
        
        /// <summary>
        /// 累初始化
        /// </summary>
       
        private void PrintText(object sender, SelectionChangedEventArgs e)
        {

        }



        private void btnCreat_Click(object sender, RoutedEventArgs e)
        {
            CreatePlanWindow CreatPlanWindow = new CreatePlanWindow();
            CreatPlanWindow.ShowDialog();
        }

        private void btnFindClick(object sender, RoutedEventArgs e)
        {

           

        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
           
           
        }
        /// <summary>
        /// 编辑信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditClick(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                int id = Convert.ToInt32(btn.Tag);
                EditPlanWindow isw = new EditPlanWindow(id);
                isw.Title = "编辑";
                isw.Owner = Window.GetWindow(this);//设置父窗口，这样可以在父窗口中居中
                isw.ShowDialog();//模式，弹出！
                
            }

        }
    }
}
