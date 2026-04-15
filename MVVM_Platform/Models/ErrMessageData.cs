using Platform.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class ErrMessageData
    {
        public DateTime StartTime { get; set; }//开始时间
        public DateTime EndTime { get; set; }//结束时间
        public long TotoalSeconds { get; set; } //总共使用的时间，忽略毫秒尾数
        public EnumErrorStopType EnumErrorStopType { get; set; }//错误类型
        public EnumStateProcessType StateProcessType { get; set; } //统计结束是不是正常结束的，有开始有结束
        public string Note { get; set; } //记录的备注信息
        public long DataId { get; set; } //当前数据记录在数据库中的数据ID索引

        public int SocketId { get; set; }   //错误报警的夹具id
        public bool IsCheck { get; set; } = false;//是否检测完成
    }
}
