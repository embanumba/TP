using System;
// вместо имени использовать очки здоровья. блок урон в 0, парирование урон в 50%, отображение очков здоровья после блока и парирования.
namespace Lab6
{
    class Program6
    {
        static void Main(string[] args)
        {
            
            GameCharacter hero = new GameCharacter();
            hero.SetName("Ночной эльф");
            Console.WriteLine(hero.Print());
            hero.Parry();
            hero.Block();
            Console.WriteLine();

            
            Boss boss = new Boss();
            boss.SetName("Рагнарос");
            Console.WriteLine(boss.Print());
            boss.Parry();
            boss.Block();
        }
    }
    public class GameCharacter : InterParry, InterBlock
    {
        private string name;

        public string GetName() => name;
        public void SetName(string name) => this.name = name;

        public void Parry()
        {
            Console.WriteLine($"{name} парирует атаку");
        }

        public void Block()
        {
            Console.WriteLine($"{name} блокирует атаку");
        }

        public string Print() => name;
    }

    public class Boss : InterParry, InterBlock
    {
        private string name;

        public string GetName() => name;
        public void SetName(string name) => this.name = name;
        public void Parry()
        {
            Console.WriteLine($"Босс {name} парирует вашу атаку");
        }

        public void Block()
        {
            Console.WriteLine($"Босс {name} блокирует все атаки");
        }

        public string Print() => $"{name} (БОСС)";
    }

    public interface InterParry
    {
        void Parry();
    }

    public interface InterBlock
    {
        void Block();
    }
}
