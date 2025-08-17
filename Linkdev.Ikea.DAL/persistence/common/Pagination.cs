using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.common
{
    public class Pagination<T>
    {
        public required IEnumerable<T> Data { get; set; }
        public  int TotalCount { get; set; } //30p
        public int PageIndex { get; set; } 
        public int PageSize { get; set; } 
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    }
}
