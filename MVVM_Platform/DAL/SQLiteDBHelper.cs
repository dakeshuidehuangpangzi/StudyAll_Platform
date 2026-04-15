using IDAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{


    public class SQLiteDBHelper:Database
    {
        SQLiteConnection conn = null;
        SQLiteCommand comm = null;
        SQLiteDataAdapter adapter = null;
        SQLiteTransaction trans = null;

        /// <summary>
        /// 释放所有数据库操作对象 
        /// </summary>
        private void Dispose()
        {
            if (trans != null)
            {
                trans.Rollback();
                trans.Dispose();
                trans = null;
            }
            if (adapter != null)
            {
                adapter.Dispose();
                adapter = null;
            }
            if (comm != null)
            {
                comm.Dispose();
                comm = null;
            }
            if (conn != null)
            {
                conn.Close();
                conn.Dispose();
                conn = null;
            }
        }

        public SQLiteDBHelper(string con)
        {
            ConStr = ConfigurationManager.ConnectionStrings[con].ConnectionString;
            
        }

        /// <summary>
        /// 创建数据连接对象
        /// </summary>
        /// <returns></returns>
        private bool Connection()
        {
            try
            {
                if (conn == null)
                    conn = new SQLiteConnection(ConStr);//SQLiteConnection("里面要连接的数据库"):

                conn.Open();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public DataTable GetFileList()
        {
            // 操作数据库
            if (this.Connection())
            {
                try
                {
                    string sql = "select file_name,file_md5,file_len from file_version";
                    adapter = new SQLiteDataAdapter(sql, conn);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable); //填入数据

                    return dataTable;//.AsEnumerable().Select(d => new string[] { d.Field<string>("file_name"), d.Field<string>("file_md5") }).ToList();
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    this.Dispose();
                }
            }

            return null;
        }


        public override  int Update(string sql)
        {
            try
            {
                if (!this.Connection()) throw new Exception("创建本地缓存连接出现异常");

                comm = new SQLiteCommand(sql, conn);
                int count = comm.ExecuteNonQuery();// 先做更新，返回结果表示影响行数
                return count;
            }
            catch
            {
                return 0;
            }
            finally
            {
                this.Dispose();
            }
        }

        public DataTable GetAllUser()
        {
            // 操作数据库
            if (this.Connection())
            {
                try
                {
                    string sql = "select Id,UserName, UserType,PassWord,PhoneNumber,Department,Photo from Users";
                    adapter = new SQLiteDataAdapter(sql, conn);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable); //填入数据

                    return dataTable;//.AsEnumerable().Select(d => new string[] { d.Field<string>("file_name"), d.Field<string>("file_md5") }).ToList();
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    this.Dispose();
                }
            }

            return null;
        }


        
        public bool UpdateFileInfo(string fileName, string fileMd5, int fileLen)
        {
            try
            {
                if (!this.Connection()) throw new Exception("创建本地缓存连接出现异常");

                string sql = $"update file_version set file_md5 = '{fileMd5}',file_len={fileLen} where file_name='{fileName}'";
                comm = new SQLiteCommand(sql, conn);
                int count = comm.ExecuteNonQuery();// 先做更新，返回结果表示影响行数
                if (count == 0)
                {
                    // 如果没有修改，只能做新增
                    comm.CommandText = $"insert into file_version(file_name,file_md5,file_len) values('{fileName}','{fileMd5}',{fileLen})";
                    count = comm.ExecuteNonQuery();
                    if (count == 0)
                        return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                this.Dispose();
            }
        }
        public DataTable GetData(string sql)
        {
            try
            {
                this.Connection();
                adapter = new SQLiteDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                this.Dispose();
            }
        }
        public DataTable GetBatteryGroup()
        {
            return GetData("select * from b_group");
        }
        public DataTable GetNormalSettings()
        {
            return GetData("select * from normal_settings");
        }

        //public int SaveValues(List<ValueEntity> ves)
        //{
        //    //创建语句
        //    string sql = "insert into \"main\".\"values\"(value_name,value) values(\"{0}\",\"{1}\")";
        //    //创建连接
        //    this.Connection();
        //    trans = conn.BeginTransaction();//开启事务
        //    int count = 0;
        //    for (int i = 0; i < ves.Count; i++)
        //    {
        //        comm = new SQLiteCommand(string.Format(sql, ves[i].Name, ves[i].Value), conn);
        //        count += comm.ExecuteNonQuery();
        //    }
        //    if (count == ves.Count)
        //    {
        //        trans.Commit();//开始执行事务
        //    }
        //    else
        //    {
        //        trans.Rollback();//回滚事务
        //    }
        //    return count;
        //}

        //public int SaveSettings(List<SettingsEntity> ses)
        //{
        //    try
        //    {
        //        string sql = "update normal_settings set p_value_1='{0}',p_value_2='{1}',p_value_3='{2}',p_value_4='{3}' where id = {4}";
        //        this.Connection();//连接
        //        trans = conn.BeginTransaction();//开启事务
        //        int count = 0;
        //        for (int i = 0; i < ses.Count; i++)
        //        {
        //            comm = new SQLiteCommand(string.Format(sql, ses[i].PValue1, ses[i].PValue2, ses[i].PValue3, ses[i].PValue4, ses[i].id), conn);
        //            count += comm.ExecuteNonQuery();
        //        }
        //        if (count == ses.Count)
        //        {
        //            trans.Commit();
        //        }
        //        else
        //        {
        //            trans.Rollback();
        //            count = 0;
        //        }
        //        return count;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    finally { this.Dispose(); }

        //}

        //public int SaveAlarm(AlarmEntity ae)
        //{
        //    try
        //    {
        //        string sql = "insert into alarms(title,desc,date,a_type,name,status) " +
        //            "values(\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\")";
        //        this.Connection();
        //        comm = new SQLiteCommand(string.Format(sql, ae.Title, ae.Description, ae.Date, ae.AlarmType, ae.Name, 0), conn);
        //        int count = comm.ExecuteNonQuery();

        //        return count;
        //    }
        //    catch (Exception ex) { throw ex; }
        //    finally { this.Dispose(); }
        //}

        public DataTable GetAlarmsUnchecked()
        {
            string sql = "select * from alarms where status = 0";
            return GetData(sql);
        }

        public DataTable GetAlarms(DateTime start, DateTime end)
        {
            string sql = $"select * from alarms where datetime(date) between " +
                $"datetime('{start.ToString("yyyy-MM-dd HH:mm:ss")}') and datetime('{end.ToString("yyyy-MM-dd HH:mm:ss")}')";

            return GetData(sql);
        }

        public int ChangeStatus(string id)
        {
            try
            {
                string sql = $"update alarms set status=1 where id={id}";
                this.Connection();

                comm = new SQLiteCommand(sql, conn);
                int count = comm.ExecuteNonQuery();

                return count;
            }
            catch (Exception ex) { throw ex; }
            finally { this.Dispose(); }
        }

      
    }
}
