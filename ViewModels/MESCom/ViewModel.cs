using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ViewModels.Http;
using ViewModels.GlobalData;
using ViewModels.RFIDModels;
using ViewModels.S7Client;
using Newtonsoft.Json;
using S7.Net.Types;
using System.Windows;
using S7.Net;
using NPOI.POIFS.Storage;
using System.Collections;
using NPOI.SS.Formula.Functions;
using System.Data;
using ViewModels.Log;
using ViewModels.SQL;
using NPOI.POIFS.Crypt.Dsig;
using Org.BouncyCastle.Math;
using static ViewModels.RFIDModels.Model;
using System.Timers;

namespace ViewModels.MESCom
{
    public class ViewModel
    {

        private Http.ViewModel http = new Http.ViewModel();
        private S7Client.ViewModel S7Client = new S7Client.ViewModel();
        /// <summary>
        /// 数据库操作,NEW
        /// </summary>
        private SQLOprate SQLOp = new SQLOprate();
        /// <summary>
        /// 日志写入
        /// </summary>
        private LogAdd LogAdd = new LogAdd();
        public void connectPLC()
        {
            //链接PLC
            GlobalData.Model.RFIDModel.plcConStateStr = S7Client.connectPLC();

        }
        /// <summary>
        /// 校验RFID方法
        /// </summary>
        public void checkRFID()
        {
            if (GlobalData.Model.RFIDModel.checkRFIDFromSQL)
            {
                 checkRFIDFromSQL();
            }
            else
            {
                checkRFIDFromMes();
                checkWaitClean();
            }


        }
        /// <summary>
        /// 校验RFID方法,从本地SQL
        /// </summary>
        public void checkRFIDFromSQL()
        {




            //获取数据
            bool state = S7Client.ReadClass(GlobalData.Model.RFIDModel.GetS7ClassData, 105,200);
            if (state)
            {
                //发送心跳
                if (GlobalData.Model.RFIDModel.SendS7ClassData.bit)
                    GlobalData.Model.RFIDModel.SendS7ClassData.bit = false;
                else
                    GlobalData.Model.RFIDModel.SendS7ClassData.bit = true;


                //心跳
                GlobalData.Model.RFIDModel.PlcBit = GlobalData.Model.RFIDModel.GetS7ClassData.Bit;

                //请求数据
                if (GlobalData.Model.RFIDModel.GetS7ClassData.Request != GlobalData.Model.RFIDModel.GetS7RequstTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDRequest = GlobalData.Model.RFIDModel.GetS7ClassData.Request;
                }
                GlobalData.Model.RFIDModel.GetS7RequstTrigger = GlobalData.Model.RFIDModel.GetS7ClassData.Request;



                //编码桶号数据
                string CheckRfidBarrelNum = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);
                if (CheckRfidBarrelNum != GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRfidBarrelNum = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);
                }
                GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);


