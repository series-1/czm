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

namespace ViewModels.Analysis.FillData
{
    public class ViewModel 
    {
        public ViewModel()
        {
            refers();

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
        public static IEnumerable<ISeries> seriesCollection { get; set; }

        public IEnumerable<ISeries> SeriesCollection
        {
            get
            {
                return seriesCollection;
            }
            set
            {
                seriesCollection = value;
                Notify("SeriesCollection");
            }
        }
                /// <summary>
                /// 筛选时间
                /// </summary>
                DateTime StartDateTime = DateTime.Now.AddHours(-12), EndDateTime = DateTime.Now;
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


                    StartDateTime = Convert.ToDateTime(dt.Rows[0]["startDateTime"].ToString());
                    EndDateTime = Convert.ToDateTime(dt.Rows[0]["endDateTime"].ToString());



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
        public Double[] liquedWeight = new Double[100];
        public void SearchPlan()
        {
            string sql = "";
            DataTable dt;
            ///当日产量
            sql = "select * from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' ";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                
                liquedWeight = dt.AsEnumerable().Select(d => d.Field<Double>("liquedWeight")).ToArray();

            }
            else
            {
                liquedWeight = new Double[100]; ;
            }
        }
        public void refers()
        {
            searchAnalysisDataModel();
            SearchPlan();
            //var values = new int[100];
            //var r = new Random();
            //var t = 0;

            //for (var i = 0; i < 100; i++)
            //{
            //    t += r.Next(-90, 100);
            //    values[i] = t;
            //}

            //SeriesCollection = new ISeries[] { new LineSeries<float> { Values = values } };
            SeriesCollection = new ISeries[] { new LineSeries<Double> { Values = liquedWeight, Name = "重量KG" } };
            //if (SeriesCollection != null)
            //{
            //    SeriesCollection()
            //}

        }
        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand Refers
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    refers();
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
