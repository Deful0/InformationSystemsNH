using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public abstract class Person
    {
        public virtual int id { get; set; }
        public virtual string name { get; set; }
        public virtual string email { get; set; }
        public virtual string phone { get; set; }
        public virtual DateTime registration_date { get; set; }
    }
}
