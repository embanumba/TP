using System;
//вирутальный метод должен вызываться из наследников
namespace Lab4
{
    class Program4
    {
        static void Main(string[] args)
        {
            //Place place = new Place(55.7);
            Apartment apart_example = new Apartment(2, 2);
            Office office_example = new Office(1, 105.5);

        }
    }

    //Мать 
    public abstract class Place
    {

        protected int floor;

        public Place(int floor)
        {
            Floor = floor;
        }

        public int Floor
        {
            get => floor;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Этаж не может быть <=0");
                floor = value;
            }

        }
        abstract public double Cost();
        
        public override string ToString() => $"{Floor}";
    }

    // Дочерний класс Квартира
    public class Apartment : Place
    {
        private int room;
        public int Room
        {
            get => room;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Комнат не может быть <=0");
                room = value;
            }
        }

        public Apartment(int floor, int room) : base(floor)
        {
            Room = room;
        }

        public override double Cost() => room * 11600;
        

        public override string ToString() => $"{base.ToString()}, {Room}, {Cost()}";
    }

    // Дочерний класс Квартира
    public class Office : Place
    {
        private double area;
        public double Area
        {
            get => area;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Площадь не может быть <=0");
                area = value;
            }
        }

        public Office(int floor, double area) : base(floor)
        {
             Area = area;
        }

        public override double Cost() => area * 800;


        public override string ToString() => $"{base.ToString()}, {Area}, {Cost()}";
    }
}
