using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ViewModels.Base;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Plan.CreatePlan
{
    public class ViewModel : NotifyBase
    {
    


        public ViewModel()
        {
            searchPlanModelList();
            searchPlanModel();
            strDate = (DateTime.Now.Date).ToString("d");
        }



        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        #region 计划新增
        /// <summary>
        /// 创建计划类
        /// </summary>

        #region 计划新增,所需元素

        private string _strDate;

        public string strDate
        {
            get { return _strDate; }
            set { _strDate = value; Notify("strDate"); }
        }

        private string newProductName { get; set; }
        /// <summary>
        /// 新建品类名
        /// </summary>
        public string NewProductName
        {
            get
            {
                return newProductName;
            }
            set
            {
                newProductName = value;
                Notify("NewProductName");
            }
        }
        private ObservableCollection<string> productName { get; set; } = new ObservableCollection<string>();
        /// <summary>
        /// 计划创建条目
        /// </summary>
        public ObservableCollection<string> ProductName
        {
            get
            {
                return productName;
            }
            set
            {
                productName = value;
                Notify("ProductName");
            }
        }

        private int productSelected { get; set; }
        /// <summary>
        /// 选中的产品名
        /// </summary>
        public int ProductSelected
        {
            get
            {
                return productSelected;
            }
            set
            {
                productSelected = value;
                Notify("ProductSelected");
            }
        }

        private string productNumB { get; set; }
        /// <summary>
        /// 计划创建，序号前缀
        /// </summary>
        public string ProductNumB
        {
            get
            {
                return productNumB;
            }
            set
            {
                productNumB = value;
                Notify(" ProductNumB");
            }
        }

        private string productNumC { get; set; }
        /// <summary>
        /// 计划创建，序号后缀
        /// </summary>
        public string ProductNumC
        {
            get
            {
                return productNumC;
            }
            set
            {
                productNumC = value;
                Notify("ProductNumC");
            }
        }


        private string targetValue { get; set; }
        /// <summary>
        /// 计划创建，重量
        /// </summary>
        public string TargetValue
        {
            get
            {
                return targetValue;
            }
            set
            {
                targetValue = value;
                Notify("TargetValue");
            }
        }
        private string materialCode { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialCode
        {
            get
            {
                return materialCode;
            }
            set
            {
                materialCode = value;
                Notify("MaterialCode");
            }
        }
        private string creatNum { get; set; }

        /// <summary>
        /// 计划创建，重量
        /// </summary>
        public string CreatNum
        {
            get
            {
                return creatNum;
            }
            set
            {
                creatNum = value;
                Notify("CreatNum");
            }
        }
        private string _strTips;

        public string strTips
        {
            get { return _strTips; }
            set { _strTips = value; Notify("strTips"); }
        }

        #endregion

        /// <summary>
        /// 创建计划
        /// </summary>
        /// <param name="ProductName">品名</param>
        /// <param name="ProductNumB">条码前缀</param>
        /// <param name="ProductNumC">条码后缀</param>
        /// <param name="TargetValue">目标值</param>
        /// <param name="CreatNum">创建数量</param>
        public void createPlan(string ProductName, string ProductNumB, string ProductNumC, string TargetValue, string MaterialCode, string CreatNum)
        {
            
            int productNumC, num;
            double Weight;
            bool num1, num2, num3;
            //用于判断输入是否未数字
            num1 = int.TryParse(ProductNumC, out productNumC);
            num2 = double.TryParse(TargetValue, out Weight);
            num3 = int.TryParse(CreatNum, out num);

            if (!num1)
            {
                MessageBox.Show("条码序号非数字!", "警告");
            }
            if (!num2)
            {
                MessageBox.Show("重量设定值非数字!", "警告");
            }
            if (!num3)
            {
                MessageBox.Show("产量设定值非数字!", "警告");
            }
            if (num <= 1000)
            {
                if (num1 & num2 & num3)
                {
                    int planCount = 0;

                    for (int i = 0; i < num; i++)
                    {
                        string sql = "";

                        //productNumC++;//条码序号加

                        string strProductNumC = productNumC.ToString().PadLeft(ProductNumC.Length, '0');
                        string strProductNum = ProductNumB + strProductNumC;

                        //查询插入条码是否已存在
                        sql = "select * from [dbo].[plan] where productNum='" + strProductNum + "'";

                        SQLOp.OpenConnection();
                        DataTable dt = SQLOp.GetTable(sql);
                        if (dt.Rows.Count <= 0)
                        {
                            //sql = "insert into  [dbo].[plan] (ID,productName,barCode,createTime,targerValue,getStatus) values ('" + strStartNum + "','"
                            //    + Txt_className.Text + "','" + Txt_productNumB.Text + strProductNumC + "','" + DateTime.Now.ToLocalTime().ToString() + "','" + Txt_Weight.Text + "',"+0+")";//插入语句
                            sql = string.Format("insert into  [dbo].[plan] (productName,productNum,createTime,materialCode,targetValue,getStatus) values ('{0}','{1}','{2}','{3}','{4}','{5}')",
                             ProductName, strProductNum, DateTime.Now.ToLocalTime().ToString("yyyyMMdd HH:mm:ss.fff"), MaterialCode,Weight, 0);

                            int opStatus = SQLOp.OperateDate(sql);
                            if (opStatus > 0)
                            {
                                planCount++;
                            }
                            else
                            {
                                MessageBox.Show("计划插入错误", "警告");
                            }
                        }
                        else
                        {
                            MessageBox.Show("插入条码已存在", "警告");
                            return;
                        }
                        productNumC++;//条码序号加
                        if (i == num - 1)
                        {
                            strTips = "计划编制完成！共" + planCount + "条。";
                            MessageBox.Show("计划编制完成！共" + planCount + "条。");
                            //写入日志

                            LogAdd.textLogAdd("生成计划" + planCount);
                        }

                    }
                }
            }
            else
            {
                MessageBox.Show("生成计划数量不可大于1000", "警告");
            }
        }


        /// <summary>
        /// 创建计划命令，RelayCommand类
        /// </summary>

        public RelayCommand CreatePlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    //创建计划方法
                    createPlan(ProductName[ProductSelected].ToString(), ProductNumB, ProductNumC, TargetValue, MaterialCode, CreatNum);
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        /// <summary>
        /// 查找创建计划模型名称
        /// </summary>
        /// <param name="ProductName"></param>
        public void searchPlanModelList()
        {
            int ProductSelectedIndex;
            ProductSelectedIndex = ProductSelected;
            //清空List
            ProductName.Clear();
            
            
            string sql = "select * from [dbo].[planModel] order by ID desc";

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);

            for (int i = 0; i < dt.Rows.Count; i++)

            {
                if (dt.Rows[i]["productName"] != null)
                    ProductName.Add(dt.Rows[i]["productName"].ToString());

            }
             ProductSelected = ProductSelectedIndex;


        }
        /// <summary>
        /// 创建计划命令，RelayCommand类
        /// </summary>

        public RelayCommand SearchPlanModelList
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    //创建计划方法
                    searchPlanModelList();
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        /// <summary>
        /// 新增计划模型名称
        /// </summary>
        /// <param name="inProductName"></param>
        public void addProductName(string inProductName)
        {

            //查询插入条码是否已存在
            string sql = "select * from [dbo].[planModel] where productName='" + inProductName + "'";

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("插入品类已存在", "警告");

            }
            else
            {

                sql = string.Format("insert into  [dbo].[planModel] (productName) values ('{0}')",
                             inProductName);
                SQLOp.OpenConnection();
                int opStatus = SQLOp.OperateDate(sql);
                if (opStatus > 0)
                {
                    strTips = "品类插入成功";
                    MessageBox.Show("品类插入成功", "提示");
                    searchPlanModelList();
                }
                else
                {
                    MessageBox.Show("品类插入错误", "警告");
                }
            }

        }
        public RelayCommand AddProductName
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    //创建计划方法
                    addProductName(NewProductName);
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }

        /// <summary>
        /// 按产品名查找计划模型
        /// </summary>
        /// <param name="inProductName"></param>
        public void searchPlanModel()
        {
            
                string inProductName;
            //若list内值有变动，判断，重写下标
            if (ProductSelected > ProductName.Count | ProductSelected<0)
            {
                ProductSelected = 0;
            }

            try
            {
                inProductName = ProductName[ProductSelected].ToString();
                string sql = "select * from [dbo].[planModel] where ProductName like '%" + inProductName + "%'";

                SQLOp.OpenConnection();
                DataTable dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count > 0)
                {
                    ProductNumB = dt.Rows[0]["ProductNumB"].ToString();
                    ProductNumC = dt.Rows[0]["ProductNumC"].ToString();
                    TargetValue = dt.Rows[0]["targetValue"].ToString();
                    MaterialCode = dt.Rows[0]["MaterialCode"].ToString();
                    CreatNum = dt.Rows[0]["CreateNum"].ToString();

                }
                else
                {
                    MessageBox.Show("品类不存在", "警告");

                }
            }
            catch( Exception e)
            {
                MessageBox.Show(e.ToString());
            }
            




        }
        /// <summary>
        /// 创建计划命令，RelayCommand类
        /// </summary>

        public RelayCommand SearchPlanModel
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    searchPlanModelList();

                    searchPlanModel();
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }


        /// <summary>
        /// 按产品名删除计划模型
        /// </summary>
        /// <param name="inProductName"></param>
        public void deletePlanModel(string inProductName)
        {


            string sql = "select * from [dbo].[planModel] where ProductName like '%" + inProductName + "%'";

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count > 0)
            {


                if (MessageBox.Show("是否删除计划模型：" + inProductName + "？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    sql = "delete  from [dbo].[planModel] where ProductName='" + inProductName + "'";

                    SQLOp.OpenConnection();
                    int j = SQLOp.OperateDate(sql);
                    MessageBox.Show("删除计划模型：" + inProductName + "。" + j + "条");

                    LogAdd.textLogAdd("删除计划模型：" + inProductName + "。" + j + "条");

                }
            }
            else
            {
                MessageBox.Show("品类不存在", "警告");

            }




        }
        /// <summary>
        /// 创建计划命令，RelayCommand类
        /// </summary>

        public RelayCommand DeletePlanModel
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    deletePlanModel(ProductName[ProductSelected].ToString());
                    searchPlanModelList();
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        #endregion
        /// <summary>
        /// 保存计划模型
        /// </summary>
        /// <param name="ProductName"></param>
        /// <param name="ProductNumB"></param>
        /// <param name="ProductNumC"></param>
        /// <param name="TargetValue"></param>
        /// <param name="MaterialCode"></param>
        /// <param name="CreatNum"></param>
        public void savePlanModel(string ProductName, string ProductNumB, string ProductNumC, string TargetValue, string MaterialCode, string CreatNum)
        {
            int productNumC, num;
            double inTargetValue;
            bool num1, num2, num3;
            //用于判断输入是否未数字
            num1 = int.TryParse(ProductNumC, out productNumC);
            num2 = double.TryParse(TargetValue, out inTargetValue);
            num3 = int.TryParse(CreatNum, out num);

            if (!num1)
            {
                MessageBox.Show("条码序号非数字!", "警告");
            }
            if (!num2)
            {
                MessageBox.Show("重量设定值非数字!", "警告");
            }
            if (!num3)
            {
                MessageBox.Show("产量设定值非数字!", "警告");
            }
            if (num <= 2000)
            {
                if (num1 & num2 & num3)
                {

                    string sql = "";


                    //查询插入条码是否已存在
                    sql = "select * from [dbo].[planModel] where ProductName='" + ProductName + "'";

                    SQLOp.OpenConnection();
                    DataTable dt = SQLOp.GetTable(sql);
                    if (dt.Rows.Count > 0)
                    {
                        //if (MessageBox.Show("插入计划模型已存在，是否覆盖计划模型：" + ProductName + "？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                        //{
                            //sql = "insert into  [dbo].[plan] (ID,productName,barCode,createTime,targerValue,getStatus) values ('" + strStartNum + "','"
                            //    + Txt_className.Text + "','" + Txt_productNumB.Text + strProductNumC + "','" + DateTime.Now.ToLocalTime().ToString() + "','" + Txt_Weight.Text + "',"+0+")";//插入语句
                            sql = string.Format(@"update  [dbo].[planModel] set [productNumB]='{0}',[productNumC]='{1}',[targetValue]='{2}',[MaterialCode]='{3}',[CreateNum]='{4}' where [productName]='{5}'",
                              ProductNumB, ProductNumC, inTargetValue, MaterialCode, CreatNum,ProductName);

                            

                            int opStatus = SQLOp.OperateDate(sql);
                            if (opStatus > 0)
                            {
                                strTips = "保存计划模型完成" + ProductName;
                                //MessageBox.Show("保存计划模型完成" + ProductName);
                                //写入日志

                                LogAdd.textLogAdd("保存计划模型完成" + ProductName);
                            }
                            else
                            {
                                MessageBox.Show("计划插入错误", "警告");
                            }
                        //}
                    }
                    else
                    {
                        MessageBox.Show("计划模型名称不存在", "警告");
                    }





                }
            }
            else
            {
                MessageBox.Show("计划数量不可大于2000", "警告");
            }
        }


        /// <summary>
        /// 保存计划模型命令，RelayCommand类
        /// </summary>

        public RelayCommand SavePlanModel
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    //创建计划方法
                    savePlanModel(ProductName[ProductSelected].ToString(), ProductNumB, ProductNumC, TargetValue, MaterialCode, CreatNum);
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }

        #region 命令类，用于窗体命令绑定
        /// <summary>
        /// 命令类，用于窗体命令绑定
        /// </summary>
        public class RelayCommand : ICommand
        {
            private readonly Action<object> m_execute;
            private readonly Predicate<object> m_canExecute;

            public RelayCommand(Action<object> execute)
            {
                this.m_execute = execute;
            }

            public RelayCommand(Action<object> execute, Predicate<object> canExecute)
            {
                this.m_execute = execute;
                this.m_canExecute = canExecute;
            }

            public bool CanExecute(object parameter)
            {
                if (m_canExecute == null)
                    return true;

                return m_canExecute(parameter);
            }

            public event EventHandler CanExecuteChanged
            {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }

            public void Execute(object parameter)
            {
                this.m_execute(parameter);
            }
        }
        #endregion
    }

}



