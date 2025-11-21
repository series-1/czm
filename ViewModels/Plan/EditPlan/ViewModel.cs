using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Plan.EditPlan
{
    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel()
    {

    }
    /// <summary>
    /// INotifyPropertyChanged,接口实现
    /// </summary>
    public event PropertyChangedEventHandler PropertyChanged; //实现接口
    /// <summary>
    /// 判断属性改变，并通知
    /// </summary>
    /// <param name="propertyName"></param>
    protected virtual void Notify(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        //PropertyChangedEventHandler handler = this.PropertyChanged;
        //if (handler != null)
        //    handler(this, new PropertyChangedEventArgs(propertyName));
    }



    #region 计划新增,所需元素
    private string productName { get; set; } = "未获取";
        /// <summary>
        /// 计划创建条目
        /// </summary>
        public string ProductName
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

    private string productNum { get; set; } = "未获取";
    /// <summary>
    /// 计划创建，条码前缀
    /// </summary>
    public string ProductNum
        {
        get
        {
            return productNum;
        }
        set
        {
                productNum = value;
            Notify("ProductNum");
        }
    }



    private string weight { get; set; } = "未获取";
    /// <summary>
    /// 计划创建，重量
    /// </summary>
    public string Weight
    {
        get
        {
            return weight;
        }
        set
        {
            weight = value;
            Notify("Weight");
        }
    }


        private string materialCode { get; set; } = "未获取";
        /// <summary>
        /// 计划创建，重量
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
        private int getStatus { get; set; } = 0;
        /// <summary>
        /// 获取状态
        /// </summary>
        public int GetStatus
        {
            get
            {
                return getStatus;
            }
            set
            {
                getStatus = value;
                Notify("GetStatus");
            }
        }
        private string iD { get; set; }

    /// <summary>
    /// 计划创建，重量
    /// </summary>
    public string ID
    {
        get
        {
            return iD;
        }
        set
        {
            iD = value;
            Notify("ID");
            //selectPlan(ID);
        }
    }
        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        #endregion

        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand SelectPlan
    {
        get
        {
            return new RelayCommand((arg) =>
            {

                string context = arg as string;
                selectPlan(context);
                //MessageBox.Show("Click " + context);

            });
        }
    }
        /// <summary>
        /// 编辑计划，命令
        /// </summary>
        public RelayCommand EditPlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    string context = arg as string;
                    editPlan(ID, ProductName, ProductNum, Weight, MaterialCode, getStatus);
                    //MessageBox.Show("Click " + context);

                });
            }
        }

        /// <summary>
        /// 修改结果
        /// </summary>
        public void editPlan(string ID, string ProductName, string productNum, string targerValue, string MaterialCode,  int getStatus)
    {

            string msg = "确定需要修改 序号=" + ID + "的记录吗？";
            if (MessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {



                string sql = "";
                int num = 0;//删除条目计数

                sql = string.Format(@"update [ZhongHua].[dbo].[plan] Set [productName] ='{0}',[productNum]='{1}',[createTime]='{2}',
                                [materialCode]='{3}',[targetValue]={4},[getStatus]={5} where [ID]={6}",
                            ProductName, productNum, DateTime.Now.ToString(), MaterialCode, targerValue,  getStatus, ID);

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                if (j > 0)
                    num++;




                MessageBox.Show("已修改" + num + "条记录！");
                //写入日志

                LogAdd.textLogAdd("已修改" + num + "条记录！");


                return;
            }

        }

        /// <summary>
        /// 查询结果
        /// </summary>
        public void selectPlan(string inID)
        {

            string sql = "";
            string sql1 = "select * from [dbo].[plan] where ";
            string sql2 = "";

            if (inID != null)
            {
                sql2 = "ID =" + inID + " ";
            }
            else
            {
                sql2 = " 1=1 ";
            }


            sql = sql1 + sql2;


            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count <= 0)
            {

                MessageBox.Show("未查到记录！");

            }
            else if (dt.Rows.Count > 1000)
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录大于1000！超出显示范围！请重新选择查询方式！");


            }
            else
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录！");
                ID = dt.Rows[0]["ID"].ToString();
                ProductName = dt.Rows[0]["productName"].ToString();
                ProductNum = dt.Rows[0]["productNum"].ToString();
                Weight = dt.Rows[0]["targetValue"].ToString();
                MaterialCode = dt.Rows[0]["materialCode"].ToString();
                GetStatus = Convert.ToInt16( dt.Rows[0]["getStatus"]);
                
            }

        }

    }
}
