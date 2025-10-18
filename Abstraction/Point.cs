using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    internal class Point:IComparable<Point>,ICloneable
    {
        public int Dim01 { get; set; }
        public int Dim02 { get; set; }
        public int Dim03 { get; set; }

        public Point()
        {
            
        }

        public Point(int d1,int d2,int d3)
        {
            Dim01 = d1;
            Dim02 = d2;
            Dim03 = d3;
        }

        public override string ToString() 
        {

            return $"Point Coordinates: ({Dim01},{Dim02},{Dim03})";
        
        }

        public int CompareTo(Point? other)
        {
            if (this.Dim01 > other?.Dim01 && this.Dim02 > other?.Dim02) return 1;
            else if ( this.Dim01 < other?.Dim01 && this.Dim02 < other?.Dim02 ) return -1;
            else return 0;
        }

        public object Clone()
        {
            return new Point()
            {
                Dim01 = this.Dim01,
                Dim02 = this.Dim02,
                Dim03 = this.Dim03,
            };
        }
    }
}
