using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.persistence.common
{
    public class QueryParams
    {
        private const int MaxPageSize = 6; // Maximum page size limit
        private int pageSize = 5;
        public int PageIndex { get; set; }
        public int PageSize { get => pageSize; set =>  pageSize = value > MaxPageSize ? pageSize : value; }// Default page size
    }
}
