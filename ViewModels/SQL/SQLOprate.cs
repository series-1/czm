using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

using System.IO;
using System.Runtime.InteropServices;
using ViewModels.Log;
using System.Windows;
using ViewModels.Base;

namespace ViewModels.SQL
{
    public class SQLOprate
    {
        //数据库连接字符串声明
        //public static string SQL_connectStr = "server=SINOMACH\\DEMO;database=ZhongHua; uid=sa;pwd=123456";

        //数据库连接声明
        public static SqlConnection dbConnection;
        public LogAdd add = new LogAdd();
        #region
        /// <summary>
        /// 连接数据库
        /// </summary>
        public void OpenConnection()
        {
            string SQL_connectStr;
            string baesePath = AppDomain.CurrentDomain.BaseDirectory;

            string path = string.Format(@"{0}{1}.INI", baesePath, "Confi");

            //声明INI文件类路径
            IniFiles ini = new IniFiles(path);//@使转义字符\有效
            
            if (ini.ExistINIFile())
            {
                //读取数据库登陆信息
                string server = ini.IniReadValue("LoginInfo", "server");
                string database = ini.IniReadValue("LoginInfo", "database");
                string uid = ini.IniReadValue("LoginInfo", "uid");
                string pwd = ini.IniReadValue("LoginInfo", "pwd");
                SQL_connectStr = string.Format("server={0};database={1}; uid={2};pwd={3}", server, database, uid, pwd);
            }
            else
            {
                string msg = string.Format("{0}路径下的文件未找到 ", path);
                throw new FileNotFoundException(msg);
            }


            
            if (dbConnection == null)
            {
                dbConnection = new SqlConnection(SQL_connectStr);

            }
            else
            {

            }

            if (dbConnection.State == ConnectionState.Closed)
            {
                try
                {
                    dbConnection.Open();

                }
                catch (Exception ex)
                {

                    //写入日志

                    add.textLogAdd("数据库执行异常:" + ex.Message + SQL_connectStr);
                    MessageBox.Show("数据库执行异常:" + ex.Message + SQL_connectStr);

                }
                finally
                {
                    dbConnection.Close();

                }

            }

        }
        #endregion
        /// <summary>
        /// 执行SQL语句，增删改
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>执行条数</returns>
        public int OperateDate(string sql)
        {
            try
            {
                dbConnection.Open();
                SqlCommand cmd = new SqlCommand(sql, dbConnection);
                int j = Convert.ToInt16(cmd.ExecuteNonQuery());
                dbConnection.Close();
                return j;
            }
            catch (Exception ex)
            {

                LogAdd add = new LogAdd();
                add.textLogAdd("数据库执行异常:" + ex.Message);
                return 0;
            }
            finally
            {
                dbConnection.Close();
            }
        }
        /// <summary>
        /// 查询数据，返回数据表
        /// </summary>
        /// <param name="sql"></param>
        /// <returns>数据表</returns>
        public DataTable GetTable(string sql)
        {
            try
            {
                dbConnection.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, dbConnection);
                DataTable ds = new DataTable();
                da.Fill(ds);
                dbConnection.Close();
                return ds;
            }
            catch (Exception ex)
            {
                DataTable ds = new DataTable();
                dbConnection.Close();
                //写入日志
                LogAdd add = new LogAdd();
                add.textLogAdd("数据库执行异常:" + ex.Message);
                return ds;
            }
            finally
            {
                
            }
        }

    }
}
