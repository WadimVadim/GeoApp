using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public BaseEntity(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}";
            // return $"{Name}";
        }

    }
}
