using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Account;
using ViewModels.Log;

namespace ViewModels.SQL
{
    internal class SqlServerClient
    {
        // 数据库相关变量
        private static string sqlServerHostIP = ".\\TEW_SQLEXPRESS";
        private static string sqlServerUserName = "sa";
        private static string sqlServerPassword = "123456";
        private static string sqlServerDbName = "ZhongHua";
        private SqlSugarClient dataBase;
        private LogAdd add = new LogAdd(); // 将 LogAdd 声明为类的私有字段

        /// <summary>
        /// 静态的创建数据库对象，此时不会连接数据库
        /// </summary>
        /// <param name="dBName">数据库名</param>
        /// <param name="hostIP">数据库服务IP</param>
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
                result = dataBase;
            }
            catch (Exception ex)
            {
                add.textLogAdd("创建数据库实例失败: " + ex.Message);
            }
            return result;
        }

        public SqlServerClient()
        {
            // 在构造函数中初始化 LogAdd 对象
            add = new LogAdd();
            try
            {
                dataBase = SqlSugarClient(sqlServerDbName, sqlServerHostIP, sqlServerUserName, sqlServerPassword);

                // 设置命令超时
                if (dataBase != null)
                {
                    dataBase.Ado.CommandTimeOut = 10; // 设置命令超时为10秒
                }
                else
                {
                    add.textLogAdd("数据库连接对象初始化失败，dataBase 为 null。");
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd("SqlServerClient 构造函数执行异常: " + ex.Message);
            }
        }

        /// <summary>
        /// 插入一条新的生产数据记录
        /// </summary>
        /// <param name="dataToInsert">要插入的数据对象</param>
        /// <returns>是否插入成功</returns>
        public bool InsertProduceData(ProduceData dataToInsert)
        {
            if (dataToInsert == null)
            {
                add.textLogAdd("错误：InsertProduceData 方法中传入的数据对象为 null。");
                return false;
            }

            if (string.IsNullOrEmpty(dataToInsert.BarrelID))
            {
                add.textLogAdd("错误：InsertProduceData 方法中桶号(BarrelID)不能为空。");
                return false;
            }

            try
            {
                int affectedRows = dataBase.Insertable(dataToInsert).ExecuteCommand();

                if (affectedRows > 0)
                {
                    add.textLogAdd($"成功插入桶号为 '{dataToInsert.BarrelID}' 的新数据。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：插入桶号为 '{dataToInsert.BarrelID}' 的数据时，没有影响任何行。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"InsertProduceData 方法执行异常: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新上线的数据（更新所有匹配桶号的记录）
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateFirstDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                add.textLogAdd("错误：UpdateFirstDataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                add.textLogAdd("错误：UpdateFirstDataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                var updateable = dataBase.Updateable<ProduceData>().Where(p => p.BarrelID == barrelID);
                bool hasUpdates = false;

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
                    add.textLogAdd($"警告：UpdateFirstDataByBarrelID 方法中，没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的数据。共影响 {affectedRows} 行。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：UpdateFirstDataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录，或字段值未改变。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"UpdateFirstDataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新压残数据（只更新ID最大的最新记录）
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdatePressDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                add.textLogAdd("错误：UpdatePressDataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                add.textLogAdd("错误：UpdatePressDataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    add.textLogAdd($"警告：UpdatePressDataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                if (dataToUpdate.PressOutStation > 0) { updateable = updateable.SetColumns(p => p.PressOutStation == dataToUpdate.PressOutStation); hasUpdates = true; }
                if (dataToUpdate.PressBeforePush.HasValue) { updateable = updateable.SetColumns(p => p.PressBeforePush == dataToUpdate.PressBeforePush.Value); hasUpdates = true; }
                if (dataToUpdate.PressOutTime.HasValue) { updateable = updateable.SetColumns(p => p.PressOutTime == dataToUpdate.PressOutTime.Value); hasUpdates = true; }
                if (dataToUpdate.PressAfterPush.HasValue) { updateable = updateable.SetColumns(p => p.PressAfterPush == dataToUpdate.PressAfterPush.Value); hasUpdates = true; }
                if (dataToUpdate.PressFaultCode > 0) { updateable = updateable.SetColumns(p => p.PressFaultCode == dataToUpdate.PressFaultCode); hasUpdates = true; }
                if (dataToUpdate.PressUpdateTime.HasValue) { updateable = updateable.SetColumns(p => p.PressUpdateTime == dataToUpdate.PressUpdateTime.Value); hasUpdates = true; }

                if (!hasUpdates)
                {
                    add.textLogAdd($"警告：UpdatePressDataByBarrelID 方法中，传入的数据对象中没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的最新压残数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：UpdatePressDataByBarrelID 方法中，更新失败，可能没有字段被修改。桶号: {barrelID}, 记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"UpdatePressDataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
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
                add.textLogAdd("错误：UpdateC106DataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                add.textLogAdd("错误：UpdateC106DataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                if (dataToUpdate.BarrelLiquidWeightAfterPress!=0) { updateable = updateable.SetColumns(p => p.BarrelLiquidWeightAfterPress == dataToUpdate.BarrelLiquidWeightAfterPress); hasUpdates = true; }
                if (dataToUpdate.LiquidWeightAfterPress != 0) { updateable = updateable.SetColumns(p => p.LiquidWeightAfterPress == dataToUpdate.LiquidWeightAfterPress); hasUpdates = true; }
                if (dataToUpdate.OnlineTime.HasValue) { updateable = updateable.SetColumns(p => p.OnlineTime == dataToUpdate.OnlineTime.Value); hasUpdates = true; }
                if (dataToUpdate.AfterPressFaultCode!=0) { updateable = updateable.SetColumns(p => p.AfterPressFaultCode == dataToUpdate.AfterPressFaultCode); hasUpdates = true; }
                if (dataToUpdate.UpdateStateAfterPress != 0) { updateable = updateable.SetColumns(p => p.UpdateStateAfterPress == dataToUpdate.UpdateStateAfterPress); hasUpdates = true; }
                if (dataToUpdate.UpdateTimeAfterPress.HasValue) { updateable = updateable.SetColumns(p => p.UpdateTimeAfterPress == dataToUpdate.UpdateTimeAfterPress); hasUpdates = true; }

                if (!hasUpdates)
                {
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的C106段数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：UpdateC106DataByBarrelID 方法中，更新失败，可能没有字段被修改。桶号: {barrelID}, 记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"UpdateC106DataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 根据桶号更新润洗数据（只更新ID最大的最新记录）
        /// </summary>
        /// <param name="barrelID">要更新记录的桶号</param>
        /// <param name="dataToUpdate">包含要更新字段的对象（只填充需要更新的字段）</param>
        /// <returns>是否更新成功</returns>
        public bool UpdateRinseDataByBarrelID(string barrelID, ProduceData dataToUpdate)
        {
            if (string.IsNullOrEmpty(barrelID))
            {
                add.textLogAdd("错误：UpdateRinseDataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                add.textLogAdd("错误：UpdateRinseDataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    add.textLogAdd($"警告：UpdateRinseDataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录，无法更新润洗数据。");
                    return false;
                }

                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                if (dataToUpdate.WashStationNum > 0) { updateable = updateable.SetColumns(p => p.WashStationNum == dataToUpdate.WashStationNum); hasUpdates = true; }
                if (dataToUpdate.SolventType > 0) { updateable = updateable.SetColumns(p => p.SolventType == dataToUpdate.SolventType); hasUpdates = true; }
                if (dataToUpdate.PressBeforeRinse.HasValue) { updateable = updateable.SetColumns(p => p.PressBeforeRinse == dataToUpdate.PressBeforeRinse.Value); hasUpdates = true; }
                if (dataToUpdate.FlushFillTime.HasValue) { updateable = updateable.SetColumns(p => p.FlushFillTime == dataToUpdate.FlushFillTime.Value); hasUpdates = true; }
                if (dataToUpdate.FlushMainPipeDown.HasValue) { updateable = updateable.SetColumns(p => p.FlushMainPipeDown == dataToUpdate.FlushMainPipeDown.Value); hasUpdates = true; }
                if (dataToUpdate.FlushFillFlow > 0) { updateable = updateable.SetColumns(p => p.FlushFillFlow == dataToUpdate.FlushFillFlow); hasUpdates = true; }
                if (dataToUpdate.FlushPressInTime > 0) { updateable = updateable.SetColumns(p => p.FlushPressInTime == dataToUpdate.FlushPressInTime); hasUpdates = true; }
                if (dataToUpdate.FlushPress.HasValue) { updateable = updateable.SetColumns(p => p.FlushPress == dataToUpdate.FlushPress.Value); hasUpdates = true; }
                if (dataToUpdate.FlushDischargeTime.HasValue) { updateable = updateable.SetColumns(p => p.FlushDischargeTime == dataToUpdate.FlushDischargeTime.Value); hasUpdates = true; }
                if (dataToUpdate.FlushTimes.HasValue) { updateable = updateable.SetColumns(p => p.FlushTimes == dataToUpdate.FlushTimes.Value); hasUpdates = true; }
                if (dataToUpdate.SprayFillTime.HasValue) { updateable = updateable.SetColumns(p => p.SprayFillTime == dataToUpdate.SprayFillTime.Value); hasUpdates = true; }
                if (dataToUpdate.SprayMainPipeDown.HasValue) { updateable = updateable.SetColumns(p => p.SprayMainPipeDown == dataToUpdate.SprayMainPipeDown.Value); hasUpdates = true; }
                if (dataToUpdate.SprayFillFlow.HasValue) { updateable = updateable.SetColumns(p => p.SprayFillFlow == dataToUpdate.SprayFillFlow.Value); hasUpdates = true; }
                if (dataToUpdate.SprayColor.HasValue) { updateable = updateable.SetColumns(p => p.SprayColor == dataToUpdate.SprayColor.Value); hasUpdates = true; }
                if (dataToUpdate.SprayPressInTime.HasValue) { updateable = updateable.SetColumns(p => p.SprayPressInTime == dataToUpdate.SprayPressInTime.Value); hasUpdates = true; }
                if (dataToUpdate.SprayPress.HasValue) { updateable = updateable.SetColumns(p => p.SprayPress == dataToUpdate.SprayPress.Value); hasUpdates = true; }
                if (dataToUpdate.SprayDischargeTime.HasValue) { updateable = updateable.SetColumns(p => p.SprayDischargeTime == dataToUpdate.SprayDischargeTime.Value); hasUpdates = true; }
                if (dataToUpdate.SprayTimes.HasValue) { updateable = updateable.SetColumns(p => p.SprayTimes == dataToUpdate.SprayTimes.Value); hasUpdates = true; }
                if (dataToUpdate.PressEnd > 0) { updateable = updateable.SetColumns(p => p.PressEnd == dataToUpdate.PressEnd); hasUpdates = true; }
                if (dataToUpdate.RinseProcessTime > 0) { updateable = updateable.SetColumns(p => p.RinseProcessTime == dataToUpdate.RinseProcessTime); hasUpdates = true; }
                if (dataToUpdate.RinseFaultCode > 0) { updateable = updateable.SetColumns(p => p.RinseFaultCode == dataToUpdate.RinseFaultCode); hasUpdates = true; }
                if (dataToUpdate.RinseUpdateTime.HasValue) { updateable = updateable.SetColumns(p => p.RinseUpdateTime == dataToUpdate.RinseUpdateTime.Value); hasUpdates = true; }

                if (!hasUpdates)
                {
                    add.textLogAdd($"警告：UpdateRinseDataByBarrelID 方法中，传入的数据对象中没有需要更新的润洗字段。桶号: {barrelID}");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的最新润洗数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：UpdateRinseDataByBarrelID 方法中，更新桶号为 '{barrelID}' 的润洗数据失败，可能没有字段被修改。记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"UpdateRinseDataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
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
                add.textLogAdd("错误：UpdateC302DataByBarrelID 方法中桶号(barrelID)不能为空。");
                return false;
            }
            if (dataToUpdate == null)
            {
                add.textLogAdd("错误：UpdateC302DataByBarrelID 方法中传入的数据对象为 null。");
                return false;
            }

            try
            {
                var recordToUpdate = dataBase.Queryable<ProduceData>()
                                            .Where(p => p.BarrelID == barrelID)
                                            .OrderByDescending(p => p.ID)
                                            .First();

                if (recordToUpdate == null)
                {
                    // 修正日志中的方法名
                    add.textLogAdd($"警告：UpdateC302DataByBarrelID 方法中，未找到桶号为 '{barrelID}' 的记录。");
                    return false;
                }

                var updateable = dataBase.Updateable<ProduceData>()
                                         .Where(p => p.ID == recordToUpdate.ID);

                bool hasUpdates = false;

                if (dataToUpdate.BarrelLiquidWeightAfterRinse!=0) { updateable = updateable.SetColumns(p => p.BarrelLiquidWeightAfterRinse == dataToUpdate.BarrelLiquidWeightAfterRinse); hasUpdates = true; }
                if (dataToUpdate.LiquidWeightAfterRinse!=0) { updateable = updateable.SetColumns(p => p.LiquidWeightAfterRinse == dataToUpdate.LiquidWeightAfterRinse); hasUpdates = true; }
                if (dataToUpdate.WeightStatesAfterRinse!=0) { updateable = updateable.SetColumns(p => p.WeightStatesAfterRinse == dataToUpdate.WeightStatesAfterRinse); hasUpdates = true; }
                if (dataToUpdate.AfterRinseUpdateTime.HasValue) { updateable = updateable.SetColumns(p => p.AfterRinseUpdateTime == dataToUpdate.AfterRinseUpdateTime); hasUpdates = true; }

                if (!hasUpdates)
                {
                    add.textLogAdd($"警告：UpdateC302DataByBarrelID 方法中，没有需要更新的字段。桶号: {barrelID}");
                    return false;
                }

                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    // 修正日志中的段号
                    add.textLogAdd($"成功更新桶号为 '{barrelID}' 的C302段数据（ID: {recordToUpdate.ID}）。");
                    return true;
                }
                else
                {
                    add.textLogAdd($"警告：UpdateC302DataByBarrelID 方法中，更新失败，可能没有字段被修改。桶号: {barrelID}, 记录ID: {recordToUpdate.ID}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                add.textLogAdd($"UpdateC302DataByBarrelID 方法执行异常 (桶号: {barrelID}): {ex.Message}");
                return false;
            }
        }


        // 20251130 czq
 
/// <summary>
/// 通用查询方法：通过指定字段值 + 当天24小时时间范围，查询目标字段的值（返回第一条匹配记录）
/// 兼容所有 SqlSugar 版本（4.x/5.x/6.x），无扩展方法依赖
/// </summary>
/// <typeparam name="TEntity">数据库实体类型（对应表）</typeparam>
/// <typeparam name="TCondition">查询条件字段的类型（如：string/int）</typeparam>
/// <typeparam name="TResult">目标查询字段的返回类型（如：decimal/string）</typeparam>
/// <param name="conditionFieldExpr">查询条件字段表达式（如：p => p.BarrelID）</param>
/// <param name="conditionValue">查询条件字段的值（如：具体桶号）</param>
/// <param name="timeFieldExpr">时间筛选字段表达式（如：p => p.AfterRinseUpdateTime）</param>
/// <param name="targetFieldExpr">需要查询的目标字段表达式（如：p => p.LiquidWeightAfterRinse）</param>
/// <returns>目标字段的值（未找到返回对应类型默认值）</returns>
public TResult QueryFieldByConditionAndTodayDate<TEntity, TCondition, TResult>(
    Expression<Func<TEntity, TCondition>> conditionFieldExpr,
    TCondition conditionValue,
    Expression<Func<TEntity, DateTime?>> timeFieldExpr, // 支持可空DateTime（非空可强转）
    Expression<Func<TEntity, TResult>> targetFieldExpr)
    where TEntity : class, new()
    {
        // 1. 参数合法性校验（编译时已校验字段存在，只需校验非空）
        if (conditionFieldExpr == null)
        {
            add.textLogAdd("错误：QueryFieldByConditionAndTodayDate 方法中查询条件字段表达式(conditionFieldExpr)不能为空。");
            return default(TResult);
        }
        if (conditionValue == null || conditionValue.Equals(default(TCondition)))
        {
            add.textLogAdd("错误：QueryFieldByConditionAndTodayDate 方法中查询条件字段值(conditionValue)不能为空。");
            return default(TResult);
        }
        if (timeFieldExpr == null)
        {
            add.textLogAdd("错误：QueryFieldByConditionAndTodayDate 方法中时间筛选字段表达式(timeFieldExpr)不能为空。");
            return default(TResult);
        }
        if (targetFieldExpr == null)
        {
            add.textLogAdd("错误：QueryFieldByConditionAndTodayDate 方法中目标查询字段表达式(targetFieldExpr)不能为空。");
            return default(TResult);
        }

        try
        {
            // 2. 构造当天24小时时间范围（兼容所有时间精度）
            DateTime todayStart = DateTime.Today; // 当天00:00:00
            DateTime todayEnd = todayStart.AddDays(1).AddMilliseconds(-1); // 当天23:59:59.999

            // 3. 构造查询条件（纯表达式树，无扩展方法依赖）
            var query = dataBase.Queryable<TEntity>();

            // 3.1 条件1：字段值匹配（替换 Eq 方法，纯 LINQ 表达式）
            BinaryExpression equalExpr = Expression.Equal(
                conditionFieldExpr.Body,
                Expression.Constant(conditionValue, typeof(TCondition))
            );
            Expression<Func<TEntity, bool>> equalCondition = Expression.Lambda<Func<TEntity, bool>>(
                equalExpr,
                conditionFieldExpr.Parameters[0]
            );
            query = query.Where(equalCondition);

            // 3.2 条件2：时间在当天范围内（处理可空DateTime，无 Invoke 依赖）
            // 解析时间字段的 MemberExpression（如：p.AfterRinseUpdateTime）
            MemberExpression timeMemberExpr = GetMemberExpression(timeFieldExpr.Body);
            if (timeMemberExpr == null)
            {
                add.textLogAdd("错误：QueryFieldByConditionAndTodayDate 方法中时间字段表达式解析失败。");
                return default(TResult);
            }

            // 构造时间条件：timeField != null && timeField >= todayStart && timeField <= todayEnd
            Expression timeHasValueExpr = Expression.NotEqual(
                timeMemberExpr,
                Expression.Constant(null, typeof(DateTime?))
            );
            Expression timeGreaterExpr = Expression.GreaterThanOrEqual(
                Expression.Property(timeMemberExpr, "Value"), // 取可空类型的 Value
                Expression.Constant(todayStart, typeof(DateTime))
            );
            Expression timeLessExpr = Expression.LessThanOrEqual(
                Expression.Property(timeMemberExpr, "Value"),
                Expression.Constant(todayEnd, typeof(DateTime))
            );
            BinaryExpression timeAndExpr = Expression.AndAlso(
                timeHasValueExpr,
                Expression.AndAlso(timeGreaterExpr, timeLessExpr)
            );
            Expression<Func<TEntity, bool>> timeCondition = Expression.Lambda<Func<TEntity, bool>>(
                timeAndExpr,
                timeFieldExpr.Parameters[0]
            );
            query = query.Where(timeCondition);

            // 4. 执行查询（兼容低版本 FirstOrDefault，用 Take(1) 兜底）
            List<TResult> resultList = query.Select(targetFieldExpr).Take(1).ToList();
            TResult targetValue = resultList.Any() ? resultList[0] : default(TResult);

            // 5. 结果处理与日志记录
            bool isDefault = targetValue == null || targetValue.Equals(default(TResult));
            string conditionFieldName = GetExpressionFieldName(conditionFieldExpr);
            string timeFieldName = GetExpressionFieldName(timeFieldExpr);
            string targetFieldName = GetExpressionFieldName(targetFieldExpr);

            if (isDefault)
            {
                add.textLogAdd($"警告：QueryFieldByConditionAndTodayDate 方法中，未找到符合条件的记录。" +
                    $"条件字段: {conditionFieldName}, 条件值: {conditionValue}, " +
                    $"时间字段: {timeFieldName}, 目标字段: {targetFieldName}, " +
                    $"时间范围: {todayStart:yyyy-MM-dd HH:mm:ss} 至 {todayEnd:yyyy-MM-dd HH:mm:ss}");
                return default(TResult);
            }

            // 成功日志
            add.textLogAdd($"成功查询目标字段值。条件字段: {conditionFieldName}, 条件值: {conditionValue}, " +
                $"时间字段: {timeFieldName}, 目标字段: {targetFieldName}, " +
                $"时间范围: {todayStart:yyyy-MM-dd HH:mm:ss} 至 {todayEnd:yyyy-MM-dd HH:mm:ss}, " +
                $"查询结果: {targetValue}");

            return targetValue;
        }
        catch (Exception ex)
        {
            // 异常日志（解析字段名用于排查）
            string conditionFieldName = GetExpressionFieldName(conditionFieldExpr);
            string timeFieldName = GetExpressionFieldName(timeFieldExpr);
            string targetFieldName = GetExpressionFieldName(targetFieldExpr);

            add.textLogAdd($"QueryFieldByConditionAndTodayDate 方法执行异常。条件字段: {conditionFieldName}, " +
                $"条件值: {conditionValue}, 时间字段: {timeFieldName}, 目标字段: {targetFieldName}, " +
                $"异常信息: {ex.Message}");
            return default(TResult);
        }
    }

    #region 辅助方法（表达式树解析）
    /// <summary>
    /// 解析表达式树，获取 MemberExpression（处理可空类型转换）
    /// </summary>
    private MemberExpression GetMemberExpression(Expression expr)
    {
        if (expr is MemberExpression memberExpr)
        {
            return memberExpr;
        }
        // 处理可空类型的转换（如：(DateTime?)p.CreateTime）
        else if (expr is UnaryExpression unaryExpr && unaryExpr.Operand is MemberExpression unaryMemberExpr)
        {
            return unaryMemberExpr;
        }
        return null;
    }

    /// <summary>
    /// 从表达式树中解析字段名（兼容普通字段和可空字段）
    /// </summary>
    private string GetExpressionFieldName<T, TProperty>(Expression<Func<T, TProperty>> expr)
    {
        if (expr == null) return "未知字段";

        MemberExpression memberExpr = GetMemberExpression(expr.Body);
        return memberExpr?.Member.Name ?? "未知字段";
    }
    #endregion

}
}