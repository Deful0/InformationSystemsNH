using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class VipUser
    {
        public virtual int user_id { get; set; }  // PK и FK
        public virtual string vip_card_number { get; set; }
        public virtual int discount_percent { get; set; }

        // Обратная связь с User (один-к-одному)
        public virtual User user { get; set; }

        
        public virtual string user_name => user?.name ?? "";
    }
}
