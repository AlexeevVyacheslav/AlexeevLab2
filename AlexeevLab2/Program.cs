using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlexeevLab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Животное> Животные = new List<Животное>();
            Животные.Add( new Животное("Олег", 12));
            Животные.Add(new Собака("Александр", 13, "Бобик"));
            Животные.Add(new Кошка("Мурка", 14, "черная"));
            foreach (Животное ж in Животные)
            {
                ж.Показать();
                ж.Голос();
            }

            Console.ReadKey();

        }
    }
    public class Животное
    {
        // свойства
        public string name { get; set; }

        public int age { get; set; }


        // методы
        public virtual void Показать()
        {
            Console.WriteLine($"Имя: {name}");
            Console.WriteLine($"Возраст: {age}");
        }
        public virtual void Голос()
        {
            Console.WriteLine($"Мычание");
        }
        public Животное()
        {

        }
        public Животное(string n, int a)
        {
            name = n;
            age = a;
        }
    }
    public class Собака : Животное
    {
            // свойства
            public string кличка { get; set; }

            // методы
            public override void Показать()
            {
               Console.WriteLine($"Имя: {name}");
                Console.WriteLine($"Возраст: {age}");
                Console.WriteLine($"Кличка: {кличка}");
            }
            public override void Голос()
            {
                Console.WriteLine($"Гав-Гав");
            }
        public Собака()
        {

        }
        public Собака(string n, int a, string k )
        {
            name = n;
            age = a;
            кличка = k;
        }
    }
    public class Кошка : Животное
        {
            // свойства
            public string окраска { get; set; }

            // методы
            public override void  Показать()
            {
                Console.WriteLine($"Имя: {name}");
                Console.WriteLine($"Возраст: {age}");
                Console.WriteLine($"Окраска: {окраска}");
            }
            public override void Голос()
            {
                Console.WriteLine($"Мяу-мяу");
            }
            public Кошка()
            {

            }
            public Кошка(string n, int a, string o)
            {
            name = n;
            age = a;
            окраска = o;
            }
        } 
}
