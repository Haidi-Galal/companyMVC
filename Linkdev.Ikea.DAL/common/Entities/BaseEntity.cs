using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.common.Entities
{
    public class BaseEntity <Tkey> where Tkey :IEquatable<Tkey>
    {
        public  Tkey Id { get; set; }
    }
}
