

using System;
using System.Collections.Generic;

namespace Program
{
    public class Citizens
    {
        public string Name { get; set; }

        public virtual void Sleep()
        {
            Console.WriteLine($"{Name} спит.");
        }
    }

    public class Drun : Citizens
    {
        public Drun()
        {
            Random rnd = new Random();
            this.Name = MurskieImena[rnd.Next(0, MurskieImena.Count)].ToString();
        }

        override public void Sleep()
        {
            Console.WriteLine($"{Name} из Мурино спит.");
        }

        public static List<string> MurskieImena = new List<string>()
        {
            "Алексей",
            "Мария",
            "Дмитрий",
            "Друн",
            "Всеволод",
            "Ч"
        };
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Создаем объект жителя Мурино
            Drun resident = new Drun();

            // Отображаем информацию о жителе
            Console.WriteLine($"Житель Мурино: {resident.Name}");
            resident.Sleep();
        }
    }
}