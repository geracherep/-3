using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2.Abstract;


namespace ConsoleApp2.Realization
{
    internal class Triangle : IShape
    {
        private int _sideA;
        private int _sideB;
        private int _sideC;
        

        public Triangle(int sideA, int sideB, int sideC)
        {
            _sideA = sideA;
            _sideB = sideB;
            _sideC = sideC;
            
        }
        public int PSharp()
        {
            
            return _sideA+_sideB+_sideC;
        }
    }
}
