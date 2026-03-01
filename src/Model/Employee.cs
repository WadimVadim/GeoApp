using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Employee : BaseEntity
    {

        public Employee(int id, string name) : base(id, name)
        {
        }

        public override string ToString()
        {
            return $"{Id} - {Name}";
        }
    }
}
