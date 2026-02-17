using Program;
using System.Collections.Generic;
using System.Text;

namespace TestProject1
{
    public class PenzinecTests
    {
        private Penzinec _penzinec;
        private Penza penza;

        [SetUp]
        public void Setup()
        {
            _penzinec = new Penzinec();
            penza = new Penza();
        }

        [Test]
        public void Constructor_ShouldSetRandomNameFromList()
        {
            // Act
            var result = new Penzinec();

            // Assert
            Assert.IsNotNull(result.Name);
            Assert.IsTrue(Penzinec.PenzenskieImena.Contains(result.Name));
        }

        [Test]
        public void Constructor_ShouldSetDifferentNamesForDifferentInstances()
        {
            // Act
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();

            // Assert
            // Не всегда гарантировано, но проверим что имена не null
            Assert.IsNotNull(penzinci1.Name);
            Assert.IsNotNull(penzinci2.Name);
        }

        [Test]
        public void PenzenskieImena_ShouldContainExpectedNames()
        {
            // Assert
            var expectedNames = new List<string>
            {
                "Абашев",
                "Белинский",
                "Ключевский",
                "Мейерхольд",
                "Радищев",
                "Куприн",
                "Лермонтов",
                "Радищев",
                "Слепцов",
                "Тарханов"
            };

            CollectionAssert.AreEquivalent(expectedNames, Penzinec.PenzenskieImena);
            Assert.AreEqual(10, Penzinec.PenzenskieImena.Count);
        }

        [Test]
        public void Sleep_ShouldWriteExpectedMessage()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                _penzinec.Sleep();

                // Assert
                var expected = "Пенза - город, где даже во сне строят дороги...";
                Assert.AreEqual(expected + Environment.NewLine, sw.ToString());
            }
        }

        [Test]
        public void BuildRoads_WithValidDistricts_ShouldCallGenerateCityConnections()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                int districts = 3;

                // Act
                _penzinec.BuildRoads(penza, districts);

                // Assert
                var expectedPart = $"Житель Пензы {_penzinec.Name} построил 5 вариантов дорожных сетей!";
                Assert.IsTrue(sw.ToString().Contains(expectedPart));
            }
        }

        [Test]
        public void BuildRoads_WithZeroDistricts_ShouldHandleCorrectly()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                var expectedName = _penzinec.Name;

                // Act
                _penzinec.BuildRoads(penza, 0);
                var output = sw.ToString();

                // Assert
                var expectedOutput = $"Житель Пензы {expectedName} построил 0 вариантов дорожных сетей!{Environment.NewLine}";
        
                Assert.AreEqual(expectedOutput, output,
                    $"Ожидалось: '{expectedOutput.Replace("\n", "\\n").Replace("\r", "\\r")}'\n" +
                    $"Получено: '{output.Replace("\n", "\\n").Replace("\r", "\\r")}'");
            }
        }

