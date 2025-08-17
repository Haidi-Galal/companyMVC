using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.Ikea.DAL.interfaces
{
    public  interface IDbInitializer
    {
        public void InitalizeDb();
        public   Task Seed();
    }
}