                //确认完成
                GlobalData.Model.RFIDModel.CheckRFIDDoneACK = GlobalData.Model.RFIDModel.GetS7ClassData.DoneACK;
                if (GlobalData.Model.RFIDModel.CheckRFIDDoneACK)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                    GlobalData.Model.RFIDModel.CheckRFIDError = false;
                    GlobalData.Model.RFIDModel.CheckRFIDRun = false;
                }


            }






            //开始一个查询
            if (GlobalData.Model.RFIDModel.CheckRFIDRequest == true && GlobalData.Model.RFIDModel.checkRFIDTrigger == false)
            {

                GlobalData.Model.RFIDModel.CheckRFIDError = false;
                GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                GlobalData.Model.RFIDModel.CheckRFIDRun = true;
                //写入PLC数据
                S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData, 105, 0);


                //查询RFID数据，从数据库                
                string sql;

                sql = string.Format(@"select   * from  [ZhongHua].[dbo].[ProductData] Where [barrelID] ='{0}'",
                                GlobalData.Model.RFIDModel.CheckRfidBarrelNum);
                SQLOp.OpenConnection();
                DataTable dt = SQLOp.GetTable(sql);
                int RowsCount;
                RowsCount = dt.Rows.Count;
                try
                {
                    if (RowsCount == 1)
                    {
                        GlobalData.Model.RFIDModel.RFIDData.barrelID = dt.Rows[0]["barrelID"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.buyTime = dt.Rows[0]["buyTime"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.serviceTime = dt.Rows[0]["serviceTime"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.supplier = dt.Rows[0]["supplier"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.barrelWeight = dt.Rows[0]["barrelWeight"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.barrelSize = dt.Rows[0]["barrelSize"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.productCode = dt.Rows[0]["productCode"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.batchNum = dt.Rows[0]["batchNum"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.washState = dt.Rows[0]["washState"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.rinseTimes = dt.Rows[0]["rinseTimes"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.faultCodes = dt.Rows[0]["faultCodes"].ToString().Trim();
                        GlobalData.Model.RFIDModel.RFIDData.costumeName = dt.Rows[0]["costumeName"].ToString().Trim();

                        //合并字符串
                        string str = GlobalData.Model.RFIDModel.RFIDData.barrelID + "," + GlobalData.Model.RFIDModel.RFIDData.buyTime + "," + GlobalData.Model.RFIDModel.RFIDData.serviceTime + "," + GlobalData.Model.RFIDModel.RFIDData.supplier
                            + "," + GlobalData.Model.RFIDModel.RFIDData.barrelWeight + "," + GlobalData.Model.RFIDModel.RFIDData.barrelSize + "," + GlobalData.Model.RFIDModel.RFIDData.productCode
                            + "," + GlobalData.Model.RFIDModel.RFIDData.batchNum + "," + GlobalData.Model.RFIDModel.RFIDData.washState + "," + GlobalData.Model.RFIDModel.RFIDData.rinseTimes
                            + "," + GlobalData.Model.RFIDModel.RFIDData.faultCodes + "," + GlobalData.Model.RFIDModel.RFIDData.costumeName + "&";
                        //转字符数组
                        GlobalData.Model.RFIDModel.SendS7ClassData.barrelMessage = Encoding.UTF8.GetBytes(str);

                        //请求错误
                        GlobalData.Model.RFIDModel.CheckRFIDError = false;

                        LogAdd.textLogAdd("ViewModels.MESCom；从本地数据库，CheckRFID，查询成功，" + GlobalData.Model.RFIDModel.PostData);

                        //成功统计
                        GlobalData.Model.RFIDModel.checkCount++;
                    }
                    else
                    {
                        GlobalData.Model.RFIDModel.RFIDData.barrelID="未查到";
                        GlobalData.Model.RFIDModel.CheckRFIDError = true;

                    }
                }


                catch (Exception ex)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDError = true;
                    //MessageBox.Show("json反序列化错误" + ex.Message);
                    //throw;
                    LogAdd.textLogAdd("CheckRFID，SQL错误，" + GlobalData.Model.RFIDModel.RFIDData.barrelID.ToString());
                }


                //用于刷新界面，单独修改class中一个变量无法通知界面
                GlobalData.Model.RFIDModel.RFIDData = GlobalData.Model.RFIDModel.RFIDData;
                //请求完成
                GlobalData.Model.RFIDModel.CheckRFIDRun = false;
                GlobalData.Model.RFIDModel.CheckRFIDDone = true;

            }


            //触发状态记录

            GlobalData.Model.RFIDModel.checkRFIDTrigger = GlobalData.Model.RFIDModel.CheckRFIDRequest;
            //写入PLC
            GlobalData.Model.RFIDModel.SendS7ClassData.run = GlobalData.Model.RFIDModel.CheckRFIDRun;
            GlobalData.Model.RFIDModel.SendS7ClassData.Error = GlobalData.Model.RFIDModel.CheckRFIDError;
            GlobalData.Model.RFIDModel.SendS7ClassData.Done = GlobalData.Model.RFIDModel.CheckRFIDDone;
            //S7Client.WriteBytes(DataType.DataBlock, 92, 160, GlobalData.Model.RFIDModel.SendS7ClassData.rfidByte);
            S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData, 105, 0);



        }

        /// <summary>
        /// 校验RFID方法,从MES
        /// </summary>
        public void checkRFIDFromMes()
        {
            //GlobalData.Model.RFIDModel.currentDataNums = "当前105段获取到request值为  true";
            //获取数据
            bool state = S7Client.ReadClass(GlobalData.Model.RFIDModel.GetS7ClassData, 105,200);
            if (state)
            {
                //发送心跳
                if (GlobalData.Model.RFIDModel.SendS7ClassData.bit)
                    GlobalData.Model.RFIDModel.SendS7ClassData.bit = false;
                else
                    GlobalData.Model.RFIDModel.SendS7ClassData.bit = true;

                GlobalData.Model.RFIDModel.currentDataNums = "当前105段获取到request值为  true";
                //心跳
                GlobalData.Model.RFIDModel.PlcBit = GlobalData.Model.RFIDModel.GetS7ClassData.Bit;

                //请求数据
                if (GlobalData.Model.RFIDModel.GetS7ClassData.Request != GlobalData.Model.RFIDModel.GetS7RequstTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDRequest = GlobalData.Model.RFIDModel.GetS7ClassData.Request;
                }
                GlobalData.Model.RFIDModel.GetS7RequstTrigger = GlobalData.Model.RFIDModel.GetS7ClassData.Request;



                //编码桶号数据
                string CheckRfidBarrelNum = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);
                if (CheckRfidBarrelNum!= GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRfidBarrelNum = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);
                }
                GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte);


                //确认完成
                GlobalData.Model.RFIDModel.CheckRFIDDoneACK = GlobalData.Model.RFIDModel.GetS7ClassData.DoneACK;
                if (GlobalData.Model.RFIDModel.CheckRFIDDoneACK)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                    GlobalData.Model.RFIDModel.CheckRFIDError = false;
                    GlobalData.Model.RFIDModel.CheckRFIDRun = false;
                }


            }

            //开始一个查询
            if (GlobalData.Model.RFIDModel.CheckRFIDRequest == true && GlobalData.Model.RFIDModel.checkRFIDTrigger == false)
            {
                GlobalData.Model.RFIDModel.CheckRFIDError = false;
                GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                GlobalData.Model.RFIDModel.CheckRFIDRun = true;
                //写入PLC数据
                S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData, 105, 0);



                //restsharp post桶数据
                GlobalData.Model.RFIDModel.PostData = http.checkRfidPost(GlobalData.Model.RFIDModel.CheckRfidBarrelNum);
                GlobalData.Model.RFIDModel.currentDataNums = "向工厂MES查询数据";
                if (GlobalData.Model.RFIDModel.PostData != "false")
                {
                    try
                    {
                        GlobalData.Model.RFIDModel.CheckRfidBackData = JsonConvert.DeserializeObject<RFIDModels.Model.checkRfidFromMes>(GlobalData.Model.RFIDModel.PostData);


                        GlobalData.Model.RFIDModel.RFIDData.barrelID = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].PackingCode.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.buyTime = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].BuyTime.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.serviceTime = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].ServiceInterval.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.supplier = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].Supplier.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.barrelWeight = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].Tare.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.barrelSize = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].PackingSize.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.productCode = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].ProductCode.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.batchNum = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].BatchNumber.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.washState = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].TestConclusion.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.rinseTimes = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].RwashNum.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.faultCodes = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].FaultCodes.Trim();
                        GlobalData.Model.RFIDModel.RFIDData.costumeName = GlobalData.Model.RFIDModel.CheckRfidBackData.Data[0].Name.Trim();





                        //更新本地数据库桶数据
                        updateProduct(GlobalData.Model.RFIDModel.RFIDData.barrelID, GlobalData.Model.RFIDModel.RFIDData.buyTime, GlobalData.Model.RFIDModel.RFIDData.serviceTime,
                            GlobalData.Model.RFIDModel.RFIDData.supplier, GlobalData.Model.RFIDModel.RFIDData.barrelWeight, GlobalData.Model.RFIDModel.RFIDData.barrelSize,
                            GlobalData.Model.RFIDModel.RFIDData.productCode, GlobalData.Model.RFIDModel.RFIDData.batchNum, GlobalData.Model.RFIDModel.RFIDData.washState,
                            GlobalData.Model.RFIDModel.RFIDData.rinseTimes, GlobalData.Model.RFIDModel.RFIDData.faultCodes, GlobalData.Model.RFIDModel.RFIDData.costumeName);

                        //合并字符串
                        string str = GlobalData.Model.RFIDModel.RFIDData.barrelID +","+ GlobalData.Model.RFIDModel.RFIDData.buyTime + "," + GlobalData.Model.RFIDModel.RFIDData.serviceTime + "," + GlobalData.Model.RFIDModel.RFIDData.supplier
                            + "," + GlobalData.Model.RFIDModel.RFIDData.barrelWeight + "," + GlobalData.Model.RFIDModel.RFIDData.barrelSize + "," + GlobalData.Model.RFIDModel.RFIDData.productCode
                            + "," + GlobalData.Model.RFIDModel.RFIDData.batchNum + "," + GlobalData.Model.RFIDModel.RFIDData.washState + "," + GlobalData.Model.RFIDModel.RFIDData.rinseTimes
                            + "," + GlobalData.Model.RFIDModel.RFIDData.faultCodes + "," + GlobalData.Model.RFIDModel.RFIDData.costumeName+"&";
                        //转字符数组
                        GlobalData.Model.RFIDModel.SendS7ClassData.barrelMessage = Encoding.UTF8.GetBytes(str);



                        //请求错误
                        GlobalData.Model.RFIDModel.CheckRFIDError = false;

                        LogAdd.textLogAdd("ViewModels.MESCom;"+ "checkRFIDFromMes，查询成功，" + GlobalData.Model.RFIDModel.PostData);
                        GlobalData.Model.RFIDModel.currentDataNums = "向工厂MES查询数据 查询成功";
                        //成功统计
                        GlobalData.Model.RFIDModel.checkCount++;

                    }

                    catch (Exception ex)
                    {
                        GlobalData.Model.RFIDModel.SendS7ClassData.barrelMessage = Encoding.UTF8.GetBytes("000");
                        GlobalData.Model.RFIDModel.CheckRFIDError = true;
                        //MessageBox.Show("json反序列化错误" + ex.Message);
                        //throw;
                        GlobalData.Model.RFIDModel.currentDataNums = "向工厂MES查询数据 json反序列化错误";
                        LogAdd.textLogAdd(" MEScon，checkRFIDFromMes，json反序列化错误，" + GlobalData.Model.RFIDModel.RFIDData.barrelID);
                    }




                }
                else
                {
                    GlobalData.Model.RFIDModel.SendS7ClassData.barrelMessage = Encoding.UTF8.GetBytes("000");
                    GlobalData.Model.RFIDModel.CheckRFIDError = true;

                }
                    

                //用于刷新界面，单独修改class中一个变量无法通知界面
                GlobalData.Model.RFIDModel.RFIDData = GlobalData.Model.RFIDModel.RFIDData;
                //请求完成
                GlobalData.Model.RFIDModel.CheckRFIDRun = false;
                GlobalData.Model.RFIDModel.CheckRFIDDone = true;

            }

            //触发状态记录

            GlobalData.Model.RFIDModel.checkRFIDTrigger = GlobalData.Model.RFIDModel.CheckRFIDRequest;
            //写入PLC
            GlobalData.Model.RFIDModel.SendS7ClassData.run = GlobalData.Model.RFIDModel.CheckRFIDRun;
            GlobalData.Model.RFIDModel.SendS7ClassData.Error = GlobalData.Model.RFIDModel.CheckRFIDError;
            GlobalData.Model.RFIDModel.SendS7ClassData.Done = GlobalData.Model.RFIDModel.CheckRFIDDone;
            //S7Client.WriteBytes(DataType.DataBlock, 92, 160, GlobalData.Model.RFIDModel.SendS7ClassData.rfidByte);
            S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData, 105, 0);



        }
        /// <summary>
        /// 更新桶信息
        /// </summary>
        /// <param name="barrelID"></param>
        /// <param name="buyTime"></param>
        /// <param name="serviceTime"></param>
        /// <param name="supplier"></param>
        /// <param name="barrelWeight"></param>
        /// <param name="barrelSize"></param>
        /// <param name="productCode"></param>
        /// <param name="batchNum"></param>
        /// <param name="washState"></param>
        /// <param name="rinseTimes"></param>
        /// <param name="faultCodes"></param>
        /// <param name="costumeName"></param>
        public void updateProduct(string barrelID,string buyTime,string serviceTime,string supplier,string barrelWeight,string barrelSize,string productCode,string batchNum,string washState,string rinseTimes,string faultCodes,string costumeName)
        {
            //查询桶编号是否存在
            string sql;

            sql = string.Format(@"select   * from  [ZhongHua].[dbo].[ProductData] Where [barrelID] ='{0}'",
                            barrelID);
            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);
            int RowsCount;
            RowsCount=dt.Rows.Count;
            try
            {
                if (RowsCount == 1)
                {
                    //查到1行数据
                    sql = string.Format(@"update    [ZhongHua].[dbo].[ProductData]  set   [buyTime]='{0}',[serviceTime]='{1}', [supplier]='{2}', [barrelWeight]='{3}', [barrelSize]='{4}', [productCode]='{5}', [batchNum]='{6}', [washState]='{7}', [rinseTimes]='{8}', [faultCodes]='{9}', [costumeName]='{10}',[updateTime]='{11}'  Where [barrelID] ='{12}'",
                                buyTime, serviceTime, supplier, barrelWeight, barrelSize, productCode, batchNum, washState, rinseTimes, faultCodes, costumeName, System.DateTime.Now.ToString(), barrelID);
                    SQLOp.OpenConnection();
                    int re;
                    re = SQLOp.OperateDate(sql);

                    if (re == 1)
                    {
                        LogAdd.textLogAdd("更新桶数据成功" + barrelID);
                    }
                    else {
                        LogAdd.textLogAdd("更新桶数据失败" + barrelID);
                    }

                }
                else if (RowsCount == 0)
                {
                    //未查到0行数据
                    sql = string.Format(@"insert into  [ZhongHua].[dbo].[ProductData]  (barrelID,buyTime,serviceTime, supplier, barrelWeight, barrelSize,productCode, batchNum, washState, rinseTimes, faultCodes, costumeName,updateTime) values ('{0}' ,'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
                                barrelID, buyTime, serviceTime, supplier, barrelWeight, barrelSize, productCode, batchNum, washState, rinseTimes, faultCodes, costumeName,System.DateTime.Now.ToString());
                    SQLOp.OpenConnection();
                    int re;
                    re = SQLOp.OperateDate(sql);
                    
                    if (re == 1)
                    {
                        LogAdd.textLogAdd("插入桶数据成功" + barrelID);
                    }

                }
                else if (RowsCount > 1)
                {

                    //未查到大于1行数据
                    LogAdd.textLogAdd("存在相同桶数据" + barrelID);
                    //未查到0行数据"delete  from [dbo].[productData] where stationNum is null";
                    sql = string.Format(@"delete from [dbo].[ProductData]  where  barrelID='{0}' ", barrelID);

                    SQLOp.OpenConnection();
                    int re;
                    re = SQLOp.OperateDate(sql);
                    
                    if (re == 1)
                    {
                        LogAdd.textLogAdd("删除桶数据成功" + barrelID);
                    }

                }
            }
            catch (Exception ex)
            {
                LogAdd.textLogAdd("更新桶数据发生错误" + ex.ToString());
                //throw;
            }






        }
        /// <summary>
        /// 上传压残数据
        /// </summary>
        public void PressUpdateMes()
        {

            //初始化数据
            GlobalData.Model.PressUpdateModel.FromMesData.Result = false;


            //查询未上传数据
            string sql = "select top 1 * from [dbo].[ProduceData] where ( 1<=pressOutStation and pressOutStation <=5) and updateStateAfterPress=1 and pressUpdateToMesStates=0";

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);



            //查到数据
            if (dt.Rows.Count == 1 )
            {
                GlobalData.Model.RFIDModel.currentDataNums = "查询到一个未上传的压残数据";
                LogAdd.textLogAdd(GlobalData.Model.RFIDModel.currentDataNums);
                //请求上传
                GlobalData.Model.PressUpdateModel.Request = true;
                //
                GlobalData.Model.PressUpdateModel.ID = dt.Rows[0]["ID"].ToString();
                GlobalData.Model.PressUpdateModel.ToMesData.barrelID = dt.Rows[0]["barrelID"].ToString();
                //GlobalData.Model.PressUpdateModel.ToMesData.barrelID = "123";
                GlobalData.Model.PressUpdateModel.ToMesData.pushUpdateTime = dt.Rows[0]["pressUpdateTime"].ToString();
                GlobalData.Model.PressUpdateModel.ToMesData.liquidWeight = dt.Rows[0]["liquidWeight"].ToString();
                GlobalData.Model.PressUpdateModel.ToMesData.pressAfterPush = dt.Rows[0]["pressAfterPush"].ToString();
                GlobalData.Model.PressUpdateModel.ToMesData.barrelLiquidWeightAfterPress = dt.Rows[0]["barrelLiquidWeightAfterPress"].ToString();
                GlobalData.Model.PressUpdateModel.ToMesData.pressOutTime = dt.Rows[0]["pressOutTime"].ToString();

                //压残错误代码，0无异常，1在不合格处下线，2更改桶为水洗状态
                int pressResult = 0;
                try
                {
                    pressResult = int.Parse(dt.Rows[0]["pressFaultCode"].ToString().Trim());
                }
                catch (Exception ex)
                {
                    GlobalData.Model.RFIDModel.currentDataNums = "上传压残数据错误";
                    LogAdd.textLogAdd("上传压残数据发生错误,PressUpdateMes()" + ex.ToString());
                }

                //压残不合格，桶初始压力低
                if (pressResult == 2)
                {
                    GlobalData.Model.PressUpdateModel.ToMesData.pressResult = "0";
                    GlobalData.Model.RFIDModel.currentDataNums = "压残 不合格";
                }
                //压残合格
                else
                {
                    GlobalData.Model.PressUpdateModel.ToMesData.pressResult = "1";
                    GlobalData.Model.RFIDModel.currentDataNums = "压残 合格";
                }




                //类内元素改变，界面不响应，用类修改出发响应
                GlobalData.Model.PressUpdateModel.ToMesData = GlobalData.Model.PressUpdateModel.ToMesData;

            }

            else
            {
                //MessageBox.Show("未查到记录！");
                //请求上传
                GlobalData.Model.PressUpdateModel.Request = false;
            }


            if (GlobalData.Model.PressUpdateModel.DoneACK)
            {
                GlobalData.Model.PressUpdateModel.Done = false;
                GlobalData.Model.PressUpdateModel.Error = false;
                GlobalData.Model.PressUpdateModel.Run = false;
                GlobalData.Model.PressUpdateModel.DoneACK = false;
            }
            //上传数据
            try
            {
                //GlobalData.Model.UpdateModel.FromMesData = JsonConvert.DeserializeObject<Update.FromMes>(GlobalData.Model.UpdateModel.ReturnJson);
                //序列化请求json
                GlobalData.Model.PressUpdateModel.RequestJson = JsonConvert.SerializeObject(GlobalData.Model.PressUpdateModel.ToMesData, Formatting.Indented);
                if (GlobalData.Model.PressUpdateModel.Request == true)
                {
                    GlobalData.Model.PressUpdateModel.Error = false;
                    GlobalData.Model.PressUpdateModel.Done = false;
                    GlobalData.Model.PressUpdateModel.Run = true;
                    //接口执行
                    GlobalData.Model.RFIDModel.currentDataNums = "请求上传压残数据到工厂MES" + dt.Rows[0]["barrelID"].ToString();
                    LogAdd.textLogAdd(GlobalData.Model.RFIDModel.currentDataNums);
                    GlobalData.Model.PressUpdateModel.ReturnJson = http.UpdatePressDataPost(GlobalData.Model.PressUpdateModel.RequestJson);
                    if (GlobalData.Model.RFIDModel.PostData != "false" && GlobalData.Model.PressUpdateModel.ReturnJson != "false")
                    {
                        GlobalData.Model.RFIDModel.currentDataNums = "请求上传压残数据到工厂MES 成功" + dt.Rows[0]["barrelID"].ToString();
                        LogAdd.textLogAdd("请求上传压残数据到工厂MES 成功" + dt.Rows[0]["barrelID"].ToString());
                        try
                        {
                            //反序列化json,得到数据
                            GlobalData.Model.PressUpdateModel.FromMesData = JsonConvert.DeserializeObject<PressUpdate.FromMes>(GlobalData.Model.PressUpdateModel.ReturnJson);
                        }
                        catch (Exception ex)
                        {

                            
                            LogAdd.textLogAdd("向工厂MES上传压残数据发生错误,PressUpdateMes()，反序列化json错误" + ex.ToString());
                            //throw;
                        }

                        if (GlobalData.Model.PressUpdateModel.FromMesData.Result == true)
                        {
                            //无错误
                            GlobalData.Model.PressUpdateModel.Error = false;
                            GlobalData.Model.RFIDModel.currentDataNums = "请求上传压残数据到工厂MES 收到无错误" + dt.Rows[0]["barrelID"].ToString();
                            LogAdd.textLogAdd(GlobalData.Model.RFIDModel.currentDataNums);
                            //if (GlobalData.Model.UpdateModel.)
                        }
                        else
                            //错误
                            GlobalData.Model.PressUpdateModel.Error = true;

                    }
                    else
                    {
                        //错误
                        GlobalData.Model.PressUpdateModel.Error = true;
                        //GlobalData.Model.RFIDModel.currentDataNums = "请求上传压残数据到工厂MES ***********  失败 ********** 失败********" + dt.Rows[0]["barrelID"].ToString();
                        LogAdd.textLogAdd("请求上传压残数据到工厂MES ***********  失败 ********** 失败********" + dt.Rows[0]["barrelID"].ToString());
                    }
                    //完成
                    GlobalData.Model.PressUpdateModel.Done = true;
                    GlobalData.Model.PressUpdateModel.Run = false;
                }



            }
            catch (Exception ex)
            {
                LogAdd.textLogAdd("向工厂MES上传压残数据发生错误,PressUpdateMes()，反序列化json错误" + ex.ToString());
                //MessageBox.Show(ex.ToString());
                //throw;
            }


            //刷新上传状态
            if (GlobalData.Model.PressUpdateModel.Request == true && GlobalData.Model.PressUpdateModel.Done == true && GlobalData.Model.PressUpdateModel.Error == false)
            {


                string updateStates = "1";
                int num = 0;//上传条目计数

                sql = string.Format(@"update [ZhongHua].[dbo].[ProduceData] Set [pressUpdateToMesStates] ='{0}',[pressUpdateToMesTime]='{1}' where [ID]='{2}' and [barrelID]='{3}'",
                            updateStates, System.DateTime.Now.ToString(), GlobalData.Model.PressUpdateModel.ID, GlobalData.Model.PressUpdateModel.ToMesData.barrelID);

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                if (j == 1)
                {
                    LogAdd.textLogAdd("向工厂MES上传压残成功，已修改ID:" + GlobalData.Model.PressUpdateModel.ID + "，桶号：" + GlobalData.Model.PressUpdateModel.ToMesData.barrelID + "压残上传状态！" + GlobalData.Model.PressUpdateModel.RequestJson);
                    GlobalData.Model.PressUpdateModel.Request = false;
                    GlobalData.Model.PressUpdateModel.DoneACK = true;
                    GlobalData.Model.PressUpdateModel.updateCount++;
                }

            }

        }

        /// <summary>
        /// 上传润洗数据
        /// </summary>
        public void RinseUpdateMes()
        {

            //初始化数据
            GlobalData.Model.RinseUpdateModel.FromMesData.Result = false;
            

            //查询未上传数据
            string sql = "select top 1 * from [dbo].[ProduceData] where ( 1<=WashStationNum and WashStationNum <300)and weightStatesAfterRinse=1 and rinseUpdateToMESStates=0  ";

            SQLOp.OpenConnection();
            DataTable dt = SQLOp.GetTable(sql);

            //查到数据
            if (dt.Rows.Count == 1)
            {
                GlobalData.Model.RFIDModel.currentDataNums = "查询到一个润洗未上传" + dt.Rows[0]["barrelID"].ToString();
                LogAdd.textLogAdd("查询到一个润洗未上传" + dt.Rows[0]["barrelID"].ToString());
                //请求上传
                GlobalData.Model.RinseUpdateModel.Request = true;
                //
                GlobalData.Model.RinseUpdateModel.ID = dt.Rows[0]["ID"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.barrelID = dt.Rows[0]["barrelID"].ToString();
                //GlobalData.Model.RinseUpdateModel.ToMesData.barrelID = "123";
                GlobalData.Model.RinseUpdateModel.ToMesData.barrelLiquidWeight = dt.Rows[0]["barrelLiquidWeight"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.barrelLiquidWeightAfterPress = dt.Rows[0]["barrelLiquidWeightAfterPress"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.pressAfterPush = dt.Rows[0]["pressAfterPush"].ToString();


                GlobalData.Model.RinseUpdateModel.ToMesData.productCode = dt.Rows[0]["productCode"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.WashStationNum = dt.Rows[0]["WashStationNum"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.solventType = dt.Rows[0]["solventType"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.chroma = dt.Rows[0]["SprayColor"].ToString();

                GlobalData.Model.RinseUpdateModel.ToMesData.FlushFillFlow = dt.Rows[0]["FlushFillFlow"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.FlushMainPipeDown = dt.Rows[0]["FlushMainPipeDown"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.SprayFillFlow = dt.Rows[0]["SprayFillFlow"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.SprayMainPipeDown = dt.Rows[0]["SprayMainPipeDown"].ToString();

                GlobalData.Model.RinseUpdateModel.ToMesData.pressAfterRinse = dt.Rows[0]["pressEnd"].ToString();


                GlobalData.Model.RinseUpdateModel.ToMesData.weightAfterRinse = dt.Rows[0]["barrelLiquidWeightAfterRinse"].ToString();


                GlobalData.Model.RinseUpdateModel.ToMesData.barrelLiquidWeightAfterRinse = dt.Rows[0]["barrelLiquidWeightAfterRinse"].ToString();
                GlobalData.Model.RinseUpdateModel.ToMesData.rinseUpdateTime = dt.Rows[0]["rinseUpdateTime"].ToString();
                //洗桶状态，反馈11润洗合格
                GlobalData.Model.RinseUpdateModel.ToMesData.testConclusion ="11";
                

                //类内元素改变，界面不响应，用类修改出发响应
                GlobalData.Model.RinseUpdateModel.ToMesData = GlobalData.Model.RinseUpdateModel.ToMesData;
                LogAdd.textLogAdd("润洗将洗桶状态修改为testConclusion = 11 ");
            }

            else
            {
                //MessageBox.Show("未查到记录！");
                //请求上传
                GlobalData.Model.RinseUpdateModel.Request = false;
            }


            if (GlobalData.Model.RinseUpdateModel.DoneACK)
            {
                GlobalData.Model.RinseUpdateModel.Done = false;
                GlobalData.Model.RinseUpdateModel.Error = false;
                GlobalData.Model.RinseUpdateModel.Run = false;
                GlobalData.Model.RinseUpdateModel.DoneACK = false;
            }
            //上传数据
            try
            {
                //GlobalData.Model.UpdateModel.FromMesData = JsonConvert.DeserializeObject<Update.FromMes>(GlobalData.Model.UpdateModel.ReturnJson);
                //序列化请求json
                GlobalData.Model.RinseUpdateModel.RequestJson = JsonConvert.SerializeObject(GlobalData.Model.RinseUpdateModel.ToMesData, Formatting.Indented);
                if (GlobalData.Model.RinseUpdateModel.Request == true )
                {
                    GlobalData.Model.RinseUpdateModel.Error = false;
                    GlobalData.Model.RinseUpdateModel.Done = false;
                    GlobalData.Model.RinseUpdateModel.Run = true;
                    //接口执行
                    LogAdd.textLogAdd("请求上传润洗数据到工厂MES" + dt.Rows[0]["barrelID"].ToString());
                    GlobalData.Model.RinseUpdateModel.ReturnJson = http.UpdateRinseDataPost(GlobalData.Model.RinseUpdateModel.RequestJson);
                    if (GlobalData.Model.RFIDModel.PostData != "false")
                    {
                        LogAdd.textLogAdd("请求上传润洗数据到工厂MES  成功请求" + dt.Rows[0]["barrelID"].ToString());
                        try
                        {
                            //反序列化json,得到数据
                            GlobalData.Model.RinseUpdateModel.FromMesData = JsonConvert.DeserializeObject<RinseUpdate.FromMes>(GlobalData.Model.RinseUpdateModel.ReturnJson);
                        }
                        catch (Exception ex)
                        {
                            LogAdd.textLogAdd("上传润洗数据发生错误,RinseUpdateMes()，反序列化json错误" + ex.ToString());
                            ex.ToString();
                            //throw;
                        }
                        
                        if(GlobalData.Model.RinseUpdateModel.FromMesData.Result==true)
                        {
                            //无错误
                            GlobalData.Model.RinseUpdateModel.Error = false;
                            LogAdd.textLogAdd("请求上传润洗数据到工厂MES  成功上传给工厂mes" + dt.Rows[0]["barrelID"].ToString());
                            //if (GlobalData.Model.UpdateModel.)
                        }
                        else
                            //错误
                            GlobalData.Model.RinseUpdateModel.Error = true;

                    }
                    else
                    {
                        //错误
                        GlobalData.Model.RinseUpdateModel.Error = true;
                        LogAdd.textLogAdd("请求上传润洗数据到工厂MES  **************失败  失败  失败 *************" + dt.Rows[0]["barrelID"].ToString());
                    }
                    //完成
                    GlobalData.Model.RinseUpdateModel.Done = true;
                    GlobalData.Model.RinseUpdateModel.Run = false;
                }

                

            }
            catch (Exception ex)
            {
                LogAdd.textLogAdd("上传润洗数据发生错误,RinseUpdateMes()，反序列化json错误" + ex.ToString());
                //MessageBox.Show(ex.ToString());
                //throw;
            }


            //刷新上传状态
            if (GlobalData.Model.RinseUpdateModel.Request == true && GlobalData.Model.RinseUpdateModel.Done == true && GlobalData.Model.RinseUpdateModel.Error == false)
            {


                string updateStates = "1";
                int num = 0;//删除条目计数

                sql = string.Format(@"update [ZhongHua].[dbo].[ProduceData] Set [rinseUpdateToMESStates] ='{0}',[rinseUpdateToMESTime]='{1}' where [ID]='{2}' and [barrelID]='{3}'",
                            updateStates, System.DateTime.Now.ToString(), GlobalData.Model.RinseUpdateModel.ID, GlobalData.Model.RinseUpdateModel.ToMesData.barrelID);

                SQLOp.OpenConnection();
                int j = SQLOp.OperateDate(sql);
                if (j == 1)
                {
                    LogAdd.textLogAdd("已修改ID:" + GlobalData.Model.RinseUpdateModel.ID + "，桶号：" + GlobalData.Model.RinseUpdateModel.ToMesData.barrelID + "上传状态！"+ GlobalData.Model.RinseUpdateModel.RequestJson);
                    GlobalData.Model.RinseUpdateModel.Request = false;
                    GlobalData.Model.RinseUpdateModel.DoneACK = true;
                    GlobalData.Model.RinseUpdateModel.updateCount++;
                }

            }

        }

        /// <summary>
        /// 上传待清洗功能
        /// </summary>
        /// <summary>
        /// 校验待清洗
        /// </summary>
        public void checkWaitClean()
        {
            // 获取数据
            bool state = S7Client.ReadClass(GlobalData.Model.RFIDModel.GetS7ClassData, 105, 1024);
            if (state)
            {
                // 发送心跳
                //GlobalData.Model.RFIDModel.SendS7ClassData.bit = !GlobalData.Model.RFIDModel.SendS7ClassData.bit;

                // 心跳同步
                GlobalData.Model.RFIDModel.PlcBit = GlobalData.Model.RFIDModel.GetS7ClassData.Bit;

                // 请求数据处理
                if (GlobalData.Model.RFIDModel.GetS7ClassData.Request != GlobalData.Model.RFIDModel.GetS7RequstTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDRequest = GlobalData.Model.RFIDModel.GetS7ClassData.Request;
                    GlobalData.Model.RFIDModel.CheckRfidRetryCount = 0; // 重置计数器
                    GlobalData.Model.RFIDModel.IsProcessingCheck = false; // 重置处理状态
                }
                GlobalData.Model.RFIDModel.GetS7RequstTrigger = GlobalData.Model.RFIDModel.GetS7ClassData.Request;

                // 编码桶号数据
                string CheckRfidBarrelNum = System.Text.Encoding.UTF8.GetString(GlobalData.Model.RFIDModel.GetS7ClassData.rfidByte).Trim();
                //string CheckRfidBarrelNum = "123";
                if (CheckRfidBarrelNum != GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger)
                {
                    GlobalData.Model.RFIDModel.CheckRfidBarrelNum = CheckRfidBarrelNum;
                    GlobalData.Model.RFIDModel.CheckRfidBarrelNumTrigger = CheckRfidBarrelNum;
                }

                // 确认完成
                GlobalData.Model.RFIDModel.CheckRFIDDoneACK = GlobalData.Model.RFIDModel.GetS7ClassData.DoneACK;
                if (GlobalData.Model.RFIDModel.CheckRFIDDoneACK)
                {
                    GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                    GlobalData.Model.RFIDModel.CheckRFIDError = false;
                    GlobalData.Model.RFIDModel.CheckRFIDRun = false;
                    GlobalData.Model.RFIDModel.IsProcessingCheck = false; // 重置处理状态
                }
            }

            // 开始处理请求（确保只处理一次）
            if (GlobalData.Model.RFIDModel.CheckRFIDRequest && !GlobalData.Model.RFIDModel.IsProcessingCheck)
            {
                GlobalData.Model.RFIDModel.IsProcessingCheck = true; // 标记为正在处理
                GlobalData.Model.RFIDModel.CheckRFIDError = false;
                GlobalData.Model.RFIDModel.CheckRFIDDone = false;
                GlobalData.Model.RFIDModel.CheckRFIDRun = true;

                // 写入PLC正在处理
                //S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData, 105, 0);

                bool isSuccess = false;
                string errorMessage = "";

                // 最多重试5次
                for (int i = 0; i < 5; i++)
                {
                    // 调用接口
                    GlobalData.Model.RFIDModel.PostData = http.updateWaitCleanPost(GlobalData.Model.RFIDModel.CheckRfidBarrelNum);

                    if (GlobalData.Model.RFIDModel.PostData != "false")
                    {
                        try
                        {
                            var updateResponse = JsonConvert.DeserializeObject<UpdateWaitClearResponse>(GlobalData.Model.RFIDModel.PostData);

                            // 验证接口是否调用成功
                            if (updateResponse.Code == 200 && updateResponse.Result)
                            {
                                string packingCode = updateResponse.Data?[0]?.PackingCode?.Trim() ?? "";
                                GlobalData.Model.RFIDModel.RFIDData.barrelID = packingCode;
                                string str = $"{packingCode},,,,...&";
                                //GlobalData.Model.RFIDModel.SendS7ClassData.barrelMessage = Encoding.UTF8.GetBytes(str);

                                LogAdd.textLogAdd($"桶号：{packingCode}，返回：{GlobalData.Model.RFIDModel.PostData}");
                                GlobalData.Model.RFIDModel.checkCount++;
                                isSuccess = true;
                                break; // 成功则跳出循环
                            }
                            else
                            {
                                errorMessage = updateResponse.Info;
                                LogAdd.textLogAdd($"待清洗功能连接失败，接口返回失败，信息：{errorMessage}，重试次数：{i + 1}");
                            }
                        }
                        catch (Exception ex)
                        {
                            errorMessage = ex.Message;
                            LogAdd.textLogAdd($"JSON反序列化错误：{ex.Message}，桶号：{GlobalData.Model.RFIDModel.CheckRfidBarrelNum}，重试次数：{i + 1}");
                        }
                    }
                    else
                    {
                        errorMessage = "接口调用返回false";
                        LogAdd.textLogAdd($"接口调用失败，返回false，桶号：{GlobalData.Model.RFIDModel.CheckRfidBarrelNum}，重试次数：{i + 1}");
                    }

                    // 等待1秒后重试
                    System.Threading.Thread.Sleep(1000);
                }

                // 处理最终结果
                if (isSuccess)
                {
                    GlobalData.Model.RFIDModel.SendS7ClassData2.ok = true;
                    GlobalData.Model.RFIDModel.SendS7ClassData3.barrelID = Encoding.UTF8.GetBytes(GlobalData.Model.RFIDModel.CheckRfidBarrelNum);
                    // 写入PLC最终状态
                    S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData2, 105, 468);
                    S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData3, 105, 470);
                }
                else
                {
                    GlobalData.Model.RFIDModel.SendS7ClassData2.ok = false;
                    GlobalData.Model.RFIDModel.SendS7ClassData3.barrelID = Encoding.UTF8.GetBytes(GlobalData.Model.RFIDModel.CheckRfidBarrelNum);
                    // 写入PLC最终状态
                    S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData2, 105, 468);
                    S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData3, 105, 470);
                    LogAdd.textLogAdd($"桶号：{GlobalData.Model.RFIDModel.CheckRfidBarrelNum}，5次重试均失败，错误信息：{errorMessage}");
                }
            }
            GlobalData.Model.RFIDModel.SendS7ClassData2.ok = true;
            string a = "ZG23F00888";
            GlobalData.Model.RFIDModel.SendS7ClassData3.barrelID = Encoding.UTF8.GetBytes(a);
            S7Client.WriteClass(GlobalData.Model.RFIDModel.SendS7ClassData3, 105, 1594);
            //S7Client.WriteString(a, 15, 105, 1594);
            S7Client.writebits(true);
            // 触发状态记录
            GlobalData.Model.RFIDModel.checkRFIDTrigger = GlobalData.Model.RFIDModel.CheckRFIDRequest;
        }

    }

}

