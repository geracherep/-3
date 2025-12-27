using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2.Abstract;

namespace ConsoleApp2.Realization
{
    public class Circle : IShape
    {
        private int _radius;
        public Circle(int radius)
        {
            _radius = radius;
        }
        public int PSharp()
        {
            return _radius * 6;
        }
    }
}
