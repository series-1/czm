using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels.SQL
{
    internal class SqlServerClient
    {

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
                    DbType = DbType.MySql,
                    IsAutoCloseConnection = true
                });
                //先把dataBase返回回去，在后面连上后可以自动重连使用
                result = dataBase;
            }
            catch (Exception ex)
            {
                logger.Warn(ex, "创建数据库实例失败");
            }
            return result;
        }
    }
}
