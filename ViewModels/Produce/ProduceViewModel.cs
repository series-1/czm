using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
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

namespace ViewModels.Produce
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



            if (SelectBatchNum != null && SelectBatchNum !="" )
            {
                sql4 = "and productCode like'%" + SelectBatchNum + "%'";
            }
            if (SelectBarrelID != null && SelectBatchNum != "" )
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
                sql6 = "and pressUpdateTime between'" + StartTime + "' and '" + EndTime + "' ";
            }
            else if (selectTimeCon == 3)
            {
                sql6 = "and rinseUpdateTime between'" + StartTime + "' and '" + EndTime + "' ";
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
            SelectTimeCon = 0;
            SelectStartDate = DateTime.Now;
            SelectStartTime = new DateTime(2024, 1, 1, 0, 0, 0); ;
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
                //Excel表格的创建步骤
                //第一步：创建Excel对象
                NPOI.HSSF.UserModel.HSSFWorkbook book = new NPOI.HSSF.UserModel.HSSFWorkbook();
                //第二步：创建Excel对象的工作簿
                NPOI.SS.UserModel.ISheet sheet = book.CreateSheet();
                //第三步：Excel表头设置
                #region Excel表头设置
                //给sheet添加第一行的头部标题
                NPOI.SS.UserModel.IRow row1 = sheet.CreateRow(0);//创建行
                //修改列标题
                for (int i = 0; i < DataHead.Count; i++)
                {
                    row1.CreateCell(i).SetCellValue(DataHead[i]);
                }
                //row1.CreateCell(0).SetCellValue(DataHead[0]);
                //row1.CreateCell(1).SetCellValue(DataHead[1]);
                //row1.CreateCell(2).SetCellValue("品类");
                //row1.CreateCell(3).SetCellValue("生产序号");
                //row1.CreateCell(4).SetCellValue("材料编码");
                //row1.CreateCell(5).SetCellValue("创建时间");
                //row1.CreateCell(6).SetCellValue("目标重量(Kg)");
                //row1.CreateCell(7).SetCellValue("条码");
                //row1.CreateCell(8).SetCellValue("站号");
                //row1.CreateCell(9).SetCellValue("空桶重(Kg)");
                //row1.CreateCell(10).SetCellValue("带抓手空重(Kg)");
                //row1.CreateCell(11).SetCellValue("真空度（Pa）");

                //row1.CreateCell(12).SetCellValue("带钳毛重(Kg)");
                //row1.CreateCell(13).SetCellValue("毛重(Kg)");
                //row1.CreateCell(14).SetCellValue("净重(Kg)");
                //row1.CreateCell(15).SetCellValue("压力(Pa)");
                //row1.CreateCell(16).SetCellValue("灌装时长(s)");
                //row1.CreateCell(17).SetCellValue("灌完时间");
                //row1.CreateCell(18).SetCellValue("温度(℃)");
                //row1.CreateCell(19).SetCellValue("湿度(%)");
                //row1.CreateCell(20).SetCellValue("复重(Kg)");
                //row1.CreateCell(21).SetCellValue("复重时间");






                #endregion
                //第四步：for循环给sheet的每行添加数据
                #region 给sheet的每行添加数据
                for (int i = 0; i < list.Count; i++)
                {
                    int j = 0;
                    NPOI.SS.UserModel.IRow row = sheet.CreateRow(i + 1);
                                         

                    row.CreateCell(j).SetCellValue(i + 1);
                    row.CreateCell(j++).SetCellValue(list[i].ID);

                    row.CreateCell(j++).SetCellValue(list[i].barrelID);
                    row.CreateCell(j++).SetCellValue(list[i].barrelWeight);
                    row.CreateCell(j++).SetCellValue(list[i].productCode);
                    row.CreateCell(j++).SetCellValue(list[i].washState);
                    row.CreateCell(j++).SetCellValue(list[i].rinseTimes);
                    row.CreateCell(j++).SetCellValue(list[i].onlineTime);
                    //8
                    row.CreateCell(j++).SetCellValue(list[i].barrelLiquidWeight);
                    row.CreateCell(j++).SetCellValue(list[i].liquidWeight);
                    row.CreateCell(j++).SetCellValue(list[i].pressOutStation);
                    row.CreateCell(j++).SetCellValue(list[i].pressBeforePush);
                    row.CreateCell(j++).SetCellValue(list[i].pressOutTime);
                    row.CreateCell(j++).SetCellValue(list[i].pressAfterPush);
                    row.CreateCell(j++).SetCellValue(list[i].pressFaultCode);
                    row.CreateCell(j++).SetCellValue(list[i].pressUpdateTime);
                    row.CreateCell(j++).SetCellValue(list[i].barrelLiquidWeightAfterPress);
                    row.CreateCell(j++).SetCellValue(list[i].liquidWeightAfterPress);
                    row.CreateCell(j++).SetCellValue(list[i].afterPressFaultCode);
                    row.CreateCell(j++).SetCellValue(list[i].updateStateAfterPress);
                    row.CreateCell(j++).SetCellValue(list[i].updateTimeAfterPress);
                    row.CreateCell(j++).SetCellValue(list[i].pressUpdateToMesStates);
                    row.CreateCell(j++).SetCellValue(list[i].pressUpdateToMesTime);
                    //22



                    row.CreateCell(j++).SetCellValue(list[i].WashStationNum);
                    row.CreateCell(j++).SetCellValue(list[i].solventType);
                    row.CreateCell(j++).SetCellValue(list[i].pressBeforeRinse);
                    row.CreateCell(j++).SetCellValue(list[i].FlushFillTime);
                    row.CreateCell(j++).SetCellValue(list[i].FlushMainPipeDown);
                    row.CreateCell(j++).SetCellValue(list[i].FlushFillFlow);
                    row.CreateCell(j++).SetCellValue(list[i].FlushPressInTime);
                    row.CreateCell(j++).SetCellValue(list[i].FlushPress);
                    row.CreateCell(j++).SetCellValue(list[i].FlushDischargeTime);

                    row.CreateCell(j++).SetCellValue(list[i].FlushTimes);
                    //32

                    row.CreateCell(j++).SetCellValue(list[i].SprayFillTime);
                    row.CreateCell(j++).SetCellValue(list[i].SprayMainPipeDown);
                    row.CreateCell(j++).SetCellValue(list[i].SprayFillFlow);
                    row.CreateCell(j++).SetCellValue(list[i].SprayColor);
                    row.CreateCell(j++).SetCellValue(list[i].SprayPressInTime);
                    row.CreateCell(j++).SetCellValue(list[i].SprayPress);
                    row.CreateCell(j++).SetCellValue(list[i].SprayDischargeTime);
                    row.CreateCell(j++).SetCellValue(list[i].SprayTimes);
                    row.CreateCell(j++).SetCellValue(list[i].pressEnd);
                    row.CreateCell(j++).SetCellValue(list[i].rinseFaultCode);
                    row.CreateCell(j++).SetCellValue(list[i].rinseProcessTime);
                    row.CreateCell(j++).SetCellValue(list[i].rinseUpdateTime);
                    row.CreateCell(j++).SetCellValue(list[i].barrelLiquidWeightAfterRinse);
                    row.CreateCell(j++).SetCellValue(list[i].liquidWeightAfterRinse);
                    row.CreateCell(j++).SetCellValue(list[i].weightStatesAfterRinse);
                    row.CreateCell(j++).SetCellValue(list[i].deleteStates);
                    row.CreateCell(j++).SetCellValue(list[i].rinseUpdateToMESStates);
                    row.CreateCell(j++).SetCellValue(list[i].rinseUpdateToMESTime);









                }
                #endregion
                //把Excel转化为文件流，输出
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "选择要保存的路径";
                saveFileDialog.Filter = "Excel文件|*.xls|所有文件|*.*";
                saveFileDialog.FileName = string.Empty;
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.RestoreDirectory = true;
                saveFileDialog.DefaultExt = "xls";
                saveFileDialog.CreatePrompt = true;
                if (saveFileDialog.ShowDialog() == true)
                {
                    try
                    {
                        //FileStream BookStream = new FileStream(saveFileDialog.FileName.ToString() + ".xls", FileMode.Create, FileAccess.Write);//定义文件流
                        FileStream BookStream = new FileStream(saveFileDialog.FileName.ToString(), FileMode.Create, FileAccess.Write);//定义文件流
                        book.Write(BookStream);//将工作薄写入文件流                  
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
