using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1
{
    internal class Circle
    {
        private float _pi = 3.141f;
        public int Radius { get; set; }

        public Circle(int radius)
        {
            Radius = radius;
        }

        public float GetAreaCircle()
        {
            return (Radius * Radius) * _pi;
        }

        public float GetVolumeSphere()
        {
            return (4f / 3f) * _pi * (Radius * Radius * Radius);
        }
    }
}