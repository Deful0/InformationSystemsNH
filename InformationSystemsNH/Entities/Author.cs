using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InformationSystemsNH.Entities
{
    public class Author
    {
        public virtual int author_id { get; set; }
        public virtual string author_name { get; set; }

        // Связь многие-ко-многим с Book
        public virtual IList<Book> books { get; set; }
    }
}
