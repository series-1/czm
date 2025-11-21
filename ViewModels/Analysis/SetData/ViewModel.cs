using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Analysis.SetData
{
    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel()
        {
            searchAnalysisDataModel();
            
            

        }
        
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志库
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
        /// 筛选时间
        /// </summary>
        DateTime StartDateTime = DateTime.Now.AddHours(-12), EndDateTime = DateTime.Now;
        private DateTime selectStartDate { get; set; } = DateTime.Now.AddDays(-1);
        /// <summary>
        /// 筛选条件,起始时间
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
        /// 筛选条件,结束时间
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
        /// <summary>
        /// 查找筛选模型
        /// </summary>
        public void searchAnalysisDataModel()
        {


            //筛选编码
            string code = "1";
            string sql = "select * from [dbo].[analysisDataModel] where code like '%" + code + "%'";

            try
            {
                SQLOp.OpenConnection();
                DataTable dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count > 0)
                {

                    SelectStartDate = Convert.ToDateTime(dt.Rows[0]["startDateTime"].ToString());
                    SelectStartTime = Convert.ToDateTime(dt.Rows[0]["startDateTime"].ToString());
                    SelectEndDate = Convert.ToDateTime(dt.Rows[0]["endDateTime"].ToString());
                    SelectEndTime = Convert.ToDateTime(dt.Rows[0]["endDateTime"].ToString());

                }
                else
                {
                    MessageBox.Show("筛选条目不存在", "警告");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand SearchAnalysisDataModel
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    searchAnalysisDataModel();
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }
        }
        
        public void setData()
        {
            string sql = "";
            DataTable dt;
            string code = "1";
            DateTime StartTime, EndTime;
            StartTime = SelectStartDate.Date + SelectStartTime.TimeOfDay;
            EndTime = SelectEndDate.Date + SelectEndTime.TimeOfDay;
            ///当日产量
            sql = "update [dbo].[analysisDataModel] set startDateTime='" + StartTime+ "', endDateTime='"+ EndTime+ "' where code like '%" + code + "%'" ;//查询语句
            try
            {
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
            }
            catch (Exception)
            {

                throw;
            }
            
            
        }
        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand SetData
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    setData();
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }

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
    }
}
