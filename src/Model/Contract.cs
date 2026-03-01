using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Contract : BaseEntity
    {
        public string NameCustomer { get; set; }
        public string DateStart { get; set; }
        public string DateFinish { get; set; }

        public Contract(int id, string nameCustomer, string name, string dateStart, string dateFinish) : base(id, name)
        {
            NameCustomer = nameCustomer;
            DateStart = dateStart;
            DateFinish = dateFinish;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}\nЗаказчик: {NameCustomer}\nДата начала: {DateStart}\nДата окончания: {DateFinish}";
        }
    }
}


