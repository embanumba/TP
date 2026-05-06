using System;
//очки здоровья в классе Грок
namespace Lab5
{
    class Program5
    {
        static void Main(string[] args)
        {
            var hero = new Player("ночной эльф");
            Console.WriteLine(hero.Info());
            PlayerExtensions.Damage(2);
            Console.WriteLine(hero.Info());

        }
    }

    public class Player
    {
        string nickname;
        public Player(string nickname)
        {
            Nickname = nickname;
        }

        public string Nickname
        {
            get => nickname;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя не может быть пустым");
                nickname = value;
            }

        }
        /*int healthPoint;

        public Player(int healthPoints)
        {
            HealthPoint = healthPoints;
        }

        public int HealthPoint
        {
            get => healthPoint;
            set => healthPoint = value;
        }*/
    }
    public static class PlayerExtensions
    {
        static int healthPoint;
        public static string Info(this Player player)
        {
            return $"{player.Nickname} {healthPoint}";
        }

        static PlayerExtensions() => healthPoint = 5;

        public static int HealthPoint
        {
            get => healthPoint;
            set
            {
                if (value < 0) throw new ArgumentException();
                healthPoint = value;
            }
        }

        public static void Damage(this int value)
        {
            if ((value < healthPoint) && (value > 0))
            {
                healthPoint -= value;
            }
            else throw new ArgumentException();
        }

        public static bool Check(this int days, double consum) => healthPoint > 0;




        /*
        public static string Info(this Player character) => $"{character.HealthPoint} HP";

        public static void TakeDamage(this Player character, int damage)
        {
            if (damage < 0)
                throw new ArgumentException("Урон не может быть отрицательным");
            character.HealthPoint -= damage;
        }

        public static bool Check(this Player character) => character.HealthPoint > 0;
        */
    }
}
