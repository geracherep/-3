using ConsoleApp2.Abstract;
using ConsoleApp2.Realization;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape Square = new Square(4);
            IScoreTurnover RPM = new ScoreTurnover(Square, 1);
            RPM.RPM();
        }
    }
}
