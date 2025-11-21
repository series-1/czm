using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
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
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Analysis.CheckData
{
    public class ViewModel : INotifyPropertyChanged
    {
        public ISeries[] pieSeries { get; set; }
        public ViewModel()
        {


            refers();

        }




        //public ValueSeries[] ValueSeries { get; set; }



        #region bars
        public IEnumerable<ISeries> barSeries { get; set; } = new ObservableCollection<ISeries>
        {
            new ColumnSeries<double>
            {
                Values = new ObservableCollection<double> { 2, 5, 4, -2, 4, -3, 5 }
            }
        };
        #endregion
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

        public void Series()
        {
            var colors = new[]
         {
                new SKColor(179, 229, 252),
                new SKColor(1, 87, 155)
                // ...

                // you can add as many colors as you require to build the gradient
                // by default all the distance between each color is equal
                // use the colorPos parameter in the constructor of the RadialGradientPaint class
                // to specify the distance between each color
            };

            pieSeries = new ISeries[]
            {
                new PieSeries<int>
                {
                    Name = "OK",
                    Values = new []{ OKCount },
                    Stroke = null,
                    Fill = new RadialGradientPaint(colors),
                    Pushout = 10,
                    MaxOuterRadius = 0.9
                },
                new PieSeries<int>
                {
                    Name = "NG",
                    Values = new []{ NGCount },
                    Stroke = null,
                    Fill = new RadialGradientPaint(new SKColor(255, 205, 210), new SKColor(183, 28, 28))
                }
            };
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
        public int NGCount,OKCount;

        public void searchPlan()
        {
            string sql = "";
            DataTable dt;
            ///当日产量
            sql = "select count(*) from [dbo].[checkData] where checkTime between '" +
                StartDateTime + "' and '" + EndDateTime + "'  and checkStatus='1' and (deleteStatus<>'1' or deleteStatus is null)";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                OKCount = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                OKCount = 0;
            }

            sql = "select count(*) from [dbo].[checkData] where checkTime between '" +
                StartDateTime + "' and '" + EndDateTime + "'  and  checkStatus='0' and (deleteStatus<>'1' or deleteStatus is null)";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                NGCount = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                NGCount = 0;
            }

        }

        public  void refers()
        {
            searchAnalysisDataModel();
            searchPlan();
            Series();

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
