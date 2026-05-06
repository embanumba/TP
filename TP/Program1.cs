using System;
//принято
namespace Lab1
{
    class Program1
    {
        static void Main(string[] args)
        {
            FigureFunctions.Create(4, out Figure test);
        }
    }

    public struct Figure
    {
        public double r;
    }

    public class FigureFunctions
    {
        public static void Create(double r, out Figure item)
        {
            item = new Figure();
            Setr(ref item, r);
        }

        public static void Setr(ref Figure item, double r)
        {
            if (double.IsNaN(r))
                throw new ArgumentException("Длина ребра не должна быть NaN");
            if (r <= 0)
                throw new ArgumentException("Длина ребра должна быть положительной");
            
            item.r = r;
        }

        public static double Area(Figure item)
        {
            return Math.Round(2 * Math.Pow(item.r, 2) * (6 + 6 * Math.Sqrt(2) + Math.Sqrt(3)), 3);
        }

        public static double Volume(Figure item)
        {
            return Math.Round(Math.Pow(item.r, 3) * (21 + 14 * Math.Sqrt(2)) / 3, 3);
        }

        public static string Print(Figure item) => $"{item.r}";
           // $" {item.area:F2} {item.volume:F2}";
    }
}
