using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2._2._3
{
    // Abstract base class
    public abstract class Shape
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }

        // Abstract method (must be implemented by derived classes)
        public abstract double CalculateArea();
    }

    // Circle class
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Square class
    public class Square : Shape
    {
        public double Side { get; set; }

        public override double CalculateArea()
        {
            return Side * Side;
        }
    }
}