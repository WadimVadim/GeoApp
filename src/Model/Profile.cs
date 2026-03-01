using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Profile
    {
        public int Id { get; set; }

        public int AreaId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public Profile(int id, int areaId, int x, int y)
        {
            Id = id;
            AreaId = areaId;
            X = x ; Y = y ;
        }

        public override string ToString()
        {
            return $"{Id} - X: {X}, Y: {Y}";
        }
    }
}
