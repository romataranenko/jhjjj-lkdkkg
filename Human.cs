using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace jhjjj_lkdkkg
{
    public abstract class Figure
    {
        public abstract double GetArwea();
    }
    public class Rectangle : Figure
    {
        public double Width { set; get; }
        public double Height { set; get; }
        public override double GetArwea()
        {
            return Width * Height
        }
    }
    public class Circle : Figure
    {
        private const double PI = 3.14159;
        public double Radius { set; get; }
        public override double GetArWea()
    {

    }
}
