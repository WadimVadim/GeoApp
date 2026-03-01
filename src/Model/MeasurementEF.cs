using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class MeasurementEF
    {
        public int Id { get; set; }
        public int PicketId { get; set; }
        public int EmployeeId { get; set; }
        public double ElectricField { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }

        public MeasurementEF(int id, int picketId, int imployeeId, double electricField, double frequency, int phase) 
        { 
            Id = id;
            PicketId = picketId;
            EmployeeId = imployeeId;
            ElectricField = electricField;
            Frequency = frequency;
            Phase = phase;
        }

        public override string ToString()
        {
            return $"{Id}: {ElectricField}";
        }
    }
}
