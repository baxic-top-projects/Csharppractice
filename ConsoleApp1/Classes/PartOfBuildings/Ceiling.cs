namespace ConsoleApp1.Classes

{
    // Перечисление для типов материалов потолка
    public enum CeilingMaterial
    {
        Concrete, // Бетон
        Drywall, // Гипсокартон
        Wood, // Дерево
        Glass, // Стекло
        Plaster // Штукатурка
    }

    public class Ceiling
    {
        // --- Свойства (Properties) ---

        // Высота потолка от пола (в метрах)
        public double Height { get; private set; }

        // Материал потолка
        public CeilingMaterial Material { get; private set; }

        // Текущий цвет потолка
        public string Color { get; private set; }

        // Есть ли на потолке трещины или повреждения?
        public bool IsDamaged { get; private set; }

        // Есть ли на потолке люстра или светильник?
        public bool HasLightFixture { get; set; }

        // --- Конструктор (Constructor) ---

        public Ceiling(double height, CeilingMaterial material)
        {
            if (height <= 0)
                throw new ArgumentException("Высота потолка должна быть больше 0.", nameof(height));

            Height = height;
            Material = material;
            Color = "White"; // Стандартный цвет
            IsDamaged = false;
            HasLightFixture = false;
        }

        // --- Методы (Methods) ---

        // Метод для покраски потолка
        public void Paint(string newColor)
        {
            if (string.IsNullOrWhiteSpace(newColor))
            {
                Console.WriteLine("Ошибка: Нельзя покрасить несуществующим цветом.");
                return;
            }

            // Если цвет тот же, не красим
            if (Color.Equals(newColor, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Потолок уже имеет цвет {newColor}.");
                return;
            }

            Console.WriteLine($"Потолок перекрашивается из {Color} в {newColor}...");
            Color = newColor;
        }
    }
}