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

namespace ViewModels.Analysis.StationProduced
{
    public class ViewModel : INotifyPropertyChanged
    {

        #region StationProduced站产量
        public ViewModel()
        {
            searchAnalysisDataModel();
            SearchPlan();
            StationProducedSeries = new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Name="产量",
                    Values = new ObservableCollection<int>
                    {
                         outPut21, outPut12, outPut13, outPut14, outPut21, outPut22, outPut23, outPut24
        },
                }
            };



            XAxes = new List<Axis>
            {
                  new Axis
                {
                    // Use the labels property to define named labels.
                    Labels = new string[] { "11", "12", "13", "14", "21", "22", "23", "24" }
                }
            };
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

        public IEnumerable<ISeries> StationProducedSeries { get; set; }

        public IEnumerable<ICartesianAxis> XAxes { get; set; }
        #endregion

        /// <summary>
        /// 各站产量
        /// </summary>
        int outPut11, outPut12, outPut13, outPut14, outPut21, outPut22, outPut23, outPut24;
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
        public void SearchPlan()
        {
            string sql = "";
            DataTable dt;
            ///当日产量
            sql = "select count(*) from [dbo].[productData] where endTime between '" + 
                StartDateTime + "' and '" + EndDateTime  + "' and stationNum='11'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut11 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut11 = 0;
            }

            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='12'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut12 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut12 = 0;
            }


            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='13'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut13 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut13 = 0;
            }

            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='14'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut14 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut14 = 0;
            }

            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='21'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut21 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut21 = 0;
            }

            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='22'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut22 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut22 = 0;
            }


            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='23'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut23 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut23 = 0;
            }

            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='24'";//查询语句
            SQLOp.OpenConnection();
            dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count != 0)
            {
                outPut24 = Convert.ToInt32(dt.Rows[0][0]);
            }
            else
            {
                outPut24 = 0;
            }
        }

    }
}