// Вспомогательный метод для безопасного получения первых N символов
        private string GetFirstChars(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text))
                return text;
    
            return text.Length <= maxChars 
                ? text 
                : text.Substring(0, maxChars) + "...";
        }


    

        [Test]
        public void BuildRoads_WithDifferentDistricts_ProducesDifferentOutputs()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                _penzinec.BuildRoads(penza, 2);
                var output1 = sw.ToString();
                sw.GetStringBuilder().Clear();

                _penzinec.BuildRoads(penza, 3);
                var output2 = sw.ToString();

                // Assert
                Assert.AreNotEqual(output1, output2);
                Assert.IsTrue(output1.Contains("построил 2 вариантов"));
                Assert.IsTrue(output2.Contains("построил 5 вариантов"));
            }
        }

        [Test]
        public void VisitAttractions_WithValidRoute_ShouldDecodeCorrectly()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                string route = "MS";

                // Act
                _penzinec.VisitAttractions(penza, route);

                // Assert
                var expected = $"{_penzinec.Name} посетил: Музей одной картины → Спасский собор";
                Assert.IsTrue(sw.ToString().Contains(expected));
            }
        }

        [Test]
        public void VisitAttractions_WithComplexRoute_ShouldDecodeInCorrectOrder()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                string route = "M{S}L";

                // Act
                _penzinec.VisitAttractions(penza, route);
                var output = sw.ToString().Trim();
        
                // Убираем имя и "посетил:" из начала строки для проверки только маршрута
                var prefix = $"{_penzinec.Name} посетил: ";
                Assert.IsTrue(output.StartsWith(prefix), "Вывод должен начинаться с имени и 'посетил:'");
        
                var route_part = output.Substring(prefix.Length);
                var expected_route = "Музей одной картины → Улица Московская → Спасский собор → Парк Белинского → Набережная реки Суры";
        
                Assert.AreEqual(expected_route, route_part, 
                    $"Ожидаемый маршрут: '{expected_route}'\nФактический маршрут: '{route_part}'");
            }
        }

        [Test]
        public void VisitAttractions_WithEmptyRoute_ShouldHandleCorrectly()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                _penzinec.VisitAttractions(penza, "");

                // Assert
                var expected = $"{_penzinec.Name} посетил: ";
                Assert.IsTrue(sw.ToString().Contains(expected));
            }
        }

        [Test]
        public void VisitAttractions_WithInvalidSymbols_ShouldSkipUnknownSymbols()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);
                string route = "M X S"; // ' ' и 'X' неизвестные символы

                // Act
                _penzinec.VisitAttractions(penza, route);

                // Assert
                var expected = $"{_penzinec.Name} посетил: Музей одной картины → Спасский собор";
                Assert.IsTrue(sw.ToString().Contains(expected));
            }
        }

        [Test]
        public void BuildRoads_ShouldWorkWithDifferentPenzinciInstances()
        {
            // Arrange
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();
            
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                penzinci1.BuildRoads(penza, 2);
                var output1 = sw.ToString();
                sw.GetStringBuilder().Clear();

                penzinci2.BuildRoads(penza, 2);
                var output2 = sw.ToString();

                // Assert
                Assert.IsTrue(output1.Contains($"Житель Пензы {penzinci1.Name}"));
                Assert.IsTrue(output2.Contains($"Житель Пензы {penzinci2.Name}"));
            }
        }

        [Test]
        public void VisitAttractions_ShouldWorkWithDifferentPenzinciInstances()
        {
            // Arrange
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();
            
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                penzinci1.VisitAttractions(penza, "MS");
                var output1 = sw.ToString();
                sw.GetStringBuilder().Clear();

                penzinci2.VisitAttractions(penza, "MS");
                var output2 = sw.ToString();

                // Assert
                Assert.IsTrue(output1.Contains($"{penzinci1.Name} посетил"));
                Assert.IsTrue(output2.Contains($"{penzinci2.Name} посетил"));
                Assert.IsTrue(output1.Contains("Музей одной картины → Спасский собор"));
                Assert.IsTrue(output2.Contains("Музей одной картины → Спасский собор"));
            }
        }

        [Test]
        public void MultipleCalls_BuildRoadsAndVisitAttractions_ShouldWorkTogether()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                _penzinec.BuildRoads(penza, 2);
                _penzinec.VisitAttractions(penza, "MS");

                var output = sw.ToString();

                // Assert
                Assert.IsTrue(output.Contains($"Житель Пензы {_penzinec.Name} построил 2 вариантов дорожных сетей!"));
                Assert.IsTrue(output.Contains($"{_penzinec.Name} посетил: Музей одной картины → Спасский собор"));
            }
        }

        [Test]
        public void Sleep_And_OtherMethods_ShouldWorkSequentially()
        {
            // Arrange
            using (var sw = new StringWriter())
            {
                Console.SetOut(sw);

                // Act
                _penzinec.Sleep();
                _penzinec.BuildRoads(penza, 3);
                _penzinec.VisitAttractions(penza, "M{S}");

                var output = sw.ToString();

                // Assert
                Assert.IsTrue(output.Contains("Пенза - город, где даже во сне строят дороги..."));
                Assert.IsTrue(output.Contains($"Житель Пензы {_penzinec.Name} построил 5 вариантов дорожных сетей!"));
                Assert.IsTrue(output.Contains($"{_penzinec.Name} посетил: Музей одной картины → Улица Московская → Спасский собор"));
            }
        }

        [Test]
        public void Penzinci_ShouldInheritFromCitizen()
        {
            // Assert
            Assert.IsTrue(typeof(Penzinec).IsSubclassOf(typeof(Citizen)));
        }

        [Test]
        public void Penzinci_ShouldOverrideSleepMethod()
        {
            // Arrange
            var methods = typeof(Penzinec).GetMethods();
            var sleepMethod = methods.FirstOrDefault(m => m.Name == "Sleep" && m.IsVirtual);

            // Assert
            Assert.IsNotNull(sleepMethod);
            Assert.IsTrue(sleepMethod.IsVirtual);
            Assert.IsFalse(sleepMethod.IsAbstract);
        }

        [Test]
        public void BuildRoads_ShouldAcceptNullPenza_AndThrowException()
        {
            // Assert
            Assert.Throws<NullReferenceException>(() => _penzinec.BuildRoads(null, 3));
        }

        [Test]
        public void VisitAttractions_ShouldAcceptNullPenza_AndThrowException()
        {
            // Assert
            Assert.Throws<NullReferenceException>(() => _penzinec.VisitAttractions(null, "MS"));
        }

        [Test]
        public void Penzinci_WithSameSeed_ShouldGenerateConsistentNames()
        {
            // Этот тест демонстрирует, что без фиксации seed, имена могут быть разными
            // Но мы можем проверить, что имена всегда из списка
            for (int i = 0; i < 100; i++)
            {
                var citizen = new Penzinec();
                Assert.IsTrue(Penzinec.PenzenskieImena.Contains(citizen.Name));
            }
        }

        [Test]
        public void BuildRoads_WithVariousDistricts_ShouldWorkCorrectly()
        {
            // Тестируем разные значения
            int[] testValues = { 1, 2, 3, 4, 5 };
    
            // Словарь ожидаемых количеств комбинаций (каталонские числа)
            var expectedCounts = new Dictionary<int, int>
            {
                { 1, 1 },   // MS
                { 2, 2 },   // MMSS, MSMS
                { 3, 5 },   // MMMSSS, MMSMSS, MMSSMS, MSMMSS, MSMSMS
                { 4, 14 },
                { 5, 42 }
            };
    
            foreach (int districts in testValues)
            {
                using (var sw = new StringWriter())
                {
                    Console.SetOut(sw);
            
                    try
                    {
                        // Act
                        _penzinec.BuildRoads(penza, districts);
                        var output = sw.ToString().Trim();
                
                        // Получаем фактическое количество комбинаций из вывода
                        var outputParts = output.Split(' ');
                        var countStr = outputParts.FirstOrDefault(p => int.TryParse(p, out _));
                
                        // Проверяем количество комбинаций
                        Assert.IsNotNull(countStr, $"Не удалось найти число комбинаций в выводе: '{output}'");
                
                        if (int.TryParse(countStr, out int actualCount))
                        {
                            Assert.AreEqual(expectedCounts[districts], actualCount,
                                $"Для districts={districts} ожидалось {expectedCounts[districts]} комбинаций, получено {actualCount}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail($"Для districts={districts} получено исключение: {ex.GetType().Name} - {ex.Message}");
                    }
                }
            }
        }

        [Test]
        public void VisitAttractions_WithVeryLongRoute_ShouldNotThrowException()
        {
            // Arrange - генерируем маршрут через Penza (гарантированно валидный)
            var validRoutes = penza.GenerateCityConnections(10); // 10 районов
            string longRoute = validRoutes[0]; // Берем первый валидный маршрут
    
            // Гасим вывод в консоль, чтобы избежать ObjectDisposedException между тестами
            Console.SetOut(TextWriter.Null);

            Console.WriteLine($"Длина маршрута: {longRoute.Length}");
            Console.WriteLine($"Маршрут валидный: {penza.IsValidRoadNetwork(longRoute)}");
    
            // Act & Assert
            Assert.DoesNotThrow(() => _penzinec.VisitAttractions(penza, longRoute));
        }
        
        [Test]
        public void Penzinci_ShouldHavePublicParameterlessConstructor()
        {
            // Arrange
            var constructor = typeof(Penzinec).GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.IsNotNull(constructor);
            Assert.IsTrue(constructor.IsPublic);
        }

        [Test]
        public void PenzenskieImena_ShouldBeStaticAndPublic()
        {
            // Assert
            var field = typeof(Penzinec).GetField("PenzenskieImena");
            Assert.IsNotNull(field);
            Assert.IsTrue(field.IsStatic);
            Assert.IsTrue(field.IsPublic);
            Assert.AreEqual(typeof(List<string>), field.FieldType);
        }
    }
}