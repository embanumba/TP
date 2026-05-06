using System;
//принято
namespace Lab3
{
    class Program3
    {
        static void Main(string[] args)
        {
            //Transport transport = new Transport(4);
            //Console.WriteLine(transport.Print());

            Bicycle bicycle = new Bicycle("велосипед", 2);
            //Console.WriteLine(bicycle.Print());

            Auto auto = new Auto(101.2, 4);
            //Console.WriteLine(auto.Print());            
            
            LightAuto lightAuto = new LightAuto("kia spectra", 101.2 , 4);
            //Console.WriteLine(lightAuto.Print());
                       
        }
    }

    //Main
    public class Transport
    {

        protected int numberOfSeats;
        public Transport(int numberOfSeats)
        {
            NumberOfSeats = numberOfSeats;
        }
        public int NumberOfSeats
        {
            get => numberOfSeats;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Количество мест должно быть положительным");
                numberOfSeats = value;
            }
        }
        public string Print() => $"{NumberOfSeats}";
        //public override string ToString() => Print();
    }

    // Дочерний класс Бикукле
    public class Bicycle : Transport
    {
        string type;

        public Bicycle(string type, int numberOfSeats) : base(numberOfSeats)
        {
            Type = type;
        }

        public string Type
        {
            get => type;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тип велосипеда не может быть пустым");
                type = value;
            }
        }

        public new string Print() => $"{base.Print()} {Type}";
    }

    // Дочерний класс Авто
    public class Auto : Transport
    {
        double enginePower;

        public Auto(double enginePower, int numberOfSeats) : base(numberOfSeats)
        {
            EnginePower = enginePower;
        }

        public double EnginePower
        {
            get => enginePower;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Мощность двигателя должна быть положительной");
                enginePower = value;
            }
        }
       
        public new string Print() => $"{EnginePower} {base.Print()}";
    }

    // Дочерний класс Легковое авто
    public class LightAuto : Auto
    {
        string model;

        public LightAuto(string model, double enginePower, int numberOfSeats) : base(enginePower, numberOfSeats)
        {
            Model = model;
        }

        public string Model
        {
            get => model;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Модель не может быть пустой");
                model = value;
            }
        }

        public new string Print() => $"{Model} {base.Print()}";
    }
}
