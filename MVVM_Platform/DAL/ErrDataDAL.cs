using IDAL;
using Microsoft.VisualBasic;
using Models;
using Platform.Extensions;
using Platform.Extensions.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace DAL
{
    public class ErrDataDAL : IErrDataDAL
    {
        SQLiteDBHelper DBHelper;
        ILogger log;
        public ErrDataDAL(SQLiteDBHelper DB,ILogger logger) 
        {
            DBHelper = DB;
        }

        public string GetTotalDataCountInTable()
        {
            string strSql = "SELECT count (*)  as Count1 from ErrorData";
            try
            {
                DataTable dt = DBHelper.GetData(strSql);
               int number=  Convert.ToInt32(dt.Rows[0]["Count1"].ToString());
                return string.Format("数据库总共有[{0}]条数据", "The database has [{0}] data altogether", number);
            }
            catch (Exception exp)
            {
                //ShowErrorInfoDialog("运行错误", "数据库查询错误", "异常：\n" + exp.Message);
            }
            return string.Format("数据库总共有[{0}]条数据", "The database has [{0}] data altogether", "0");
        }


        public void AddDataErr(ErrMessageData data)
        {
            try
            {
                string strSql =
                    string.Format("Insert into ErrorData(ErrorType,StartTime,StateStatus,SocketId) values({0},#{1}#, {2},{3})",
                        (int)data.EnumErrorStopType, data.StartTime.ToString(), (int)data.StateProcessType, data.SocketId);
                int da = DBHelper.Update(strSql);
            }
            catch (Exception ex)
            {
                log.LogError($"{ex.Message}",nameof(ErrDataDAL)
                    );
            }
            
        }

        public void UpDataErr(ErrMessageData data)
        {
            string strSql =
                    string.Format(
                        "Update ErrorData set EndTime=#{0}#,TotoalSeconds={1},StateStatus={2},NoteMsg=\"{3}\",SocketId={5} where DataId={4}",
                       data. EndTime.ToString(), (long)(data.EndTime - data.StartTime).TotalSeconds,
                        (int)data.StateProcessType, data.Note, data.DataId, data.SocketId);
            int da = DBHelper.Update(strSql);
        }
    }
}
