namespace Program;

    public class MurinezDrun : Citizen
    {
        public MurinezDrun()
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
            MurinezDrun resident = new MurinezDrun();

            // Отображаем информацию о жителе
            Console.WriteLine($"Житель Мурино: {resident.Name}");
            resident.Sleep();
        }
    }
