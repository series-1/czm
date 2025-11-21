using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Drawing;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using ViewModels.Base;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Analysis
{
    public class ViewModel : NotifyBase
    {

        public ViewModel()
        {
            //设置为当天时间
            setData();

            //从数据库搜索查询时间段
            searchAnalysisDataModel();
            //生产状态
            InitProductStatues();
            //近日生产数量
            selectOutputCount();
            //各站产量
            InitProductSeries();
            //温湿度
            InitEnvironmentSeries();

            //灌装曲线
            InitFillSeries();
            //检测数据
            InitCheckSeries();
            //灌装表
            SearchProduced();


        }
        /// <summary>
        /// 刷新界面
        /// </summary>
        public void RefersData()
        {
            //从数据库搜索查询时间段
            searchAnalysisDataModel();
            //搜索灌装数据
            SearchProductData();
            //生产状态
            InitProductStatues();
            //近日生产数量
            selectOutputCount();
            //各站产量
            RefersStationProducted();
            //灌装曲线
            RefersFillSeries();
            //温湿度
            RefersEnvironmentSeries();
            //检测数据
            RefersCheckSerise();
            //灌装表
            SearchProduced();

        }

        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        public SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        public LogAdd LogAdd = new LogAdd();


        #region 生产状态




        private IEnumerable<ISeries> _productStatuesSeries;

        public IEnumerable<ISeries> ProductStatuesSeries
        {
            get { return _productStatuesSeries; }
            set { _productStatuesSeries = value; Notify(nameof(GaugeBuilder)); }
        }

        public double ProductStatuesGaugeTotal { get; set; }
        public double ProductStatuesInitialRotation { get; set; }
        public double ProductRatio { get; set; }
        private string _strProductRatio;

        public string strProductRatio
        {
            get { return _strProductRatio; }
            set { _strProductRatio = value; Notify("strProductRatio"); }
        }



        public void RefersProductStatues()
        {

        }
        /// <summary>
        /// 各站产量
        /// </summary>
        public void InitProductStatues()
        {
            //这里有问题
            selectPlan();
            try
            {
                ProductRatio = ((double)PlanDoneCount / (double)PlanCount) * 100;
                strProductRatio = string.Format("{0:F2}", ProductRatio) + "%";

            }
            catch
            {

            }

            ProductStatuesGaugeTotal = 100;
            ProductStatuesInitialRotation = -80;
            ProductStatuesSeries = new GaugeBuilder()
            {

                LabelsSize = 10,
                InnerRadius = 50,
                BackgroundInnerRadius = 50,
                Background = new SolidColorPaint(new SKColor(100, 181, 246))
            }
            .AddValue(new ObservableValue(ProductRatio), null, new SolidColorPaint(new SKColor(21, 101, 192)))
            .BuildSeries();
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
        DateTime StartDateTime = DateTime.Now.AddHours(-12), EndDateTime = DateTime.Now, ZeroTime = (new DateTime(2007, 1, 1, 00, 00, 00));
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

        //仅可初始化为当天
        /// <summary>
        /// 设置时间
        /// </summary>
        public void setData()
        {
            string sql = "";
            DataTable dt;
            string code = "1";
            DateTime StartTime, EndTime;
            //StartTime = SelectStartDate.Date + SelectStartTime.TimeOfDay;
            //EndTime = SelectEndDate.Date + SelectEndTime.TimeOfDay;
            StartTime = SelectEndDate.Date + ZeroTime.TimeOfDay;

            EndTime = SelectEndDate.Date + SelectEndTime.TimeOfDay;



            ///当日产量
            sql = "update [dbo].[analysisDataModel] set startDateTime='" + StartTime + "', endDateTime='" + EndTime + "' where code like '%" + code + "%'";//查询语句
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
        public RelayCommandBase SetData
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    setData();
                    RefersData();
                });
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

        #region 七日产量

        public class outputModel
        {
            /// <summary>
            /// 日期
            /// </summary>
            public string OutputDate { get; set; } = "2022/2/2";

            /// <summary>
            /// 产量
            /// </summary>
            public string OutputCount { get; set; } = "0";
        }
        //list不支持绑定功能，使用BindingList<T>或ObservableCollection<T>
        private ObservableCollection<outputModel> _outputList = new ObservableCollection<outputModel>();

        public ObservableCollection<outputModel> OutputList
        {
            get { return _outputList; }
            set { _outputList = value; Notify(nameof(OutputList)); }
        }
        /// <summary>
        /// 查询结果
        /// </summary>
        public void selectOutputCount()
        {
            DateTime zeroTime = new DateTime(2022, 5, 26, 00, 00, 00);
            OutputList.Clear();
            try
            {



                string sql = "";
                DataTable dt;
                ///当日产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.Date +
                   zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(1).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    //OutputList.Add(new outputModel { OutputDate ="22", OutputCount = "11" });
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });

                }


                ///当日-1产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-1).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(0).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-1).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }

                ///当日-2产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-2).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(-1).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-2).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }
                ///当日-3产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-3).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(-2).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-3).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }
                ///当日-4产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-4).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(-3).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-4).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }
                ///当日-5产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-5).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(-4).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-5).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }
                ///当日-6产量
                sql = "select count(*) from [dbo].[productData] where endTime between '" + (EndDateTime.AddDays(-6).Date +
                    zeroTime.TimeOfDay).ToString() + "' and '" + (EndDateTime.AddDays(-5).Date + zeroTime.TimeOfDay).ToString() + "'";//查询语句
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {
                    OutputList.Add(new outputModel { OutputDate = (EndDateTime.AddDays(-6).Date).ToString("d"), OutputCount = (dt.Rows[0][0]).ToString() });
                }
                else
                {

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region 各站生产状态
        private readonly Random _r = new Random();
        private List<ISeries> _ProductSeries;
        public List<Axis> ProductXAxes { get; set; }
        public List<Axis> ProductYAxes { get; set; }

        private double _sliderValue = 15;
        public List<ISeries> ProductSeries { get => _ProductSeries; set { _ProductSeries = value; Notify(nameof(ProductSeries)); } }

        /// <summary>
        /// 各站产量
        /// </summary>
        int outPut11, outPut12, outPut13, outPut14, outPut21, outPut22, outPut23, outPut24;
        public void InitProductSeries()
        {
            SearchStationProducted();
            ProductSeries = new List<ISeries>
            {

                 new RowSeries<int>
            {

                Values = new List<int>{outPut11, outPut12, outPut13, outPut14, outPut21, outPut22, outPut23, outPut24},
                Name = "product",
                Stroke = null,
                DataLabelsPaint = new SolidColorPaint(new SKColor(45, 45, 45)),
                DataLabelsSize = 14,
                DataLabelsPosition = DataLabelsPosition.End
            },



            };
            ProductXAxes = new List<Axis>
            {
                new Axis
                {
                    // Use the Label property to indicate the format of the labels in the axis
                    // The Labeler takes the value of the label as parameter and must return it as string
                    Labeler = (value) => "" + value,

                    // The MinStep property lets you define the minimum separation (in chart values scale)
                    // between every axis separator, in this case we don't want decimals,
                    // so lets force it to be greater or equals than 1
                    MinStep = 5,
                    
                    // labels rotations is in degrees (0 - 360)
                    LabelsRotation = 0,
                    
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray, 2)
                }
            };

            ProductYAxes = new List<Axis>
            {
                new Axis
                {
                    IsVisible=true,
                    // Use the labels property to define named labels.
                    Labels = new string[] { "11", "12", "13", "14", "21", "22", "23", "24", }
                }
            };
        }
        public void RefersStationProducted()
        {
            SearchStationProducted();
            ProductSeries[0].Values = new List<int> { outPut11, outPut12, outPut13, outPut14, outPut21, outPut22, outPut23, outPut24 };
        }
        public void SearchStationProducted()
        {
            string sql = "";
            DataTable dt;
            ///当日产量
            sql = "select count(*) from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' and stationNum='11'";//查询语句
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

        #endregion

        #region 温度
        private List<ISeries> _environmentSeries;

        private List<Axis> _environmentXAxes;

        public List<Axis> EnvironmentXAxes
        {
            get { return _environmentXAxes; }
            set { _environmentXAxes = value; Notify("EnvironmentXAxes"); }
        }

        
        public List<Axis> EnvironmentYAxes { get; set; }

        /// <summary>
        /// 环境曲线
        /// </summary>
        public List<ISeries> EnvironmentSeries
        {
            get { return _environmentSeries; }
            set { _environmentSeries = value; Notify(nameof(ISeries)); }
        }
        /// <summary>
        /// 环境曲线
        /// </summary>
        public void InitEnvironmentSeries()
        {
            var red = new SKColor(229, 57, 53);
            EnvironmentSeries = new List<ISeries>
        {
                 // this series fits the draw margin area
                // the key is to set the DataPadding to 0,0
                // also remove GeometryStroke, GeometryFill and GeometrySize
                // to prevent the series from reserving a space for the series geometry.
                new LineSeries<double>
                {
                    Name = "T",
                    Values = new ObservableCollection<double> { 2, 1, 3, 5, 3, 4, 6 },
                    //选择那个轴坐标
                    ScalesYAt=0,
                    LineSmoothness=1,
                    Stroke = new SolidColorPaint(new SKColor(180, 180, 180), 0),
                    GeometryStroke = null,
                    GeometryFill = null,
                    GeometrySize = 0,
                    //DataPadding = new LvcPoint(0,0)
                },
            //new StackedAreaSeries<double>
            //{
            //    Name = "T",
            //    Values = new List<double> { 25,26.3, 38, 35, 33, 34, 36 },
            //    // Set he Fill property to build an area series
            //    // by default the series has a fill color based on your app theme
            //    Fill =null,

            //    Stroke = null,
            //    GeometryFill = null,
            //    GeometryStroke = null
            //},
            
             new LineSeries<double>
                {
                     Name = "Humidity",
                    Values = new ObservableCollection<double> { 2, 1, 3, 5, 3, 4, 6 },
                    //选择那个轴坐标
                    ScalesYAt=1,
                    LineSmoothness=1,
                    Stroke = new SolidColorPaint(new SKColor(180, 180, 180), 0),
                    GeometryStroke = null,
                    GeometryFill = null,
                    GeometrySize = 0,
                    //DataPadding = new LvcPoint(0,0)
                     //    // Set he Fill property to build an area series
            //    // by default the series has a fill color based on your app theme
            //    Fill = new SolidColorPaint(new SKColor(244, 67, 54)),
                },
             };
            EnvironmentYAxes = new List<Axis>
            {

                new Axis
                {
                    Name = "Temperature",
                    IsVisible=true,
                    // Use the labels property to define named labels.
                    //Labels = new string[] { "11", "12", "13", "14", "21", "22", "23", "24", }
                    
                    NameTextSize=10,
                    TextSize=10,

                },
                new Axis // the "hundreds" series will be scaled on this axis
                {
                    
                     Name = "Humidity",
                    //LabelsPaint = new SolidColorPaint(red),

                    NameTextSize=10,
                    TextSize=10,
                    ShowSeparatorLines = false,
                    Position = LiveChartsCore.Measure.AxisPosition.End
                },
            };
            EnvironmentXAxes = new List<Axis>
            {
                new Axis
                {
                    Name = "Time",
                    IsVisible=true,
                    // Use the labels property to define named labels.
                    Labels = FillTime,


                    NameTextSize=10,
                    TextSize=10,

                },
            };
        }
        
        /// <summary>
        /// 刷新温湿度
        /// </summary>
        public void RefersEnvironmentSeries()
        {

            EnvironmentSeries[0].Values = temperature;
            EnvironmentSeries[1].Values = humidity;
            EnvironmentXAxes[0].Labels = FillTime;

        }
        public Double[] temperature = new Double[100];
        public Double[] humidity = new Double[100];
        /// <summary>
        /// 灌装时间
        /// </summary>
        public string[] FillTime = new string[100];


        // Creates a gray background and border in the draw margin.
        public DrawMarginFrame TDrawMarginFrame => new DrawMarginFrame
        {
            //Fill = new SolidColorPaint(new SKColor(220, 220, 220)),
            Stroke = new SolidColorPaint(new SKColor(180, 180, 180), 0)
        };
        #endregion

        #region 灌装数据
        private List<ISeries> _FillSeries;
        public List<ISeries> FillSeries { get => _FillSeries; set { _FillSeries = value; Notify(nameof(FillSeries)); } }

        public double[] liquedWeight = new double[100];
        /// <summary>
        /// 搜索灌装数据
        /// </summary>
        public void SearchProductData()
        {

            string sql = "";
            DataTable dt;
            ///当日产量
            sql = "select top 1000 * from [dbo].[productData] where endTime between '" +
                StartDateTime + "' and '" + EndDateTime + "' ";//查询语句
            try
            {
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
                if (dt.Rows.Count != 0)
                {

                    liquedWeight = dt.AsEnumerable().Select(d => d.Field<Double>("liquedWeight")).ToArray();
                    temperature = dt.AsEnumerable().Select(d => d.Field<Double>("temperature")).ToArray();
                    humidity = dt.AsEnumerable().Select(d => d.Field<Double>("moisture")).ToArray();
                    FillTime = dt.AsEnumerable().Select(d => d.Field<DateTime>("endTime").ToString("t")).ToArray();
                    

                }


            }
            catch (Exception)
            {

                throw;
            }

        }
        /// <summary>
        /// 刷新灌装数据
        /// </summary>
        public void RefersFillSeries()
        {
            FillSeries[0].Values = liquedWeight;
        }
        /// <summary>
        /// 初始化灌装数据
        /// </summary>
        public void InitFillSeries()
        {
            FillSeries = new List<ISeries>
                {

                // use the second argument type to specify the geometry to draw for every point
            // there are already many predefined geometries in the
            // LiveChartsCore.SkiaSharpView.Drawing.Geometries namespace
                new LineSeries<double  ,LiveChartsCore.SkiaSharpView.Drawing.Geometries.CircleGeometry>
                {

                    Name = "product",
                    Values = new List<double> { 55, 66.3, 78, 65, 43, 54, 66 },
                    GeometrySize = 2
                //    Stroke = new SolidColorPaint(SKColors.DarkOliveGreen, 3),
                //Fill = null,
                //    // Set he Fill property to build an area series
                //    // by default the series has a fill color based on your app theme
                //    GeometryStroke = null,
                //GeometryFill = new SolidColorPaint(SKColors.DarkOliveGreen),
                //GeometrySize = 40

                },
            };
        }

        #endregion

        #region 检测数据

        private ISeries[] _checkPieSeries;

        public ISeries[] CheckPieSeries
        {
            get { return _checkPieSeries; }
            set { _checkPieSeries = value; ; Notify(nameof(CheckPieSeries)); }
        }

        public int NGCount = 50, OKCount = 20;
        public void InitCheckSeries()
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

            CheckPieSeries = new ISeries[]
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
        public void searchCheckData()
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
        public void RefersCheckSerise()
        {
            searchCheckData();
            CheckPieSeries[0].Values = new[] { OKCount };
            CheckPieSeries[1].Values = new[] { NGCount };

        }
        #endregion
        #region 灌装表
        public class GrourpValue
        {
            public int ID { get; set; }
            public string productName { get; set; }

            public string productNum { get; set; }//生产序号

            public string materialCode { get; set; }//材料编码

            public string createTime { get; set; }

            public string targetValue { get; set; }

            public string barCode { get; set; }

            public string stationNum { get; set; }
            public string barrelWeight { get; set; }
            public string barrelGripperWeight { get; set; }
            public string vacuum { get; set; }
            public string barrelGripperLiquidWeight { get; set; }
            public string barrelLiquidWeight { get; set; }
            public string liquedWeight { get; set; }
            public string press { get; set; }

            public string perfuseTime { get; set; }
            public string endTime { get; set; }
            public string temperature { get; set; }
            public string moisture { get; set; }
            public string checkWeight { get; set; }
            public string checkTime { get; set; }

        }
        /// <summary>
        /// 显示数据
        /// </summary>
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
        public DataTable selectProduced()
        {

            String selectStation;
            DateTime StartTime, EndTime;
            //StartTime = SelectStartDate.Date + SelectStartTime.TimeOfDay;
            //EndTime = SelectEndDate.Date + SelectEndTime.TimeOfDay;


            string sql = "select top 8 * from [dbo].[productData] where stationNum is not null order by ID desc";
            DataTable dt = new DataTable();
            try
            {
                SQLOp.OpenConnection();
                dt = SQLOp.GetTable(sql);
            }
            catch (Exception)
            {

                throw;
            }

            if (dt.Rows.Count <= 0)
            {

                //MessageBox.Show("未查到记录！");
                return dt;
            }
            else if (dt.Rows.Count >= 2000)
            {
                //MessageBox.Show("共查到" + dt.Rows.Count + "记录大于2000！超出部分未显示，如需要可调整查询方式！");
                return dt;

            }
            else
            {
                //MessageBox.Show("共查到" + dt.Rows.Count + "记录！");
                return dt;
            }




        }


        public void SearchProduced()
        {
            PlanList = ToObservableCollection<GrourpValue>(selectProduced());
        }

        /// <summary>
        /// 查询计划，命令
        /// </summary>
        //public RelayCommandBase SearchPlan
        //{
        //    get
        //    {
        //        return new RelayCommandBase((arg) =>
        //        {
        //            PlanList = ToObservableCollection<GrourpValue>(selectPlan());
        //            string context = arg as string;
        //            //MessageBox.Show("Click " + context);

        //        });
        //    }

        //}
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

        #endregion



    }

}