using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using ViewModels.Log;
using ViewModels.SQL;


namespace ViewModels.Plan
{
    public class PlanViewModel : INotifyPropertyChanged
    {

        /// <summary>
        /// 加载类初始化
        /// </summary>
        public PlanViewModel()
        {



        }

        #region 计划查看
        /// <summary>
        /// 查询条件
        /// </summary>
        public static List<string> selectItem { get; set; } = new List<string>
        {
                "无",
                "按编制时间",
                "按下发时间",
            
        };
        private int selectCon { get; set; } =0;
        /// <summary>
        /// 筛选条件目录
        /// </summary>
        public int SelectCon
        {
            get
            {
                return selectCon;
            }
            set
            {
                selectCon = value;
                Notify("SelectCon");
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
                Notify("SselectProductName");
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
        private int selectGetStatus { get; set; } = 0;
        /// <summary>
        /// 获取状态
        /// </summary>
        public int SelectGetStatus
        {
            get
            {
                return selectGetStatus;
            }
            set
            {
                selectGetStatus = value;
                Notify("SelectGetStatus");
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
                Notify("selectEndTime");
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
        public string _bindingStr { get; set; }
        public string bindingStr
        {
            get { return _bindingStr; }
            set
            {
                _bindingStr = value;
                Notify("bindingStr");
            }
        }
        public void SetString(string str)
        {
            bindingStr = str;
        }
        /// <summary>
        /// 显示用类
        /// </summary>
        public class GrourpValue: PlanViewModel
        {
            public int ID { get; set; }
            public string productName { get; set; }
            public string productNum { get; set; }

            public string materialCode { get; set; }
            public string createTime { get; set; }
            
            public string targetValue { get; set; }
            public string getTime { get; set; }
            public string getStatus { get; set; }
            public RelayCommand DeleteRowPlan
            {
                get
                {
                    return new RelayCommand((arg) =>
                    {
                        string context = arg.ToString();
                        //行内，删除计划
                        deleteRowPlan(context);
                        //MessageBox.Show("Click " + context);
                    });
                }

            }




        }
        private ObservableCollection<GrourpValue> planList = new ObservableCollection<GrourpValue>();
        /// <summary>
        /// 计划数据
        /// </summary>
        public ObservableCollection<GrourpValue> PlanList
        {
            get
            {
                return planList;
            }
            set
            {
                planList = value;
                Notify("PlanList");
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

        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();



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
        /// 查询结果
        /// </summary>
        public DataTable selectPlan()
        {


            DateTime StartTime, EndTime;
            StartTime= SelectStartDate.Date + SelectStartTime.TimeOfDay;
            EndTime= SelectEndDate.Date + SelectEndTime.TimeOfDay;
            TimeSpan timespan = SelectEndDate - SelectStartDate;
            long TicksPerMonth = TimeSpan.TicksPerDay * 31;
            if ((timespan.Ticks - TicksPerMonth) > 0 & (SelectCon != 0))
            {
            
                MessageBox.Show("最大时间查询范围不能超过31天");
                //Dtp_endTime.Value = Dtp_startTime.Value.AddDays(31);
            }
            string sql = "";
            string sql1 = "select  top 2000 * from [dbo].[plan] where ";
            string sql2 = "";
            string sql3 = "";
            string sql4 = "";
            string sql5 = "";
            string sql6 = "";

            if (SelectProductName != null)
            {
                sql2 = "productName  like'%" + SelectProductName + "%'";
            }
            else
            {
                sql2 = " 1=1 ";
            }
            if (SelectBarCode != null)
            {
                sql3 = " and productNum like'%" + SelectBarCode + "%'";
            }
            //下发状态
            if (SelectGetStatus == 0)
            {
                sql4 = "";
            }
            else if (SelectGetStatus == 1)
            {
                sql4 = " and getStatus =0 ";
            }
            else if (SelectGetStatus == 2)
            {
                sql4 = " and getStatus =1 ";
            }


            if (SelectCon == 0)
            {
                sql5 = "";
            }
            else if (SelectCon == 1)
            {
                sql5 = " and createTime between'" + StartTime + "' and '" + EndTime + "'  ";
            }
            else if (SelectCon == 2)
            {
                sql5 = " and  getTime  between'" + StartTime + "' and '" + EndTime + "' ";
            }
         
            sql6 = " order by ID desc ";
            //sql6 = " order by ID desc";

            sql = sql1 + sql2 + sql3 + sql4 + sql5+ sql6;


            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count <= 0)
            {

                MessageBox.Show("未查到记录！");
                return dt;
            }
            else if (dt.Rows.Count >= 2000)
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
        public RelayCommand SearchPlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    PlanList = ToObservableCollection<GrourpValue>(selectPlan());
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }


        #endregion


        #region 计划新增
        /// <summary>
        /// 创建计划类
        /// </summary>

        #region 计划新增,所需元素
        private List<string> classItems { get; set; } = new List<string>
        {
                "134",
                "410",

        };
        /// <summary>
        /// 计划创建条目
        /// </summary>
        public List<string> ClassItems
        {
            get
            {
                return classItems;
            }
            set
            {
                classItems = value;
                Notify("ClassItems");
            }
        }

        private string barCodeB { get; set; } = "21211213";
        /// <summary>
        /// 计划创建，条码前缀
        /// </summary>
        public string BarCodeB
        {
            get
            {
                return barCodeB;
            }
            set
            {
                barCodeB = value;
                Notify("BarCodeB");
            }
        }

        private string barCodeC { get; set; } = "0000";
        /// <summary>
        /// 计划创建，条码后缀
        /// </summary>
        public string BarCodeC
        {
            get
            {
                return barCodeC;
            }
            set
            {
                barCodeC = value;
                Notify("BarCodeC");
            }
        }


        private string weight { get; set; } = 13.6.ToString();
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

        private string creatNum { get; set; } = 100.ToString();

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
        #endregion

        /// <summary>
        /// 创建计划
        /// </summary>
        /// <param name="ProductName">品名</param>
        /// <param name="BarCodeB">条码前缀</param>
        /// <param name="BarCodeC">条码后缀</param>
        /// <param name="TargetValue">目标值</param>
        /// <param name="CreatNum">创建数量</param>
        public void createPlan(string ProductName, string BarCodeB, string BarCodeC, string TargetValue, string CreatNum)
        {
            int barCodeC, num;
            double Weight;
            bool num1, num2, num3;
            //用于判断输入是否未数字
            num1 = int.TryParse(BarCodeC, out barCodeC);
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

                        //barCodeC++;//条码序号加

                        string strBarCodeC = barCodeC.ToString().PadLeft(BarCodeC.Length, '0');
                        string strBarCode = BarCodeB + strBarCodeC;

                        //查询插入条码是否已存在
                        sql = "select * from [dbo].[plan] where barCode='" + strBarCode + "'";

                        SQLOp.OpenConnection();
                        DataTable dt = SQLOp.GetTable(sql);
                        if (dt.Rows.Count <= 0)
                        {
                            //sql = "insert into  [dbo].[plan] (ID,productName,barCode,createTime,targerValue,getStatus) values ('" + strStartNum + "','"
                            //    + Txt_className.Text + "','" + Txt_barCodeB.Text + strBarCodeC + "','" + DateTime.Now.ToLocalTime().ToString() + "','" + Txt_Weight.Text + "',"+0+")";//插入语句
                            sql = string.Format("insert into  [dbo].[plan] (productName,barCode,createTime,targetValue,getStatus) values ('{0}','{1}','{2}','{3}','{4}')",
                             ProductName, strBarCode, DateTime.Now.ToLocalTime().ToString("yyyyMMdd HH:mm:ss.fff"), Weight, 0);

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
                        barCodeC++;//条码序号加
                        if (i == num - 1)
                        {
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
                    createPlan(ClassItems[0], BarCodeB, BarCodeC, Weight, CreatNum);
                    //string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        #endregion

      
        /// <summary>
        /// 行内，删除计划
        /// </summary>
        /// <param name="id">主键</param>
        public void deleteRowPlan(string id)
        {
            string sql = "";
            int num = 0;//删除累加计数

                if (id!="")
            {
                if (MessageBox.Show("是否删除序号：" + id + "的计划？确认删除？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    sql = "delete  from [dbo].[Plan] where ID=" + id;

                    SQLOp.OpenConnection();
                    int j = SQLOp.OperateDate(sql);
                    if (j > 0)
                         num++;
                    if (num>0)
                    {
                        MessageBox.Show("已删除序号：" + id + "。共" + num + "条记录！请重新查询！");
                        //写入日志

                        LogAdd.textLogAdd("删除：" + id + "。共" + num + "条记录！");
                    }
                    else
                    {
                        MessageBox.Show("未找到序号：" + id +  "记录！请重新查询！");
                    }
                }
            
            }

            
        }
        /// <summary>
        /// 删除未下发计划
        /// </summary>
        
        public void deleteNotGetPlan()
        {
            string sql;

            SQLOp.OpenConnection();
            sql = "SELECT * FROM[ZhongHua].[dbo].[plan] where getStatus = 0";
            //int j = op.OperateDate(sql);
            DataTable dt = SQLOp.GetTable(sql);
            
            if (MessageBox.Show("共计查询到未执行计划" + dt.Rows.Count + "条，确认删除？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                sql = "delete  from [dbo].[Plan] where getStatus=0";

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                MessageBox.Show("共计删除未执行计划" + j + "条");
                
                LogAdd.textLogAdd("共计删除未执行计划" + j + "条");
                
            }

            
        }
        /// <summary>
        /// 删除未下发计划命令
        /// </summary>
        public RelayCommand DeleteNotGetPlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                   // string context = arg.ToString();
                    //删除未下发计划
                    deleteNotGetPlan();
                    //MessageBox.Show("Click " + context);
                });
            }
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

