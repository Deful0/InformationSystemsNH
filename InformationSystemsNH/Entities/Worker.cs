using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class Worker : Person
    {
        public virtual string position { get; set; }

        public virtual IList<Rent> rents { get; set; }
    }
}
