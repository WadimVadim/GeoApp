using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class MeasurementMF
    {
        public int Id { get; set; }
        public int PicketId { get; set; }
        public int EmployeeId { get; set; }
        public double MagneticField { get; set; }
        public double Frequency { get; set; }
        public double Phase { get; set; }

        public MeasurementMF(int id, int picketId, int imployeeId, double electricField, double frequency, int phase)
        {
            Id = id;
            PicketId = picketId;
            EmployeeId = imployeeId;
            MagneticField = electricField;
            Frequency = frequency;
            Phase = phase;
        }

        public override string ToString()
        {
            return $"{Id}: {MagneticField}";
        }
    }
}
