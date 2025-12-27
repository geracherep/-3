using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2.Abstract;

namespace ConsoleApp2.Realization
{
    public class Square : IShape
    {
        private int _side;
        public Square(int side)
        {
            _side = side;
        }

        public int PSharp()
        {
            return _side * 4;
        }
    }
}
