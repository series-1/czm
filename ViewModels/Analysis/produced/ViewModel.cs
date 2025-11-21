using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Kernel.Sketches;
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
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Analysis.produced
{
    public class ViewModel : INotifyPropertyChanged
    {

        #region 生产表




        public ViewModel()
        {
            searchAnalysisDataModel();
            selectPlan();
            initSeries();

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
        public SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        public LogAdd LogAdd = new LogAdd();

        public IEnumerable<ISeries> Series { get; set; }

        public List<Axis> XAxes { get; set; }

        public List<Axis> YAxes { get; set; }




        public void initSeries()
        {
            Series = new ObservableCollection<ISeries>
            {
                new RowSeries<int>
                {
                    Name = "数量",
                    Values = new ObservableCollection<int> { PlanCount, PlanDoneCount, PlanRemainCount},
                },
                //new RowSeries<int>
                //{
                //    Name = "Projected",
                //    Values = new ObservableCollection<int> { 300, 450, 400, 280 },
                //    Fill = null
                //}
            };

            YAxes = new List<Axis>
            {
                //new Axis
                //{
                //    // Use the labels property to define named labels.
                //    Labels = new string[] { "计划", "已生产", "未生产",  }
                //}
                new Axis
                {
                    Name = "", // sample strings => "こんにちは" "你好" "أهلا"

                    NamePaint = new SolidColorPaint
                    {
                        Color = SKColors.Red,
                        //FontFamily = LiveChartsSkiaSharp.MatchChar('أ'), // Arab 
                        //FontFamily = LiveChartsSkiaSharp.MatchChar('あ'), // Japanease 
                        FontFamily = LiveChartsSkiaSharp.MatchChar('你') // Chinese 汉语 sample
                        //FontFamily = "Times New Roman"
                    },

                    // Use the Label property to indicate the format of the labels in the axis
                    // The Labeler takes the value of the label as parameter and must return it as string
                    //Labeler = (value) => "Day " + value,
                    Labels = new string[] { "计划", "已生产", "未生产",  },
                     LabelsPaint = new SolidColorPaint
                    {
                        Color = SKColors.DarkGray,
                        //FontFamily = LiveChartsSkiaSharp.MatchChar('أ'), // Arab 
                        //FontFamily = LiveChartsSkiaSharp.MatchChar('あ'), // Japanease 
                        FontFamily = LiveChartsSkiaSharp.MatchChar('计') // Chinese 汉语 sample
                        //FontFamily = "Times New Roman"
                    },
                    // The MinStep property lets you define the minimum separation (in chart values scale)
                    // between every axis separator, in this case we don't want decimals,
                    // so lets force it to be greater or equals than 1
                    MinStep = 1
                }
            };

            XAxes = new List<Axis>
            {
                new Axis
                {
                    // Now the Y axis we will display labels as currency
                    // LiveCharts provides some common formatters
                    // in this case we are using the currency formatter.
                    Labeler = Labelers.Default

                    // you could also build your own currency formatter
                    // for example:
                    // Labeler = (value) => value.ToString("C")

                    // But the one that LiveCharts provides creates shorter labels when
                    // the amount is in millions or trillions
                }
            };


        }

        /// <summary>
        /// 计划数量
        /// </summary>
        public int planCount { get; set; } = 100;

        public int PlanCount
        {
            get
            {
                return planCount;
            }
            set
            {
                planCount = value;
                Notify("PlanCount");
            }
        }
        /// <summary>
        /// 计划完成数量
        /// </summary>
        public int planDoneCount { get; set; } = 100;

        public int PlanDoneCount
        {
            get
            {
                return planDoneCount;
            }
            set
            {
                planDoneCount = value;
                Notify("PlanDoneCount");
            }
        }
        /// <summary>
        /// 计划剩余数量
        /// </summary>
        public int planRemainCount { get; set; } = 100;

        public int PlanRemainCount
        {
            get
            {
                return planRemainCount;
            }
            set
            {
                planRemainCount = value;
                Notify("PlanRemainCount");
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


            string sql = "";
            DataTable dt;
            ///计划数量
            sql = "select count(*) from [dbo].[Plan] where createTime between '" + StartDateTime + "' and '" + EndDateTime + "'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                PlanCount = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                PlanCount = 0;
            }

            ///下发数量
            sql = "select count(*) from [dbo].[Plan] where getStatus=1 and createTime between '" + StartDateTime + "' and '" + EndDateTime + "'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                PlanDoneCount = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                PlanDoneCount = 0;
            }

            ///未下发数量
            sql = "select count(*) from [dbo].[Plan] where getStatus=0and createTime between '" + StartDateTime + "' and '" + EndDateTime + "'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                PlanRemainCount = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                PlanRemainCount = 0;
            }

        }

        #endregion
    }
}
