using IDAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Database : IDatabase
    {
        public string ConStr;
        public Database(string con)
        {
            ConStr = con;
        }
        public Database()
        {
        }
        public virtual DbDataReader ExecuteReader(string sql)
        {
            throw new NotImplementedException();
        }

        public virtual DataSet GetDataSet(string sql)
        {
            throw new NotImplementedException();
        }

        public virtual object GetSingleResult(string SQLString)
        {
            throw new NotImplementedException();
        }

        public virtual object GetSingleResult(string SQLString, params DbParameter[] cmdParms)
        {
            throw new NotImplementedException();
        }

        public virtual int Update(string sql)
        {
            SqlConnection DBConnection = new SqlConnection(ConStr);
            SqlCommand cmd = new SqlCommand(sql, DBConnection);
            try
            {
                DBConnection.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DBConnection.Close();
            }
        }

        public virtual int Update(string sql, DbParameter[] param)
        {
            throw new NotImplementedException();
        }

        public virtual bool UpdateByTran(IEnumerable sqlList)
        {
            throw new NotImplementedException();
        }
    }
}
