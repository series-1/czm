using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModels.Log;
using ViewModels.SQL;

namespace ViewModels.Produce.EditProduce
{
    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel()
        {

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


        public class GrourpValue : ViewModel
        {

            public int ID { get; set; }
            public string barrelID { get; set; }//桶号

            public string barrelWeight { get; set; }//桶皮重

            public string batchNum { get; set; }//产品编号

            public string washState { get; set; }//清洗状态


         







        }



        #region 计划新增,所需元素
        private string barrelID { get; set; } = "未获取";
        /// <summary>
        /// 桶号
        /// </summary>
        public string BarrelID
        {
            get
            {
                return barrelID;
            }
            set
            {
                barrelID = value;
                Notify("BarrelID");
            }
        }

        private string pressOutStation { get; set; }
        /// <summary>
        /// 压残站号
        /// </summary>
        public string PressOutStation
        {
            get
            {
                return pressOutStation;
            }
            set
            {
                pressOutStation = value;
                Notify("PressOutStation");
            }
        }



        private string pressUpdateToMesStates { get; set; }
        /// <summary>
        /// 压残站上传MES状态
        /// </summary>
        public string PressUpdateToMesStates
        {
            get
            {
                return pressUpdateToMesStates;
            }
            set
            {
                pressUpdateToMesStates = value;
                Notify("PressUpdateToMesStates");
            }
        }


        private string pressFaultCode { get; set; }
        /// <summary>
        /// 压残错误代码
        /// </summary>
        public string PressFaultCode
        {
            get
            {
                return pressFaultCode;
            }
            set
            {
                pressFaultCode = value;
                Notify("PressFaultCode");
            }
        }

        private string afterPressFaultCode { get; set; }
        /// <summary>
        /// 压残后错误代码
        /// </summary>
        public string AfterPressFaultCode
        {
            get
            {
                return afterPressFaultCode;
            }
            set
            {
                afterPressFaultCode = value;
                Notify("AfterPressFaultCode");
            }
        }

        private string updateStateAfterPress { get; set; } 
        /// <summary>
        /// 压残后上传状态
        /// </summary>
        public string UpdateStateAfterPress
        {
            get
            {
                return updateStateAfterPress;
            }
            set
            {
                updateStateAfterPress = value;
                Notify("UpdateStateAfterPress");
            }
        }
        private string washStationNum { get; set; } 
        /// <summary>
        /// 润洗站号
        /// </summary>
        public string WashStationNum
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
        private string weightStatesAfterRinse { get; set; }
        /// <summary>
        /// 润洗后上传状态
        /// </summary>
        public string WeightStatesAfterRinse
        {
            get
            {
                return weightStatesAfterRinse;
            }
            set
            {
                weightStatesAfterRinse = value;
                Notify("WeightStatesAfterRinse");
            }
        }

        private string rinseFaultCode { get; set; }
        /// <summary>
        /// 润洗错误状态
        /// </summary>
        public string RinseFaultCode
        {
            get
            {
                return rinseFaultCode;
            }
            set
            {
                rinseFaultCode = value;
                Notify("RinseFaultCode");
            }
        }
        private string rinseUpdateToMESStates { get; set; }
        /// <summary>
        /// 润洗上传MES状态
        /// </summary>
        public string RinseUpdateToMESStates
        {
            get
            {
                return rinseUpdateToMESStates;
            }
            set
            {
                rinseUpdateToMESStates = value;
                Notify("RinseUpdateToMESStates");
            }
        }


        private string iD { get; set; }

        /// <summary>
        /// 查找行ID
        /// </summary>
        public string ID
        {
            get
            {
                return iD;
            }
            set
            {
                iD = value;
                Notify("ID");
                //selectPlan(ID);
            }
        }
        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        #endregion

        /// <summary>
        /// 查询计划，命令
        /// </summary>
        public RelayCommand SelectPlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    string context = arg as string;
                    selectPlan(context);
                    //MessageBox.Show("Click " + context);

                });
            }
        }
        /// <summary>
        /// 编辑计划，命令
        /// </summary>
        public RelayCommand EditPlan
        {
            get
            {
                return new RelayCommand((arg) =>
                {

                    string context = arg as string;
                    editPlan(ID, BarrelID, PressOutStation,int.Parse(PressFaultCode), int.Parse(AfterPressFaultCode),UpdateStateAfterPress,  PressUpdateToMesStates, WashStationNum, int.Parse(RinseFaultCode),WeightStatesAfterRinse, RinseUpdateToMESStates);
                    //MessageBox.Show("Click " + context);

                });
            }
        }

        /// <summary>
        /// 修改结果
        /// </summary>
        public void editPlan(string ID, string BarrelID, string pressOutStation, int PressFaultCode, int AfterPressFaultCode, string updateStateAfterPress, string pressUpdateToMesStates, string WashStationNum, int RinseFaultCode, string weightStatesAfterRinse, string rinseUpdateToMESStates)
        {

            string msg = "确定需要修改 序号=" + ID + "桶号 = " + BarrelID +  "的记录吗？";
            if (MessageBox.Show(msg, "提示", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {



                string sql = "";
                int num = 0;//修改条目计数

                sql = string.Format(@"update [ZhongHua].[dbo].[produceData] Set [pressOutStation] ='{0}',[pressFaultCode] ='{1}',[afterPressFaultCode] ='{2}',[updateStateAfterPress]='{3}',[pressUpdateToMesStates]='{4}',
                            [WashStationNum]='{5}',[rinseFaultCode]='{6}',[weightStatesAfterRinse]={7},[rinseUpdateToMESStates]={8} ,[BarrelID]='{9}' where [ID]={10}",
                            pressOutStation, PressFaultCode, AfterPressFaultCode, updateStateAfterPress, pressUpdateToMesStates, WashStationNum, RinseFaultCode,weightStatesAfterRinse, rinseUpdateToMESStates, BarrelID, ID);

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                if (j > 0)
                {
                    MessageBox.Show("已修改，序号=" + ID + "桶号 = " + BarrelID + "的记录");
                    //写入日志

                    LogAdd.textLogAdd("已修改，序号=" + ID + "桶号 = " + BarrelID + "的记录");
                }
                  else
                    MessageBox.Show("序号=" + ID + "桶号 = " + BarrelID + "记录修改错误");


                return;
            }

        }

        /// <summary>
        /// 查询结果
        /// </summary>
        public void selectPlan(string inID)
        {

            string sql = "";
            string sql1 = "select * from [dbo].[ProduceData] where ";
            string sql2 = "";

            if (inID != null)
            {
                sql2 = "ID =" + inID + " ";
            }
            else
            {
                sql2 = " 1=1 ";
            }


            sql = sql1 + sql2;


            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            if (dt.Rows.Count <= 0)
            {

                MessageBox.Show("未查到记录！");

            }
            else if (dt.Rows.Count > 1000)
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录大于1000！超出显示范围！请重新选择查询方式！");


            }
            else
            {
                MessageBox.Show("共查到" + dt.Rows.Count + "记录！");
                ID = dt.Rows[0]["ID"].ToString();
                BarrelID = dt.Rows[0]["barrelID"].ToString();
                PressOutStation = dt.Rows[0]["pressOutStation"].ToString();
                PressFaultCode = dt.Rows[0]["PressFaultCode"].ToString();
                UpdateStateAfterPress = dt.Rows[0]["updateStateAfterPress"].ToString();
                AfterPressFaultCode = dt.Rows[0]["afterPressFaultCode"].ToString();
                PressUpdateToMesStates = dt.Rows[0]["pressUpdateToMesStates"].ToString();
                WashStationNum = dt.Rows[0]["washStationNum"].ToString();
                RinseFaultCode = dt.Rows[0]["rinseFaultCode"].ToString();
                WeightStatesAfterRinse = dt.Rows[0]["weightStatesAfterRinse"].ToString();
                RinseUpdateToMESStates = dt.Rows[0]["rinseUpdateToMESStates"].ToString();
              





            }

        }

    }
}
