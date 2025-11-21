using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.Streaming;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ViewModels.Base;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.ProduceTable
{
    public class ViewModel : INotifyPropertyChanged
    {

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
        /// 显示用类
        /// </summary>
        public class GrourpValue : ViewModel
        {

            public int ID { get; set; }
            public string barrelID { get; set; }//桶号

            public string barrelWeight { get; set; }//桶皮重

            public string productCode { get; set; }//产品编号

            public string washState { get; set; }//清洗状态


           

            public string rinseTimes { get; set; }

            public string onlineTime { get; set; }

            public string barrelLiquidWeight { get; set; }
            public string liquidWeight { get; set; }
            public string pressOutStation { get; set; }
            public string pressBeforePush { get; set; }
            public string pressOutTime { get; set; }
            public string pressAfterPush { get; set; }

            public string pressFaultCode { get; set; }



            public string pressUpdateTime { get; set; }
            public string barrelLiquidWeightAfterPress { get; set; }
            public string liquidWeightAfterPress { get; set; }

            public string afterPressFaultCode { get; set; }

            public string updateStateAfterPress { get; set; }
            public string updateTimeAfterPress { get; set; }

            public string pressUpdateToMesStates { get; set; }
            public string pressUpdateToMesTime { get; set; }
            public string WashStationNum { get; set; }
            public string solventType { get; set; }

            public string pressBeforeRinse { get; set; }
            public string FlushFillTime { get; set; }
            public string FlushMainPipeDown { get; set; }
            public string FlushFillFlow { get; set; }
            public string FlushPressInTime { get; set; }
            public string FlushDischargeTime { get; set; }

            public string FlushPress { get; set; }
            public string FlushTimes { get; set; }

            public string SprayFillTime { get; set; }

            public string SprayMainPipeDown { get; set; }
            public string SprayFillFlow { get; set; }
            public string SprayColor { get; set; }
            public string SprayPressInTime { get; set; }
            public string SprayPress { get; set; }
            public string SprayDischargeTime { get; set; }
            public string SprayTimes { get; set; }

            public string pressEnd { get; set; }
            public string rinseFaultCode { get; set; }
            public string rinseProcessTime { get; set; }
            public string rinseUpdateTime { get; set; }
            public string barrelLiquidWeightAfterRinse { get; set; }
            public string liquidWeightAfterRinse { get; set; }
            public string weightStatesAfterRinse { get; set; }
            public string afterRinseUpdateTime { get; set; }

            public string deleteStates { get; set; }
            public string rinseUpdateToMESStates { get; set; }
            public string rinseUpdateToMESTime { get; set; }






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
        #region 计划查看

        /// <summary>
        /// 数据表头
        /// </summary>
        public static List<string> DataHead { get; set; } = new List<string>
        {
            "序号",
            "桶号",
            "空桶重",
            "产品编号",
            "洗桶状态",
            "润洗次数",
            "上线时间",
            "毛重",
            "净重",
            "压残站号",
            "压残前压力",
            "压残时长",
            "压残后压力",
            "压残错误编码",
            "压残上传时间",
            "压残后毛重",
            "压残后净重",
            "压残后上传状态",
            "压残上传MES状态",
            "压残上传MES时间",



            "润洗站号",
            "溶剂类型",
            "润洗之前的压力",
            "冲刷进液时长",
            "冲刷进液总压",
            "冲刷进液流量",
            "冲刷加压时长",
            "冲刷排液压力",
            "冲刷排液时长",
            "冲刷次数",
            "喷淋进液时长",
            "喷淋进液压力",
            "喷淋进液流量",
            "喷淋色度",
            "喷淋加压时长",
            "喷淋排液压力",
            "喷淋排液时长",
            "喷淋次数",
            "润洗最终压力",
            "润洗错误编码",
            "润洗流程时长",
            "润洗上传时间",
            "润洗后毛重",
            "润洗后净重",
            "润洗后上传状态",
            "润洗后上传时间",
            "删除状态",
            "润洗上传MES状态",
            "润洗上传MES时间",
           


        };
        /// <summary>
        /// 压残站号选项
        /// </summary>
        public static List<string> selectPressOutStationItem { get; set; } = new List<string>
        {
            "无",
            "1",
            "2",


        };
        /// <summary>
        /// 润洗站号选项
        /// </summary>
        public static List<string> selectWashStationItem { get; set; } = new List<string>
        {
            "无",
            "101",
            "102",
            "103",
            "104",

            "201",
            "202",
            "203",
            "204",
   

        };
        private int pressOutStationNum { get; set; } = 0;
        /// <summary>
        /// 压残站号选项，选中
        /// </summary>
        public int PressOutStationNum
        {
            get
            {
                return pressOutStationNum;
            }
            set
            {
                pressOutStationNum = value;
                Notify("PressOutStationNum");
            }

        }
        private int washStationNum { get; set; } = 0;
        /// <summary>
        /// 润洗站号选项，选中
        /// </summary>
        public int WashStationNum
        {
            get
            {
                return washStationNum;
            }
            set
            {
                washStationNum = value;
                Notify("WashStationNum");
            }

        }
        private string selectBatchNum { get; set; }
        /// <summary>
        /// 筛选条件,产品编号
        /// </summary>
        public string SelectBatchNum
        {
            get
            {
                return selectBatchNum;
            }
            set
            {
                selectBatchNum = value;
                Notify("SelectBatchNum");
            }

        }
        private string selectBarrelID { get; set; }
        /// <summary>
        /// 筛选条件,桶号
        /// </summary>
        public string SelectBarrelID
        {
            get
            {
                return selectBarrelID;
            }
            set
            {
                selectBarrelID = value;
                Notify("SelectBarrelID");
            }
        }
        /// <summary>
        /// 时间查询条件
        /// </summary>
        public static List<string> selectTimeItem { get; set; } = new List<string>
        {
            "无",
            "上线时间",
            "压残时间",
            "润洗时间",
            "润洗上传至MES时间"
        };
        private int selectTimeCon { get; set; } = 4;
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
        private DateTime selectStartDate { get; set; } = DateTime.Now;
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
                Notify(" ");
            }
        }
        private DateTime selectStartTime { get; set; } = new DateTime(2024, 1, 1, 0, 0, 0);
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

        private LogAdd LogAdd = new LogAdd();
        /// <summary>
        /// 查询结果
        /// </summary>
        public DataTable selectPlan()
        {

            String selectPressOutStation = selectPressOutStationItem[PressOutStationNum].ToString();
            String selectWashStation = selectWashStationItem[WashStationNum].ToString();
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
            string sql1 = "select top 2000 * from [dbo].[produceData] where ";
            string sql2 = "";
            string sql3 = "";
            string sql4 = "";
            string sql5 = "";
            string sql6 = "";
            string sql7 = "";

            if (selectPressOutStation != "无")
            {
                sql2 = "pressOutStation  like'%" + selectPressOutStation + "%'";
            }
            else
            {
                sql2 = " 1=1 ";
            }

            if (selectWashStation != "无")
            {
                sql3 = "and WashStationNum  like'%" + selectWashStation + "%'";
            }
            else
            {
                sql3 = "";
            }



            if (SelectBatchNum != null)
            {
                sql4 = "and productCode like'%" + SelectBatchNum + "%'";
            }
            if (SelectBarrelID != null)
            {
                sql5 = "and barrelID like'%" + SelectBarrelID + "%'";
            }

            if (selectTimeCon == 0)
            {
                sql6 = "";
            }
            else if (selectTimeCon == 1)
            {
                sql6 = "and onlineTime between'" + StartTime + "' and '" + EndTime + "'  ";
            }
            else if (selectTimeCon == 2)
            {
                sql6 = "and pushUpdateTime between'" + StartTime + "' and '" + EndTime + "' ";
            }
            else if (selectTimeCon == 3)
            {
                sql6 = "and rinseUpdateTime between'" + StartTime + "' and '" + EndTime + "' ";
            }
            else if (selectTimeCon == 4)
            {
                sql6 = "and rinseUpdateToMESTime between'" + StartTime + "' and '" + EndTime + "' ";
            }

            sql7 = "and (deleteStates<>'1' or (deleteStates is null))   order by ID desc";
            //sql6 = " order by ID desc";

            sql = sql1 + sql2 + sql3 + sql4 + sql5 + sql6 + sql7;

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
        /// <summary>
        /// 重置筛选条件
        /// </summary>
        public void resetSearchCondition()
        {
            PressOutStationNum = 0;
            WashStationNum = 0;
            SelectBatchNum = "";

            SelectBarrelID = "";
            SelectTimeCon = 4;
            SelectStartDate = DateTime.Now;
            SelectStartTime =new DateTime(2024,1,1,0,0,0);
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

        #endregion
        public void ToExcel(ObservableCollection<GrourpValue> list)
        {
            if (list.Count > 0)
            {
                //按Excel表格模板导出

                //第一步：读取Excel对象
                string baesePath = AppDomain.CurrentDomain.BaseDirectory;

                string TempletFileName = string.Format(@"{0}{1}.xlsx", baesePath, "EXCEL\\吨桶润洗操作记录");



                //读取模板
        
                FileStream file = null;
                try
                {
                    file = new FileStream(TempletFileName, FileMode.Open, FileAccess.Read);
                }
                catch (Exception)
                {
                    System.Windows.MessageBox.Show("模板文件不存在或正在打开", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                XSSFWorkbook xssfworkbook = new XSSFWorkbook(file);
                
               
                //sheet0
                XSSFSheet sheet1 = (XSSFSheet)xssfworkbook.GetSheetAt(0);

               


                #region 各种样式
                //自定义的样式
                ICellStyle styleOne = xssfworkbook.CreateCellStyle();
                styleOne.BorderBottom = BorderStyle.Thick;
                styleOne.BorderLeft = BorderStyle.Thick;
                styleOne.BorderRight = BorderStyle.Thick;
                styleOne.BorderTop = BorderStyle.Thick;
                styleOne.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;
                //styleOne.FillBackgroundColor = 244;
                styleOne.WrapText = true;
                NPOI.SS.UserModel.IFont font = xssfworkbook.CreateFont();
                font.FontHeight = 16 * 16;
                font.Boldweight = 700;
                styleOne.SetFont(font);

                //垂直居中
                ICellStyle style0 = xssfworkbook.CreateCellStyle();
                style0.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //四周薄边框
                ICellStyle style1 = xssfworkbook.CreateCellStyle();
                style1.BorderBottom = BorderStyle.Thin;
                style1.BorderLeft = BorderStyle.Thin;
                style1.BorderRight = BorderStyle.Thin;
                style1.BorderTop = BorderStyle.Thin;
                style1.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //四周厚边框
                ICellStyle style2 = xssfworkbook.CreateCellStyle();
                style2.BorderBottom = BorderStyle.Thick;
                style2.BorderLeft = BorderStyle.Thick;
                style2.BorderRight = BorderStyle.Thick;
                style2.BorderTop = BorderStyle.Thick;
                style2.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //顶部厚边框
                ICellStyle style3 = xssfworkbook.CreateCellStyle();
                style3.BorderTop = BorderStyle.Thick;
                style3.BorderRight = BorderStyle.Thin;
                style3.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //右部厚边框
                ICellStyle style4 = xssfworkbook.CreateCellStyle();
                style4.BorderRight = BorderStyle.Thick;
                style4.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //左部厚边框
                ICellStyle style5 = xssfworkbook.CreateCellStyle();
                style5.BorderLeft = BorderStyle.Thick;
                style5.BorderRight = BorderStyle.Thin;
                style5.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //底部厚边框
                ICellStyle style6 = xssfworkbook.CreateCellStyle();
                style6.BorderTop = BorderStyle.Thin;
                style6.BorderBottom = BorderStyle.Thick;
                style6.BorderRight = BorderStyle.Thin;
                style6.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                //文字上对齐
                ICellStyle style7 = xssfworkbook.CreateCellStyle();
                style7.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;
                style7.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Top;

                //顶部薄边框
                ICellStyle style8 = xssfworkbook.CreateCellStyle();
                style8.BorderTop = BorderStyle.Thin;               
                style8.VerticalAlignment = NPOI.SS.UserModel.VerticalAlignment.Center;

                #endregion
                if (sheet1 == null)//工作薄中没有工作表
                {
                    System.Windows.MessageBox.Show("工作薄中没有工作表1", "提示", MessageBoxButton.OK, MessageBoxImage.Error);

                    return;
                }
            

                //第四步：for循环给sheet的每行添加数据

                #region 给sheet的每行添加数据


                
                

                //余下行
                for (int i = 0; i < list.Count; i++)
                {
                    int j = 0;
                    NPOI.SS.UserModel.IRow row = sheet1.CreateRow(i + 3);


                    row.CreateCell(j).SetCellValue((i + 1).ToString());
                    //设置边框
                    row.GetCell(j).CellStyle = style1;


                    row.CreateCell(++j).SetCellValue(list[i].barrelID);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].productCode);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].WashStationNum);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].rinseTimes);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].barrelWeight);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    //row.CreateCell(j++).SetCellValue(list[i].pressBeforePush);

                    row.CreateCell(++j).SetCellValue(list[i].pressAfterPush);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].barrelLiquidWeight);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].solventType);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].FlushFillFlow);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].FlushMainPipeDown);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].SprayFillFlow);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].SprayMainPipeDown);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].pressEnd);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    row.CreateCell(++j).SetCellValue(list[i].barrelLiquidWeightAfterRinse);
                    //设置边框
                    row.GetCell(j).CellStyle = style1;

                    string str = "";
                    row.CreateCell(++j).SetCellValue(str.ToString());

                    row.CreateCell(++j).SetCellValue(str.ToString());

                    row.CreateCell(++j).SetCellValue(str.ToString());
                    //设置边框
                    row.GetCell(j).CellStyle = style1;



                }
                //末尾行
                NPOI.SS.UserModel.IRow row1 = sheet1.CreateRow(list.Count + 3);
                for (int i = 0; i < 18; i++)
                {
                    row1.CreateCell(i);
                    //设置边框
                    row1.GetCell(i).CellStyle = style8;
                }
                


                #endregion
                //把Excel转化为文件流，输出
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "选择要保存的路径";
                saveFileDialog.Filter = "Excel文件|*.xlsx|所有文件|*.*";
                saveFileDialog.FileName = string.Empty;
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.DefaultExt = "xlsx";
                saveFileDialog.CreatePrompt = true;
                if (saveFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        //FileStream BookStream = new FileStream(saveFileDialog.FileName.ToString() + ".xls", FileMode.Create, FileAccess.Write);//定义文件流
                        FileStream BookStream = new FileStream(saveFileDialog.FileName.ToString(), FileMode.Create, FileAccess.Write);//定义文件流
                        xssfworkbook.Write(BookStream);//将工作薄写入文件流                  
                        BookStream.Seek(0, SeekOrigin.Begin); //输出之前调用Seek（偏移量，游标位置）方法：获取文件流的长度
                        BookStream.Close();
                    }
                    catch (Exception e)
                    {

                        System.Windows.MessageBox.Show(e.Message);
                    }

                }
                else
                {
                    System.Windows.MessageBox.Show("导出保存失败！", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }


        }

        public RelayCommandBase DataToExcel
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    ToExcel(PlanList);

                });
            }

        }
        /// <summary>
        /// 删除桶数据信息
        /// </summary>
        public RelayCommand DeleteProduceData
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    string context = arg.ToString();
                    //行内，删除计划
                    deleteProduceData(context);
                    //MessageBox.Show("Click " + context);
                });
            }

        }
        /// <summary>
        /// 删除桶数据信息
        /// </summary>

        public void deleteProduceData(string ID)
        {
            string sql = "";
            int num = 0;//删除累加计数

            if (ID != "")
            {
                if (MessageBox.Show("是否删除桶号：" + ID + "的计划？确认删除？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    sql = "update [dbo].[produceData] set deleteStates= '1' where ID='" + ID + "'";

                    SQLOp.OpenConnection();
                    int j = SQLOp.OperateDate(sql);
                    if (j > 0)
                        num++;
                    if (num > 0)
                    {
                        MessageBox.Show("已删除桶号：" + ID + "。共" + num + "条记录！请重新查询！");
                        //写入日志

                        LogAdd.textLogAdd("删除：" + ID + "。共" + num + "条记录！");
                    }
                    else
                    {
                        MessageBox.Show("未找到桶号：" + ID + "记录！请重新查询！");
                    }
                }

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
