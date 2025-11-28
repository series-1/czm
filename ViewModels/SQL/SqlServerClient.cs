using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
using ViewModels.Account;
using ViewModels.Log;
namespace ViewModels.SQL
{
    internal class SqlServerClient
    {


        //数据库相关变量
        private static string sqlServerHostIP = "localhost";
        private static string sqlServerUserName = "sa";
        private static string sqlServerPassword = "123456";
        private static string sqlServerDbName = "ZhongHua";
        private SqlSugarClient dataBase;
        LogAdd add = new LogAdd();
        /// <summary>
        /// 静态的创建数据库对象，此时不会连接数据库
        /// </summary>
        /// <param name="dBName">数据库名</param>
        /// <param name="hostIP">数据库服务IP</param>
        /// <param name="hostPort">数据库服务端口</param>
        /// <param name="user">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>SqlSugar对象</returns>
        private SqlSugarClient SqlSugarClient(string dBName, string hostIP, string user, string password)
        {
            SqlSugarClient result = null;
            try
            {
                SqlSugarClient dataBase = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = $"Server={hostIP};Database={dBName};User Id={user};Password={password}; pooling=true;",
                    DbType = DbType.SqlServer,
                    IsAutoCloseConnection = true
                });
                //先把dataBase返回回去，在后面连上后可以自动重连使用
                result = dataBase;
            }
            catch (Exception ex)
            {
                add.textLogAdd("创建数据库实例失败"+ex.Message);
                //Console.WriteLine("创建数据库实例失败"+ex.Message );
            }
            return result;
        }

        public SqlServerClient()
        {
            dataBase = SqlSugarClient(sqlServerDbName, sqlServerHostIP, sqlServerUserName, sqlServerPassword);
            try
            {
                // 设置命令超时
                dataBase.Ado.CommandTimeOut = 10; // 设置命令超时为60秒
                //InitializeDatabaseAsync(); //尝试初始化
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }


        /// <summary>
        /// 根据桶号更新上线的数据
        /// </summary>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool InsertProduceData(ProduceData dataToInsert)
        {
            if (dataToInsert == null)
            {
                Console.WriteLine("错误：传入的数据对象为null。");
                return false;
            }

            // 可以在这里添加对 dataToInsert 内部关键数据的验证
            if (string.IsNullOrEmpty(dataToInsert.BarrelID))
            {
                Console.WriteLine("错误：桶号(BarrelID)不能为空。");
                return false;
            }

            try
            {
                // 使用 Insertable 直接插入数据
                int affectedRows = dataBase.Insertable(dataToInsert).ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功插入桶号为 '{dataToInsert.BarrelID}' 的新数据。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：插入桶号为 '{dataToInsert.BarrelID}' 的数据时，没有影响任何行。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"插入数据时发生异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新上线的数据
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateFirstDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                Console.WriteLine("错误：桶号不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                Console.WriteLine("错误：传入的数据对象为null。");
                return false;
            }

            try
            {
                var updateable = dataBase.Updateable<ProduceData>().Where(p => p.BarrelID == barrelID);
                bool hasUpdates = false;

                // 手动检查并添加需要更新的字段
                if (dataToUpdate.BarrelLiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.BarrelLiquidWeight == dataToUpdate.BarrelLiquidWeight.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.LiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.LiquidWeight == dataToUpdate.LiquidWeight.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.OnlineTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.OnlineTime == dataToUpdate.OnlineTime.Value);
                    hasUpdates = true;
                }

                if (!hasUpdates)
                {
                    Console.WriteLine("警告：没有需要更新的字段。");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的数据。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录，或字段值未改变。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新桶号为 '{barrelID}' 的数据时发生异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新压残数据
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdatePressDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                Console.WriteLine("错误：桶号不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                Console.WriteLine("错误：传入的数据对象为null。");
                return false;
            }

            try
            {
                // 查出 barrelID 相同且 ID 最大的那条记录
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                // 初始化更新ID等于我们找到的那条记录的
                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                // 手动检查并添加需要更新的字段
                if (dataToUpdate.PressOutStation>0)
                {
                    updateable = updateable.SetColumns(p => p.PressOutStation == dataToUpdate.PressOutStation);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressBeforePush.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.PressBeforePush == dataToUpdate.PressBeforePush.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressOutTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.PressOutTime == dataToUpdate.PressOutTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressAfterPush.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.PressAfterPush == dataToUpdate.PressAfterPush.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressFaultCode>0)
                {
                    updateable = updateable.SetColumns(p => p.PressFaultCode == dataToUpdate.PressFaultCode);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressUpdateTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.PressUpdateTime == dataToUpdate.PressUpdateTime.Value);
                    hasUpdates = true;
                }
                // 如果没有任何需要更新的字段，则直接返回
                if (!hasUpdates)
                {
                    Console.WriteLine("警告：传入的数据对象中没有需要更新的字段。");
                    return false;
                }

                // 执行更新命令
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的最新数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：更新失败，可能没有字段被修改。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新数据时发生异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新C106段的数据（只更新ID最大的最新记录）
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateC106DataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                // 使用日志记录错误
                add.textLogAdd("错误：UpdateC106DataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                // 使用日志记录错误
                add.textLogAdd("错误：UpdateC106DataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                // 1. 首先，查询出 barrelID 相同的记录中，ID 最大的那条（最新的记录）
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                // 2. 初始化更新操作，条件是 ID 等于我们找到的那条记录的 ID
                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                // 3. 手动检查并添加需要更新的字段
                if (dataToUpdate.BarrelLiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.BarrelLiquidWeight == dataToUpdate.BarrelLiquidWeight.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.LiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.LiquidWeight == dataToUpdate.LiquidWeight.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.OnlineTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.OnlineTime == dataToUpdate.OnlineTime.Value);
                    hasUpdates = true;
                }

                // 4. 如果没有任何需要更新的字段，则直接返回
                if (!hasUpdates)
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                // 5. 执行更新命令
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    // 使用日志记录成功信息
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的C106段数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，更新失败，可能没有字段被修改。桶号: {barrelID}, 记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                // 使用日志记录异常
                add.textLogAdd($"UpdateC106DataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新润洗数据
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateRinseDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                Console.WriteLine("错误：桶号不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                Console.WriteLine("错误：传入的数据对象为null。");
                return false;
            }

            try
            {
                // 1. 首先，查询出 barrelID 相同的记录中，ID 最大的那条
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录，无法更新润洗数据。");
                    return false;
                }

                // 2. 初始化更新操作，条件是 ID 等于我们找到的那条记录的 ID
                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                // 3. 手动检查并添加需要更新的字段
                if (dataToUpdate.WashStationNum > 0)
                {
                    updateable = updateable.SetColumns(p => p.WashStationNum == dataToUpdate.WashStationNum);
                    hasUpdates = true;
                }
                if (dataToUpdate.SolventType > 0)
                {
                    updateable = updateable.SetColumns(p => p.SolventType == dataToUpdate.SolventType);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressBeforeRinse.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.PressBeforeRinse == dataToUpdate.PressBeforeRinse.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushFillTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.FlushFillTime == dataToUpdate.FlushFillTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushMainPipeDown.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.FlushMainPipeDown == dataToUpdate.FlushMainPipeDown.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushFillFlow > 0)
                {
                    updateable = updateable.SetColumns(p => p.FlushFillFlow == dataToUpdate.FlushFillFlow);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushPressInTime>0)
                {
                    updateable = updateable.SetColumns(p => p.FlushPressInTime == dataToUpdate.FlushPressInTime);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushPress.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.FlushPress == dataToUpdate.FlushPress.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushDischargeTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.FlushDischargeTime == dataToUpdate.FlushDischargeTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.FlushTimes.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.FlushTimes == dataToUpdate.FlushTimes.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayFillTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayFillTime == dataToUpdate.SprayFillTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayMainPipeDown.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayMainPipeDown == dataToUpdate.SprayMainPipeDown.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayFillFlow.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayFillFlow == dataToUpdate.SprayFillFlow.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayColor.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayColor == dataToUpdate.SprayColor.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayPressInTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayPressInTime == dataToUpdate.SprayPressInTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayPress.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayPress == dataToUpdate.SprayPress.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayDischargeTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayDischargeTime == dataToUpdate.SprayDischargeTime.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.SprayTimes.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.SprayTimes == dataToUpdate.SprayTimes.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.PressEnd > 0)
                {
                    updateable = updateable.SetColumns(p => p.PressEnd == dataToUpdate.PressEnd);
                    hasUpdates = true;
                }
                if (dataToUpdate.RinseProcessTime> 0)
                {
                    updateable = updateable.SetColumns(p => p.RinseProcessTime == dataToUpdate.RinseProcessTime);
                    hasUpdates = true;
                }
                if (dataToUpdate.RinseFaultCode > 0)
                {
                    updateable = updateable.SetColumns(p => p.RinseFaultCode == dataToUpdate.RinseFaultCode);
                    hasUpdates = true;
                }
                if (dataToUpdate.RinseUpdateTime.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.RinseUpdateTime == dataToUpdate.RinseUpdateTime.Value);
                    hasUpdates = true;
                }

                // 如果没有任何需要更新的字段，则直接返回
                if (!hasUpdates)
                {
                    Console.WriteLine($"警告：传入的数据对象中没有需要更新的润洗字段。");
                    return false;
                }

                // 执行更新命令
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的最新润洗数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：更新桶号为 '{barrelID}' 的润洗数据失败，可能没有字段被修改。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新桶号为 '{barrelID}' 的润洗数据时发生异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新C302段的数据（只更新ID最大的最新记录）
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateC302DataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                // 使用日志记录错误
                add.textLogAdd("错误：UpdateC302DataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                // 使用日志记录错误
                add.textLogAdd("错误：UpdateC302DataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                // 1. 首先，查询出 barrelID 相同的记录中，ID 最大的那条（最新的记录）
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                // 2. 初始化更新操作，条件是 ID 等于我们找到的那条记录的 ID
                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                // 3. 手动检查并添加需要更新的字段
                if (dataToUpdate.BarrelLiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.BarrelLiquidWeight == dataToUpdate.BarrelLiquidWeight.Value);
                    hasUpdates = true;
                }
                if (dataToUpdate.LiquidWeight.HasValue)
                {
                    updateable = updateable.SetColumns(p => p.LiquidWeight == dataToUpdate.LiquidWeight.Value);
                    hasUpdates = true;
                }

                // 4. 如果没有任何需要更新的字段，则直接返回
                if (!hasUpdates)
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC302DataByBarrelID 方法中，没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                // 5. 执行更新命令
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    // 使用日志记录成功信息
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的C106段数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    // 使用日志记录警告
                    add.textLogAdd($"警告：UpdateC302DataByBarrelID 方法中，更新失败，可能没有字段被修改。桶号: {barrelID}, 记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                // 使用日志记录异常
                add.textLogAdd($"UpdateC302DataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
                return false;
            }
        }
    }
}
