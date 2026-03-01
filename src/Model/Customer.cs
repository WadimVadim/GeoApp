using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Customer : BaseEntity
    {
        public string NumberPhone { get; set; }
        public string Email { get; set; }

        public Customer(int id, string name, string numberPhone, string email) : base(id, name)
        {
            NumberPhone = numberPhone;
            Email = email;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}\nНомер телефона:{NumberPhone}\nEmail:{Email}";
        }
    }
}
