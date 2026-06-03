using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class Rent
    {
        public virtual int rent_id { get; set; }
        public virtual DateTime rent_date { get; set; }
        public virtual DateTime? return_date { get; set; } 

        // Связи многие-к-одному
        public virtual User user { get; set; }
        public virtual Book book { get; set; }
        public virtual Worker worker { get; set; }
    }
}
