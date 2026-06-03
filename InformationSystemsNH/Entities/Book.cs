using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class Book
    {
        public virtual int book_id { get; set; }
        public virtual string book_name { get; set; }
        public virtual string book_isbn { get; set; }
        public virtual int book_year { get; set; }
        public virtual bool book_available { get; set; }

        // Связь один-ко-многим с Rent
        public virtual IList<Rent> rents { get; set; }

        // Связь многие-ко-многим с Author
        public virtual IList<Author> authors { get; set; }
    }
}
