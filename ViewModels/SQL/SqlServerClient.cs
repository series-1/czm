using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
namespace ViewModels.SQL
{
    internal class SqlServerClient
    {


        //数据库相关变量
        private static string sqlServerHostIP = "localhost";
        private static int sqlServerHostPort = 1433;
        private static string sqlServerUserName = "sa";
        private static string sqlServerPassword = "123456";
        private static string sqlServerDbName = "ZhongHua";
        private SqlSugarClient dataBase;
        /// <summary>
        /// 静态的创建数据库对象，此时不会连接数据库
        /// </summary>
        /// <param name="dBName">数据库名</param>
        /// <param name="hostIP">数据库服务IP</param>
        /// <param name="hostPort">数据库服务端口</param>
        /// <param name="user">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>SqlSugar对象</returns>
        private SqlSugarClient SqlSugarClient(string dBName, string hostIP, int hostPort, string user, string password)
        {
            SqlSugarClient result = null;
            try
            {
                SqlSugarClient dataBase = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = $"Server={hostIP};Port={hostPort};Database={dBName};User Id={user};Password={password}; pooling=true;minpoolsize=5;maxpoolsize=300;ConnectionTimeout=5",
                    DbType = DbType.SqlServer,
                    IsAutoCloseConnection = true
                });
                //先把dataBase返回回去，在后面连上后可以自动重连使用
                result = dataBase;
            }
            catch (Exception ex)
            {
                Console.WriteLine("创建数据库实例失败"+ex.Message );
            }
            return result;
        }

        public SqlServerClient()
        {
            dataBase = SqlSugarClient(sqlServerDbName, sqlServerHostIP, sqlServerHostPort, sqlServerUserName, sqlServerPassword);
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
                var updateable = dataBase.Updateable(dataToUpdate).Where(p => p.BarrelID == barrelID);
                // 更新dataToUpdate值不为 null 的属性
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的上线数据。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录，或已有完整数据。");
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
                var updateable = dataBase.Updateable(dataToUpdate).Where(p => p.BarrelID == barrelID);
                // 更新dataToUpdate值不为 null 的属性
                int affectedRows = updateable.ExecuteCommand();

                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的压残数据。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录，或已有完整数据。");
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
                var updateable = dataBase.Updateable(dataToUpdate).Where(p => p.BarrelID == barrelID);
                int affectedRows = updateable.ExecuteCommand();       
                if (affectedRows > 0)
                {
                    Console.WriteLine($"成功更新桶号为 '{barrelID}' 的润洗数据。");
                    return true;
                }
                else
                {
                    Console.WriteLine($"警告：未找到桶号为 '{barrelID}' 的记录，或已有完整数据。");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"更新桶号为 '{barrelID}' 的数据时发生异常: {ex.Message}");
                return false;
            }
        }

    }
}
