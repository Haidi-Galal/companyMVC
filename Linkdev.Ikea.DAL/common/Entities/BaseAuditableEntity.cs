using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.common.Entities
{
    public class BaseAuditableEntity<Tkey> :BaseEntity<Tkey>
        where Tkey :IEquatable<Tkey>
    {
        public string CreatedBy { get; set; } = "";
        public string LastModifiedBy { get; set; } = "";
        public DateTime CreatedOn { get; set; }
        public DateTime LastModifiedOn { get; set; }

    }
}
