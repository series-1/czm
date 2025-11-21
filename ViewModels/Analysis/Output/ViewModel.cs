using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Analysis.Output
{
    public class ViewModel : INotifyPropertyChanged
    {

        #region Output7日产量
        public ViewModel()
        {
            selectPlan();
            Series = new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Name="产量",
                    Values = new ObservableCollection<int>
                    {
                        TodaySub6Output,TodaySub5Output,TodaySub4Output,TodaySub3Output
                        ,TodaySub2Output,TodaySub1Output,TodayOutput
                    },
                }
            };



            XAxes = new List<Axis>
            {
                  new Axis
                {
                    // Use the labels property to define named labels.
                    Labels = new string[] {  "Today-6", "Today-5", "Today-4", "Today-3", "Today-2", "Today-1", "Today" }
                }
            };
        }

        public IEnumerable<ISeries> Series { get; set; }

        public IEnumerable<ICartesianAxis> XAxes { get; set; }
        #endregion
        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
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
        private int todayOutput { get; set; } = 100;
        /// <summary>
        /// 当日产量
        /// </summary>
        public int TodayOutput
        {
            get
            {
                return todayOutput;
            }
            set
            {
                todayOutput = value;
                Notify("TodayOutput");
            }

        }
        private int todaySub1Output { get; set; } = 50;
        /// <summary>
        /// 当日-1产量
        /// </summary>
        public int TodaySub1Output
        {
            get
            {
                return todaySub1Output;
            }
            set
            {
                todaySub1Output = value;
                Notify("TodaySub1Output");
            }

        }
        private int todaySub2Output { get; set; } = 100;
        /// <summary>
        /// 当日-2产量
        /// </summary>
        public int TodaySub2Output
        {
            get
            {
                return todaySub2Output;
            }
            set
            {
                todaySub2Output = value;
                Notify("TodaySub2Output");
            }

        }
        private int todaySub3Output { get; set; } = 100;
        /// <summary>
        /// 当日-3产量
        /// </summary>
        public int TodaySub3Output
        {
            get
            {
                return todaySub3Output;
            }
            set
            {
                todaySub3Output = value;
                Notify("TodaySub3Output");
            }

        }
        private int todaySub4Output { get; set; } = 100;
        /// <summary>
        /// 当日-4产量
        /// </summary>
        public int TodaySub4Output
        {
            get
            {
                return todaySub4Output;
            }
            set
            {
                todaySub4Output = value;
                Notify("TodaySub4Output");
            }

        }
        private int todaySub5Output { get; set; } = 100;
        /// <summary>
        /// 当日-5产量
        /// </summary>
        public int TodaySub5Output
        {
            get
            {
                return todaySub5Output;
            }
            set
            {
                todaySub5Output = value;
                Notify("TodaySub5Output");
            }

        }
        private int todaySub6Output { get; set; } = 100;
        /// <summary>
        /// 当日-6产量
        /// </summary>
        public int TodaySub6Output
        {
            get
            {
                return todaySub6Output;
            }
            set
            {
                todaySub6Output = value;
                Notify("TodaySub6Output");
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


        //}
        /// <summary>
        /// 查询结果
        /// </summary>
        public void selectPlan()
        {
            DateTime zeroTime= new DateTime(2022, 5, 26, 00, 00, 00);
            
            try
            {


                string sql = "";
                DataTable dt;
                ///当日产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.Date +
                   zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(1).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodayOutput = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodayOutput = 0;
                }

                ///当日-1产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-1).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(0).Date+ zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub1Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub1Output = 0;
                }

                ///当日-2产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-2).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(-1).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub2Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub2Output = 0;
                }
                ///当日-3产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-3).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(-2).Date+zeroTime.TimeOfDay).ToString()  + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub3Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub3Output = 0;
                }
                ///当日-4产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-4).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(-3).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub4Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub4Output = 0;
                }
                ///当日-5产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-5).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(-4).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub5Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub5Output = 0;
                }
                ///当日-6产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (DateTime.Now.AddDays(-6).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (DateTime.Now.AddDays(-5).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    TodaySub6Output = Convert.ToInt32(dt.Rows[0][0]);
                }
                else
                {
                    TodaySub6Output = 0;
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
