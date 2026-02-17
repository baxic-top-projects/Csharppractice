using System;
using System.Collections.Generic;

namespace Program
{
    public class Moscowez : Citizens
    {
        public Moscowez()
        {
            Random rnd = new Random();
            this.Name = MoscowImena[rnd.Next(0, MoscowImena.Count)].ToString();
        }

        public override void Sleep()
        {
            Console.WriteLine("Москва всегда бодрствует.");
        }

        public static List<string> MoscowImena = new List<string>()
        {
            "Веля",
            "Рома баринов",
            "Абовен",
            "Троллфэйс",
            "олег"
        };

        // Дополнительный метод, который использует функциональность класса Moscow
        public bool CheckNumber(int number)
        {
            var moscow = new Moscow();
            return moscow.Exists(number);
        }

        public IList<string> GenerateParenthesis(int n)
        {
            var moscow = new Moscow();
            return moscow.GenerateParenthesis(n);
        }
    }
}