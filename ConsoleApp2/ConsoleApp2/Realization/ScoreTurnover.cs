using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2.Abstract;

namespace ConsoleApp2.Realization
{
    public class ScoreTurnover :IScoreTurnover
    {
        private IShape _shape;
        private int _r;
        private double _lengthCircle;
        public ScoreTurnover(IShape Shape,int R) {
            _shape = Shape;
            _r = R;
            ScoreLenght();
        }

        public void RPM()
        {
            double result = _shape.PSharp()/ _lengthCircle;
            Console.WriteLine(result);
        }

        public void ScoreLenght()
        {
            _lengthCircle = _r * 2*3.1415;
        }
    }
}
