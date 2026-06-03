using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class User : Person
    {
        // Наследует поля от Person: id, name, email, phone, registration_date

        // Связь один-ко-многим с Rent
        public virtual IList<Rent> rents { get; set; }

        // Связь один-к-одному с VipUser
        public virtual VipUser vip_user { get; set; }
    }
}
