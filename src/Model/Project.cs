using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Project : BaseEntity
    {
        public string NameCustomer { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }

        public Project(int id, string name, string nameCustomer, string description, string location) : base(id, name)
        {
            NameCustomer = nameCustomer;
            Description = description;
            Location = location;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}\nЗаказчик: {NameCustomer}\nМестоположение: {Location}\nОписание: {Description}";
        }
    }
}
