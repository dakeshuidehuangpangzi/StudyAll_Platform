using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class ResultEntity<T>
    {
        public int state { get; set; }
        public string exceptionMessage { get; set; }
        public T data { get; set; }
    }
}
