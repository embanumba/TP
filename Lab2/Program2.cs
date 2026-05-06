using System;
//принято

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Circle circle1 = new Circle(0, 0, 5.0);
            circle1.MoveCenter(5, 5);
            Circle circle2 = new Circle("15 35 10");            
        }
    }

    public class Circle
    {
        private double radius;
        public double Radius
        {
            get => radius;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Радиус должен быть положительным числом");
                radius = value;
            }
        }

        public double CenterX { get; set; }
        public double CenterY { get; set; }

        

        public Circle(double x, double y, double radius)
        {
            CenterX = x;
            CenterY = y;
            Radius = radius;
        }


        public Circle(string fromString)
        {
            SetFromString(fromString);
        }

        public void SetFromString(string fromString)
        {
            string[] values = fromString.Split();
            if (values.Length != 3)
                throw new ArgumentException("Строка должна содержать три значения: X Y Radius");

            if (Convert.ToDouble(values[2]) <= 0)
                throw new ArgumentException("Радиус должен быть положительным числом");

            CenterX = Convert.ToDouble(values[0]);
            CenterY = Convert.ToDouble(values[1]);
            Radius = Convert.ToDouble(values[2]);
        }

        public void MoveCenter(double newX, double newY)
        {
            CenterX = newX;
            CenterY = newY;
        }

        //public override string ToString() => $"{CenterX} {CenterY} {Radius:F2}";


        public static string Print(Circle item) => $"{item.radius} {item.CenterX} {item.CenterY}";
    }
}
