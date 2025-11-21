using Microsoft.Win32;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using System.Windows.Input;
using ViewModels.Base;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.ProductData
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


            public string barrelID { get; set; }//桶号

            public string buyTime { get; set; }//桶皮重

            public string serviceTime { get; set; }//产品编码

            public string supplier { get; set; }//清洗状态


            public string barrelWeight { get; set; }

            public string barrelSize { get; set; }

            public string productCode { get; set; }
            public string batchNum { get; set; }
            public string washState { get; set; }
            public string rinseTimes { get; set; }
            public string faultCodes { get; set; }
            public string costumeName { get; set; }

            public string updateTime { get; set; }


        }
        /// <summary>
        /// 显示数据
        /// </summary>
        private ObservableCollection<GrourpValue> productDataList = new ObservableCollection<GrourpValue>();
        /// <summary>
        /// 计划数据
        /// </summary>
        public ObservableCollection<GrourpValue> ProductDataList
        {
            get
            {
                return productDataList;
            }
            set
            {
                productDataList = value;
                Notify("ProductDataList");
            }
        }
        #region 桶信息查看

        /// <summary>
        /// 数据表头
        /// </summary>
        public static List<string> DataHead { get; set; } = new List<string>
        {

            "桶号",
            "桶生产日期",
            "使用周期",
            "桶生产厂家",
            "包装桶皮重",
            "桶规格",
            "产品编码",
            "产品批号",
            "桶清洗状态",
            "润洗次数",
            "故障代码",
            "客户名称",
            "更新时间",
        };

        private string selectBarrelID { get; set; } = "";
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

        private string selectProductCode { get; set; } = "";
        /// <summary>
        /// 筛选条件,产品编码
        /// </summary>
        public string SelectProductCode
        {
            get
            {
                return selectProductCode;
            }
            set
            {
                selectProductCode = value;
                Notify("SelectProductCode");
            }
        }

        private string selectBatchNum { get; set; } = "";
        /// <summary>
        /// 筛选条件,产品批号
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
        private string selectWashState { get; set; } = "";
        /// <summary>
        /// 筛选条件,清洗状态
        /// </summary>
        public string SelectWashState
        {
            get
            {
                return selectWashState;
            }
            set
            {
                selectWashState = value;
                Notify("SelectWashState");
            }

        }

        private string selectRinseTimes { get; set; } = "";
        /// <summary>
        /// 筛选条件,润洗次数
        /// </summary>
        public string SelectRinseTimes
        {
            get
            {
                return selectRinseTimes;
            }
            set
            {
                selectRinseTimes = value;
                Notify("SelectRinseTimes");
            }

        }

        private string selectFaultCodes { get; set; } = "";
        /// <summary>
        /// 筛选条件,错误代码
        /// </summary>
        public string SelectFaultCodes
        {
            get
            {
                return selectFaultCodes;
            }
            set
            {
                selectFaultCodes = value;
                Notify("SelectFaultCodes");
            }

        }

        private string selectCostumeName { get; set; } = "";
        /// <summary>
        /// 筛选条件,客户名称
        /// </summary>
        public string SelectCostumeName
        {
            get
            {
                return selectCostumeName;
            }
            set
            {
                selectCostumeName = value;
                Notify("SelectCostumeName");
            }

        }
        /// <summary>
        /// 时间查询条件
        /// </summary>
        public static List<string> selectTimeItem { get; set; } = new List<string>
        {
            "无",
            "更新时间",

        };
        private int selectTimeCon { get; set; } = 0;
        /// <summary>
        /// 更新时间，选中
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
                Notify(" ");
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

        private int importProcess { get; set; } = 0;
        /// <summary>
        /// 导入进度
        /// </summary>
        public int ImportProcess
        {
            get
            {
                return importProcess;
            }
            set
            {
                importProcess = value;
                Notify("ImportProcess");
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
            string sql1 = "select top 10000 * from [dbo].[productData] where ";
            string sql2 = "";
            string sql3 = "";
            string sql4 = "";
            string sql5 = "";
            string sql6 = "";
            string sql7 = "";
            string sql8 = "";
            string sql9 = "";
            string sql10 = "";

            if (SelectBarrelID != "")
            {
                sql2 = "barrelID  like'%" + SelectBarrelID + "%'";
            }
            else
            {
                sql2 = " 1=1 ";
            }

            if (SelectProductCode != "")
            {
                sql3 = "and productCode  like'%" + SelectProductCode + "%'";
            }
            else
            {
                sql3 = "";
            }



            if (SelectBatchNum != "")
            {
                sql4 = "and batchNum like'%" + SelectBatchNum + "%'";
            }
            if (SelectWashState != "")
            {
                sql5 = "and washState like'%" + SelectWashState + "%'";
            }

            if (SelectRinseTimes != "")
            {
                sql6 = "and rinseTimes like'%" + SelectRinseTimes + "%'";
            }

            if (SelectFaultCodes != "")
            {
                sql7 = "and faultCodes like'%" + SelectFaultCodes + "%'";
            }

            if (SelectCostumeName != "")
            {
                sql8 = "and costumeName like'%" + SelectCostumeName + "%'";
            }

            if (SelectTimeCon == 0)
            {
                sql9 = "";
            }
            else if (SelectTimeCon == 1)
            {
                sql9 = "and updateTime between'" + StartTime + "' and '" + EndTime + "'  ";
            }


            sql10 = " order by barrelID ";
            //sql6 = " order by barrelID desc";

            sql = sql1 + sql2 + sql3 + sql4 + sql5 + sql6 + sql7 + sql8 + sql9 + sql10;

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count <= 0)
            {

                MessageBox.Show("未查到记录！");
                return dt;
            }
            else if (dt.Rows.Count >= 10000)
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录大于10000！超出部分未显示，如需要可调整查询方式！");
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
                    ProductDataList = ToObservableCollection<GrourpValue>(selectPlan());
                    string context = arg as string;
                    //MessageBox.Show("Click " + context);

                });
            }

        }
        /// <summary>
        /// 删除桶数据信息
        /// </summary>
        public RelayCommand DeleteProductData
        {
            get
            {
                return new RelayCommand((arg) =>
                {
                    string context = arg.ToString();
                    //行内，删除计划
                    deleteProductData(context);
                    //MessageBox.Show("Click " + context);
                });
            }

        }
        /// <summary>
        /// 删除桶数据信息
        /// </summary>

        public void deleteProductData(string barrelID)
        {
            string sql = "";
            int num = 0;//删除累加计数

            if (barrelID != "")
            {
                if (MessageBox.Show("是否删除桶号：" + barrelID + "的计划？确认删除？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    sql = "delete  from [dbo].[productData] where barrelID='" + barrelID + "'";

                    SQLOp.OpenConnection();
                    int j = SQLOp.OperateDate(sql);
                    if (j > 0)
                        num++;
                    if (num > 0)
                    {
                        MessageBox.Show("已删除桶号：" + barrelID + "。共" + num + "条记录！请重新查询！");
                        //写入日志

                        LogAdd.textLogAdd("删除：" + barrelID + "。共" + num + "条记录！");
                    }
                    else
                    {
                        MessageBox.Show("未找到桶号：" + barrelID + "记录！请重新查询！");
                    }
                }

            }


        }
        /// <summary>
        /// 重置筛选条件
        /// </summary>
        public void resetSearchCondition()
        {
            SelectBarrelID = "";
            SelectBatchNum = "";
            SelectProductCode = "";
            SelectWashState = "";
            SelectRinseTimes = "";
            SelectFaultCodes = "";
            SelectCostumeName = "";

            SelectTimeCon = 0;
            SelectStartDate = DateTime.Now.AddDays(-1);
            SelectStartTime = DateTime.Now.AddDays(-1);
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

                #endregion
                //第四步：for循环给sheet的每行添加数据
                #region 给sheet的每行添加数据
                for (int i = 0; i < list.Count; i++)
                {
                    NPOI.SS.UserModel.IRow row = sheet.CreateRow(i + 1);
                    
                    row.CreateCell(0).SetCellValue(list[i].barrelID);
                    row.CreateCell(1).SetCellValue(list[i].buyTime);
                    row.CreateCell(2).SetCellValue(list[i].serviceTime);
                    row.CreateCell(3).SetCellValue(list[i].supplier);
                    row.CreateCell(4).SetCellValue(list[i].barrelWeight);
                    row.CreateCell(5).SetCellValue(list[i].barrelSize);
                    row.CreateCell(6).SetCellValue(list[i].productCode);
                    row.CreateCell(7).SetCellValue(list[i].batchNum);
                    row.CreateCell(8).SetCellValue(list[i].washState);
                    row.CreateCell(9).SetCellValue(list[i].rinseTimes);
                    row.CreateCell(10).SetCellValue(list[i].faultCodes);
                    row.CreateCell(11).SetCellValue(list[i].costumeName);

                    row.CreateCell(12).SetCellValue(list[i].updateTime);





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
                        System.Windows.MessageBox.Show("导出成功！路径："+ saveFileDialog.FileName.ToString(), "提示", MessageBoxButton.OK, MessageBoxImage.Information);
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
                    ToExcel(ProductDataList);

                });
            }

        }

        private IWorkbook workbook = null;
        private FileStream fs = null;
        private bool disposed;

        /// 将excel中的数据导入到DataTable中
        /// <param name="sheetName">excel工作薄sheet的名称</param>
        /// <param name="isFirstRowColumn">第一行是否是DataTable的列名</param>
        /// <returns>返回的DataTable</returns>
        public DataTable ExcelToDataTable(string fileName,  string sheetName, bool isFirstRowColumn)
        {
            ISheet sheet = null;
            DataTable data = new DataTable();
            int startRow = 0;
            try
            {
                fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                workbook = WorkbookFactory.Create(fs);
                if (sheetName != null)
                {
                    sheet = workbook.GetSheet(sheetName);
                    //如果没有找到指定的sheetName对应的sheet，则尝试获取第一个sheet
                    if (sheet == null)
                    {
                        sheet = workbook.GetSheetAt(0);
                    }
                }
                else
                {
                    sheet = workbook.GetSheetAt(0);
                }
                if (sheet != null)
                {
                    IRow firstRow = sheet.GetRow(0);
                    int cellCount = firstRow.LastCellNum; //一行最后一个cell的编号，即总的列数
                    if (isFirstRowColumn)
                    {
                        for (int i = firstRow.FirstCellNum; i < cellCount; ++i)
                        {
                            ICell cell = firstRow.GetCell(i);
                            if (cell != null)
                            {
                                string cellValue = cell.StringCellValue;
                                if (cellValue != null)
                                {
                                    DataColumn column = new DataColumn(cellValue);
                                    data.Columns.Add(column);
                                }
                            }
                        }
                        startRow = sheet.FirstRowNum + 1;//得到项标题后
                    }
                    else
                    {
                        startRow = sheet.FirstRowNum;
                    }
                    //最后一列的标号
                    int rowCount = sheet.LastRowNum;
                    for (int i = startRow; i <= rowCount; ++i)
                    {
                        IRow row = sheet.GetRow(i);
                        if (row == null) continue; //没有数据的行默认是null　　　　　　　

                        DataRow dataRow = data.NewRow();
                        for (int j = row.FirstCellNum; j < cellCount; ++j)
                        {
                            if (row.GetCell(j) != null) //同理，没有数据的单元格都默认是null
                                dataRow[j] = row.GetCell(j).ToString();
                        }
                        data.Rows.Add(dataRow);
                    }
                }
                return data;
            }
            catch (Exception ex)//打印错误信息
            {
                MessageBox.Show("Exception: " + ex.Message);
                return null;
            }
        }





        public void ImportProductData()
        {
            //把Excel转化为文件流，输出
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "选择要导入的数据";
            openFileDialog.Filter = "Excel文件(.xls)|*.xls|Excel文件(.xlsx)|*.xlsx|所有文件|*.*";
            openFileDialog.Multiselect = false;

            string fName= @"E:\C#\ZJZL\周转桶桶重.xlsx";

            if ((bool)openFileDialog.ShowDialog())
            {
                fName= openFileDialog.FileName;
            
            }

            DataTable dt;
            dt = ExcelToDataTable(fName, "sheet1", true);//读取数据
            
            int j=0;
            try
            {
                //foreach (DataRow itemRow in dt.Rows)
                //{

                //    string sql = "if exists(select * from  productData  where barrelID = '" + itemRow["RFID码"].ToString() + "') " +
                //                 " begin return; end else begin INSERT INTO productData  ([barrelID],[supplier],[barrelWeight])" +
                //                 "VALUES('" + itemRow["RFID码"].ToString() + "'" +
                //                 ",'" + itemRow["制造商"].ToString() + "'" +
                //                 ",'" + String.Format("{0:000.0}", itemRow["原始重量"].ToString()) + "') end";

                //    SQLOp.OpenConnection();
                //    int count = SQLOp.OperateDate(sql);
                //    j = j + 1;


                //}
                for (int i=0; i <dt.Rows.Count; i++)
                {
                    //导入进度
                    double d1,d2;
                    d1 = i;
                    d2 = (dt.Rows.Count - 1);

                    ImportProcess = (int)(d1  / d2 * 100);
                    //string sql = "if exists(select * from  productData  where barrelID = '" + dt.Rows[i]["RFID码"].ToString() + "') " +
                    //             " begin return; end else begin INSERT INTO productData  ([barrelID],[supplier],[barrelWeight])" +
                    //             "VALUES('" + dt.Rows[i]["RFID码"].ToString() + "'" +
                    //             ",'" + dt.Rows[i]["制造商"].ToString() + "'" +
                    //             ",'" + String.Format("{0:000.0}", dt.Rows[i]["原始重量"].ToString()) + "') end";

                    //SQLOp.OpenConnection();
                    //int count = SQLOp.OperateDate(sql);
                    //j = j + 1;
                    string sql = "select * from  productData  where barrelID = '" + dt.Rows[i]["桶号"].ToString()+"'";
                    SQLOp.OpenConnection();
                    DataTable dt1 = SQLOp.GetTable(sql);
                    if(dt1.Rows.Count>=1)
                    {
                      
                    }
                    else
                    {

                        double weight1=0.00;
                        
                        double.TryParse(dt.Rows[i]["包装桶皮重"].ToString(),out weight1);
                        //weight1 = weight1 * 10;
                        string weight2 = weight1.ToString("0000");
                        sql = "INSERT INTO productData (barrelID,buyTime,serviceTime,supplier, barrelWeight,barrelSize,productCode,batchNum,washState,rinseTimes,faultCodes,costumeName,updateTime)" +
                                 "VALUES('" + dt.Rows[i]["桶号"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["桶生产日期"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["使用周期"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["桶生产厂家"].ToString() + "'" +
                                 ",'" + weight2 + "'" +
                                 ",'" + dt.Rows[i]["桶规格"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["产品编码"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["产品批号"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["桶清洗状态"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["润洗次数"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["故障代码"].ToString() + "'" +
                                 ",'" + dt.Rows[i]["客户名称"].ToString() + "'" +
                                 ",'" + System.DateTime.Now.ToString() + "')";
                        SQLOp.OpenConnection();
                        int m = SQLOp.OperateDate(sql);
                        j = j + m;
                    }
                    

                }
                MessageBox.Show("仅可导入库中不存在桶号数据！共导入桶数据：" + j + "条;");
                ImportProcess = 0;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                //throw;
            }

        }
        public RelayCommandBase ImportProductDataCommand
        {
            get
            {
                return new RelayCommandBase((arg) =>
                {
                    Task task = new Task(ImportProductData);

                    task.Start();
                    //lblMsg.Content = “Processing File, Please wait…”;

                    //int count = await task;//Not Block UI

                    //lblMsg.Content = count.ToString() + " Characters in file";


                });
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
}
