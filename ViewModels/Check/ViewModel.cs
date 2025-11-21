using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Check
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

        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();


        #region 计划查看


        /// <summary>
        /// 站号选项
        /// </summary>
        public static List<string> selectStationItem { get; set; } = new List<string>
        {
            "无",
            "11",
            "12",
            "13",
            "14",
            "21",
            "22",
            "23",
            "24",
        };
        private int stationNum { get; set; } = 0;
        /// <summary>
        /// 站号选项，选中
        /// </summary>
        public int StationNum
        {
            get
            {
                return stationNum;
            }
            set
            {
                stationNum = value;
                Notify("StationNum");
            }

        }
        private string selectProductName { get; set; }
        /// <summary>
        /// 筛选条件,品类
        /// </summary>
        public string SelectProductName
        {
            get
            {
                return selectProductName;
            }
            set
            {
                selectProductName = value;
                Notify("SelectProductName");
            }

        }
        private string selectBarCode { get; set; }
        /// <summary>
        /// 筛选条件,条码
        /// </summary>
        public string SelectBarCode
        {
            get
            {
                return selectBarCode;
            }
            set
            {
                selectBarCode = value;
                Notify("SelectBarCode");
            }
        }
        /// <summary>
        /// 时间查询条件
        /// </summary>
        public static List<string> selectTimeItem { get; set; } = new List<string>
        {
            "无",
            "创建时间",            
            "复重时间",
        };
        private int selectTimeCon { get; set; } = 0;
        /// <summary>
        /// 站号选项，选中
        /// </summary>
        public int SelectTimeCon
        {
            get
            {
                return selectTimeCon;
            }
            set
            {
                selectTimeCon = value;
                Notify("SelectTimeCon");
            }

        }

        private DateTime selectStartDate { get; set; } = DateTime.Now.AddDays(-1);
        /// <summary>
        /// 筛选条件,起始日期
        /// </summary>
        public DateTime SelectStartDate
        {
            get
            {
                return selectStartDate;
            }
            set
            {
                selectStartDate = value;
                Notify("SelectStartDate");
            }
        }
        private DateTime selectStartTime { get; set; } = DateTime.Now.AddDays(-1);
        /// <summary>
        /// 筛选条件,起始时间
        /// </summary>
        public DateTime SelectStartTime
        {
            get
            {
                return selectStartTime;
            }
            set
            {
                selectStartTime = value;
                Notify("SelectStartTime");
            }
        }

        private DateTime selectEndDate { get; set; } = DateTime.Now;
        /// <summary>
        /// 筛选条件,结束日期
        /// </summary>
        public DateTime SelectEndDate
        {
            get
            {
                return selectEndDate;
            }
            set
            {
                selectEndDate = value;
                Notify("SelectEndDate");
            }
        }
        private DateTime selectEndTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 筛选条件,结束时间
        /// </summary>
        public DateTime SelectEndTime
        {
            get
            {
                return selectEndTime;
            }
            set
            {
                selectEndTime = value;
                Notify("SelectEndTime");
            }
        }

        private string selectMaterialCode { get; set; }
        /// <summary>
        /// 筛选条件,物料
        /// </summary>
        public string SlectMaterialCode
        {
            get
            {
                return selectMaterialCode;
            }
            set
            {
                selectMaterialCode = value;
                Notify("SlectMaterialCode");
            }
        }

        /// <summary>
        /// 查询结果
        /// </summary>
        public DataTable selectData()
        {

            String selectStation = selectStationItem[StationNum].ToString();
            DateTime StartTime, EndTime;
            StartTime = SelectStartDate.Date + SelectStartTime.TimeOfDay;
            EndTime = SelectEndDate.Date + SelectEndTime.TimeOfDay;

            TimeSpan timespan = EndTime - StartTime;
            long TicksPerMonth = TimeSpan.TicksPerDay * 31;
            if ((timespan.Ticks - TicksPerMonth) > 0 & (selectTimeCon != 0))
            {
                MessageBox.Show("最大时间查询范围不能超过31天");
                //Dtp_endTime.Value = Dtp_startTime.Value.AddDays(31);
            }
            string sql = "";
            string sql1 = "select top 2000 * from [dbo].[checkData] where ";
            string sql2 = "";
            string sql3 = "";
            string sql4 = "";
            string sql5 = "";
            string sql6 = "";

            if (selectStation != "无")
            {
                sql2 = "stationNum  like'%" + selectStation + "%'";
            }
            else
            {
                sql2 = " 1=1 ";
            }
            if (SelectProductName != null)
            {
                sql3 = "and productName like'%" + SelectProductName + "%'";
            }
            if (SelectBarCode != null)
            {
                sql4 = "and barCode like'%" + SelectBarCode + "%'";
            }
            if (selectTimeCon == 0)
            {
                sql5 = "";
            }
            else if (selectTimeCon == 1)
            {
                sql5 = "and createTime between'" + StartTime + "' and '" + EndTime + "'  ";
            }
            
            else if (selectTimeCon == 2)
            {
                sql5 = "and checkTime between'" + StartTime + "' and '" + EndTime + "' ";
            }
            
           

            sql6 = "and (deleteStatus<>'1' or deleteStatus is null) order by ID  desc";
            //sql6 = " order by ID desc";

            sql = sql1 + sql2 + sql3 + sql4 + sql5 + sql6;

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count <= 0)
            {

                MessageBox.Show("未查到记录！");
                return dt;
            }
            else if (dt.Rows.Count > 2000)
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录大于2000！超出部分未显示，如需要可调整查询方式！");
                return dt;

            }
            else
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录！");
                return dt;
            }




        }


        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand SearchData
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    CheckList = ToObservableCollection<GrourpValue>(selectData());
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        /// <summary>
        /// 重置筛选条件
        /// </summary>
        public void resetSearchCondition()
        {
            StationNum = 0;
            SelectProductName = "";
            SlectMaterialCode = "";
            SelectBarCode = "";
            SelectTimeCon = 0;
            SelectStartDate = DateTime.Now.AddDays(-1);
            SelectStartTime = DateTime.Now.AddDays(-1);
            SelectEndDate = DateTime.Now;
            SelectEndTime = DateTime.Now;

        }

        /// <summary>
        /// 重置筛选条件命令
        /// </summary>
        public RelayCommand ResetSearchCondition
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    resetSearchCondition();
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }
        }

        /// <summary>
        /// 行内，删除数据
        /// </summary>
        /// <param name="id">主键</param>
        public void deleteRowData(string id)
        {
            string sql = "";
            int num = 0;//删除累加计数

            if (id != "")
            {
                if (MessageBox.Show("是否删除序号：" + id + "的数据？确认删除？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    sql = "update [dbo].[checkData] set deleteStatus = '1' where ID = " + id;

                    SQLOp.OpenConnection();
                    int j = SQLOp.OperateDate(sql);
                    if (j > 0)
                        num++;
                    if (num > 0)
                    {
                        MessageBox.Show("已删除序号：" + id + "。共" + num + "条记录！请重新查询！");
                        //写入日志

                        LogAdd.textLogAdd("删除：" + id + "。共" + num + "条记录！");
                    }
                    else
                    {
                        MessageBox.Show("未找到序号：" + id + "记录！请重新查询！");
                    }
                }

            }

        }
        public RelayCommand DeleteRowData
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    string context = arg.ToString();
                    //行内，删除数据
                    deleteRowData(context);
                    //MessageBox.Show("Click " + context);
                });
            }
        }

        #endregion
            /// <summary>
            /// 显示用类
            /// </summary>
        public class GrourpValue : ViewModel
        {
            public int ID { get; set; }
            public string productName { get; set; }
            public string productNum { get; set; }

            public string materialCode { get; set; }
            public string createTime { get; set; }

            public string barCode { get; set; }

            public string stationNum { get; set; }
            public string targetValue { get; set; }

            public string checkWeight { get; set; }
            public string checkStatus { get; set; }

            public string checkTime { get; set; }
            public RelayCommand DeleteRowPlan
            {
                get
                {
                    return new RelayCommand((arg) =>
                    {
                        string context = arg.ToString();
                        //行内，删除计划
                        //deleteRowPlan(context);
                        //MessageBox.Show("Click " + context);
                    });
                }

            }




        }
        private ObservableCollection<GrourpValue> checkList = new ObservableCollection<GrourpValue>();
        /// <summary>
        /// 计划数据
        /// </summary>
        public ObservableCollection<GrourpValue> CheckList
        {
            get
            {
                return checkList;
            }
            set
            {
                checkList = value;
                Notify("CheckList");
            }
        }

        /// <summary>
        /// DataTable转ObservableCollection
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public ObservableCollection<T> ToObservableCollection<T>(DataTable dt) where T : class, new()
        {
            Type t = typeof(T);
            PropertyInfo[] propertys = t.GetProperties();
            ObservableCollection<T> lst = new ObservableCollection<T>();
            string typeName = string.Empty;
            foreach (DataRow dr in dt.Rows)
            {
                T entity = new T();
                foreach (PropertyInfo pi in propertys)
                {
                    typeName = pi.Name;
                    if (dt.Columns.Contains(typeName))
                    {
                        if (!pi.CanWrite) continue;
                        object value = dr[typeName];
                        if (value == DBNull.Value) continue;
                        if (pi.PropertyType == typeof(string))
                        {
                            pi.SetValue(entity, value.ToString(), null);
                        }
                        else if (pi.PropertyType == typeof(int) || pi.PropertyType == typeof(int?))
                        {
                            pi.SetValue(entity, int.Parse(value.ToString()), null);
                        }
                        else if (pi.PropertyType == typeof(DateTime?) || pi.PropertyType == typeof(DateTime))
                        {
                            pi.SetValue(entity, DateTime.Parse(value.ToString()), null);
                        }
                        else if (pi.PropertyType == typeof(float))
                        {
                            pi.SetValue(entity, float.Parse(value.ToString()), null);
                        }
                        else if (pi.PropertyType == typeof(double))
                        {
                            pi.SetValue(entity, double.Parse(value.ToString()), null);
                        }
                        else
                        {
                            pi.SetValue(entity, value, null);
                        }
                    }
                }
                lst.Add(entity);
            }
            return lst;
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
