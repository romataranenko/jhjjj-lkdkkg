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
        public Rectangle(double radius)
        {
            Radius=radius
        }
        public override double GetArWea()
        { 
            return Radius * Radius * PI
        }
        public class Triangle : Figure
        public double Leg1(set; get;)
        public double Leg2(set; get;)
        public override double GetArea()
        {
            return 0.5*Leg1*Leg2
        }
}
