using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Account;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.ProductData.EditProduct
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





        #region 编辑桶信息,所需元素
        private string _barrelID { get; set; }
        /// <summary>
        /// 桶号
        /// </summary>
        public string barrelID
        {
            get
            {
                return _barrelID;
            }
            set
            {
                _barrelID = value;
                Notify("barrelID");
            }
        }
        private string _buyTime { get; set; }
        /// <summary>
        /// 桶生产日期
        /// </summary>
        public string buyTime
        {
            get
            {
                return _buyTime;
            }
            set
            {
                _buyTime = value;
                Notify("buyTime");
            }
        }
        private string _serviceTime { get; set; }
        /// <summary>
        /// 使用周期
        /// </summary>
        public string serviceTime
        {
            get
            {
                return _serviceTime;
            }
            set
            {
                _serviceTime = value;
                Notify("serviceTime");
            }
        }

        private string _supplier { get; set; }
        /// <summary>
        /// 桶生产厂家
        /// </summary>
        public string supplier
        {
            get
            {
                return _supplier;
            }
            set
            {
                _supplier = value;
                Notify("supplier");
            }
        }
        private string _barrelWeight { get; set; }
        /// <summary>
        /// 包装桶皮重
        /// </summary>
        public string barrelWeight
        {
            get
            {
                return _barrelWeight;
            }
            set
            {
                _barrelWeight = value;
                Notify("barrelWeight");
            }
        }
        private string _barrelSize { get; set; }
        /// <summary>
        /// 桶规格
        /// </summary>
        public string barrelSize
        {
            get
            {
                return _barrelSize;
            }
            set
            {
                _barrelSize = value;
                Notify("barrelSize");
            }
        }
        private string _productCode { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public string productCode
        {
            get
            {
                return _productCode;
            }
            set
            {
                _productCode = value;
                Notify("productCode");
            }
        }
        private string _batchNum { get; set; }
        /// <summary>
        /// 产品批号
        /// </summary>
        public string batchNum
        {
            get
            {
                return _batchNum;
            }
            set
            {
                _batchNum = value;
                Notify("batchNum");
            }
        }
        private string _washState { get; set; }
        /// <summary>
        /// 桶清洗状态
        /// </summary>
        public string washState
        {
            get
            {
                return _washState;
            }
            set
            {
                _washState = value;
                Notify("washState");
            }
        }
        private string _rinseTimes { get; set; }
        /// <summary>
        ///润洗次数
        /// </summary>
        public string rinseTimes
        {
            get
            {
                return _rinseTimes;
            }
            set
            {
                _rinseTimes = value;
                Notify("rinseTimes");
            }
        }
        private string _faultCodes { get; set; }
        /// <summary>
        /// 故障代码
        /// </summary>
        public string faultCodes
        {
            get
            {
                return _faultCodes;
            }
            set
            {
                _faultCodes = value;
                Notify("faultCodes");
            }
        }
        private string _costumeName { get; set; }
        /// <summary>
        /// 客户名称
        /// </summary>
        public string costumeName
        {
            get
            {
                return _costumeName;
            }
            set
            {
                _costumeName = value;
                Notify("costumeName");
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
        /// 查询桶数据，命令
        /// </summary>
        public RelayCommand SelectProductData
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    string context = arg as string;
                    selectProductData(context);
                    //MessageBox.Show("Click " + context);

                });
            }
        }
        /// <summary>
        /// 编辑桶数据
        /// </summary>
        public RelayCommand EditProductData
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    string context = arg as string;
                    editProductData(barrelID, buyTime, serviceTime, supplier, barrelWeight, barrelSize, productCode, batchNum, washState, rinseTimes, faultCodes, costumeName);
                    

                });
            }
        }

        /// <summary>
        /// 修改结果
        /// </summary>
        public void editProductData(string barrelID, string buyTime, string serviceTime, string supplier, string barrelWeight, string barrelSize, string productCode, string batchNum, string washState, string rinseTimes, string faultCodes, string costumeName)
        {

            string msg = "确定需要修改桶号=" + barrelID + "的记录吗？";
            if (MessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {



                string sql = "";
                int num = 0;//修改条目计数

                sql = string.Format(@"update [ZhongHua].[dbo].[productData] Set [buyTime] ='{0}',[serviceTime]='{1}',[supplier]='{2}',
                                [barrelWeight]='{3}',[barrelSize]='{4}',[productCode]='{5}',[batchNum]='{6}' ,[washState]='{7}' ,[rinseTimes]='{8}' ,[faultCodes]='{9}' ,[costumeName]='{10}' ,[updateTime]='{11}'  where [barrelID]='{12}'",
                            buyTime, serviceTime, supplier, barrelWeight, barrelSize, productCode, batchNum, washState, rinseTimes, faultCodes, costumeName,  DateTime.Now.ToString(), barrelID);

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                if (j > 0)
                    num++;

                MessageBox.Show("已修改" + num + "条桶数据记录！","提示",MessageBoxButton.OK,MessageBoxImage.Information);
                //写入日志

                LogAdd.textLogAdd("已修改" + num + "条桶数据记录！");


            }

        }

        /// <summary>
        /// 查询结果
        /// </summary>
        public void selectProductData(string barrelID1)
        {

            string sql = "";
            string sql1 = "select * from [dbo].[ProductData] where ";
            string sql2 = "";

            if (barrelID1 != null)
            {
                sql2 = "barrelID ='" + barrelID1 + "' ";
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

                MessageBox.Show("未查到记录！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            else if (dt.Rows.Count > 1000)
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录大于1000！超出显示范围！请重新选择查询方式！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);


            }
            else
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                
                barrelID = dt.Rows[0]["barrelID"].ToString().Trim();

                buyTime = dt.Rows[0]["buyTime"].ToString().Trim();
                serviceTime = dt.Rows[0]["serviceTime"].ToString().Trim();
                supplier = dt.Rows[0]["supplier"].ToString().Trim();
                barrelWeight = dt.Rows[0]["barrelWeight"].ToString().Trim();
                barrelSize = dt.Rows[0]["barrelSize"].ToString().Trim();
                productCode = dt.Rows[0]["productCode"].ToString().Trim();
                batchNum = dt.Rows[0]["batchNum"].ToString().Trim();
                washState = dt.Rows[0]["washState"].ToString().Trim();
                rinseTimes = dt.Rows[0]["rinseTimes"].ToString().Trim();
                faultCodes = dt.Rows[0]["faultCodes"].ToString().Trim();
                costumeName = dt.Rows[0]["costumeName"].ToString().Trim();

            }

        }

  

    }
}
