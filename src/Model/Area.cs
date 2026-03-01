using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace geoApp.Model
{
    public class Area : BaseEntity
    {
        public int X1;
        public int X2;
        public int X3;
        public int X4;
        public int Y1;
        public int Y2;
        public int Y3;
        public int Y4;
        public string Description;
        public Area(int id, string name, int x1, int x2, int x3, int x4, int y1, int y2, int y3, int y4, string description) : base(id, name)
        {
            X1 = x1;
            X2 = x2;
            X3 = x3;
            X4 = x4;
            Y1 = y1;
            Y2 = y2;
            Y3 = y3;
            Y4 = y4;
            Description = description;
        }

        public override string ToString()
        {
            return $"{Id} - {Name}\nX1: {X1}, Y1: {Y1}\nX2: {X2}, Y2: {Y2}\nX3: {X3}, Y3: {Y3}\nX4: {X4}, Y4: {Y4}\nОписание: {Description}";
        }
    }
}
