using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Program
{
    [JsonObject(MemberSerialization.OptIn)]
    public struct ClientSaintPetersburger
    {
        // Статическое поле не сериализуется (оно общее для всех экземпляров)
        private static readonly int[] _numbers = { 7, 8, 9, 10, 11, 12 };

        // Явный конструктор по умолчанию
        public ClientSaintPetersburger() { }

        // Свойство для сериализации (например, список чисел)
        [JsonProperty("numbers")]
        public IList<int> Numbers => _numbers.ToList();

        // Метод, который можно представить как "вычисляемое" свойство
        [JsonProperty("available_numbers_count")]
        public int AvailableNumbersCount => _numbers.Length;

        // Метод для проверки наличия числа
        public bool Exists(int number)
        {
            return _numbers.Contains(number);
        }

        // Метод для генерации "мостов" (не сериализуется, так как это логика)
        public IList<string> DrawBridge(int n)
        {
            var result = new List<string>();
            BuildBridge(result, "", 0, 0, n);
            return result;
        }

        // Вспомогательный метод (не сериализуется)
        private void BuildBridge(List<string> result, string current, int left, int right, int max)
        {
            if (current.Length == max * 2)
            {
                result.Add(current);
                return;
            }

            if (left < max)
            {
                BuildBridge(result, current + "[", left + 1, right, max);
            }

            if (right < left)
            {
                BuildBridge(result, current + "]", left, right + 1, max);
            }
        }
    }
}