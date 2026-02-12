using Program;
using System.Collections.Generic;

namespace TestProject1
{
    public class SochiTests
    {
        private Sochi sochi;

        [SetUp]
        public void Setup()
        {
            sochi = new Sochi();
        }

        [Test]
        public void NextGeneration_WithGlider_ReturnsExpectedNextState()
        {
            // Arrange
            int[][] glider = new int[][]
            {
                new int[] { 0, 1, 0 },
                new int[] { 0, 0, 1 },
                new int[] { 1, 1, 1 }
            };

            int[][] expected = new int[][]
            {
                new int[] { 0, 0, 0 },
                new int[] { 1, 0, 1 },
                new int[] { 0, 1, 1 }
            };

            // Act
            var result = sochi.NextGeneration(glider);

            // Assert
            Assert.AreEqual(expected.Length, result.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                CollectionAssert.AreEqual(expected[i], result[i]);
            }
        }

        [Test]
        public void NextGeneration_WithBlinker_ReturnsExpectedNextState()
        {
            // Arrange - Blinker (период 2)
            int[][] blinker = new int[][]
            {
                new int[] { 0, 0, 0 },
                new int[] { 1, 1, 1 },
                new int[] { 0, 0, 0 }
            };

            int[][] expected = new int[][]
            {
                new int[] { 0, 1, 0 },
                new int[] { 0, 1, 0 },
                new int[] { 0, 1, 0 }
            };

            // Act
            var result = sochi.NextGeneration(blinker);

            // Assert
            for (int i = 0; i < expected.Length; i++)
            {
                CollectionAssert.AreEqual(expected[i], result[i]);
            }
        }

        [Test]
        public void NextGeneration_WithBlock_ReturnsSameState()
        {
            // Arrange - Block (стабильная структура)
            int[][] block = new int[][]
            {
                new int[] { 1, 1 },
                new int[] { 1, 1 }
            };

            // Act
            var result = sochi.NextGeneration(block);

            // Assert
            for (int i = 0; i < block.Length; i++)
            {
                CollectionAssert.AreEqual(block[i], result[i]);
            }
        }

        [Test]
        public void GenerateLifePatterns_With1x1_ReturnsAllPatterns()
        {
            // Act
            var result = sochi.GenerateLifePatterns(1, 1);
            
            // Assert
            var expected = new List<string> { "0", "1" };
            CollectionAssert.AreEquivalent(expected, result);
            Assert.AreEqual(2, result.Count);
        }

        [Test]
        public void GenerateLifePatterns_With1x2_ReturnsAllPatterns()
        {
            // Act
            var result = sochi.GenerateLifePatterns(1, 2);
            
            // Assert
            var expected = new List<string> { "00", "01", "10", "11" };
            CollectionAssert.AreEquivalent(expected, result);
            Assert.AreEqual(4, result.Count);
        }

        [Test]
        public void GenerateGliders_ReturnsOnlyValidGliders()
        {
            // Act
            var result = sochi.GenerateGliders();
            
            // Assert
            Assert.IsTrue(result.Count > 0);
            
            // Проверяем, что все найденные паттерны - валидные глайдеры
            foreach (var glider in result)
            {
                Assert.AreEqual(9, glider.Length); // 3x3
                Assert.AreEqual(5, glider.Count(c => c == '1')); // 5 живых клеток
            }
        }

        [Test]
        public void GenerateStablePatterns_With2x2_ReturnsBlock()
        {
            // Act
            var result = sochi.GenerateStablePatterns(2);
            
            // Assert
            Assert.IsTrue(result.Count > 0);
            Assert.IsTrue(result.Contains("1111")); // Блок 2x2
        }

        [Test]
        public void GetSochiPatterns_ReturnsExpectedDictionary()
        {
            // Act
            var result = sochi.GetSochiPatterns();
            
            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.ContainsKey("B"));
            Assert.IsTrue(result.ContainsKey("G"));
            Assert.IsTrue(result.ContainsKey("P"));
            Assert.IsTrue(result.ContainsKey("H"));
            Assert.IsTrue(result.ContainsKey("U"));
            Assert.IsTrue(result.ContainsKey("S"));
            Assert.IsTrue(result.ContainsKey("T"));
            
            Assert.AreEqual("Блок (квадрат 2x2)", result["B"]);
            Assert.AreEqual("Глайдер", result["G"]);
        }

        [Test]
        public void DecodePattern_WithValidPattern_ReturnsDecodedString()
        {
            // Act
            var result = sochi.DecodePattern("B+G");
            
            // Assert
            Assert.AreEqual("Блок (квадрат 2x2) + Глайдер", result);
        }

        [Test]
        public void AnalyzeGeneration_WithBoard_ReturnsCorrectStatistics()
        {
            // Arrange
            int[][] board = new int[][]
            {
                new int[] { 1, 1 },
                new int[] { 1, 0 }
            };

            // Act
            var result = sochi.AnalyzeGeneration(board);

            // Assert
            Assert.AreEqual(2, result.Rows);
            Assert.AreEqual(2, result.Cols);
            Assert.AreEqual(3, result.LiveCells);
            Assert.AreEqual(1, result.DeadCells);
            Assert.AreEqual(0.75, result.LiveDensity);
        }

        [Test]
        public void SimulateEvolution_With3Generations_ReturnsCorrectNumberOfStates()
        {
            // Arrange
            int[][] initial = new int[][]
            {
                new int[] { 1, 1 },
                new int[] { 1, 1 }
            };

            // Act
            var result = sochi.SimulateEvolution(initial, 3);

            // Assert
            Assert.AreEqual(4, result.Count); // Начальное + 3 поколения
        }

        [Test]
        public void IsOscillator_WithBlinker_ReturnsTrueWithPeriod2()
        {
            // Arrange
            int[][] blinker = new int[][]
            {
                new int[] { 0, 0, 0 },
                new int[] { 1, 1, 1 },
                new int[] { 0, 0, 0 }
            };

            // Act
            bool isOscillator = sochi.IsOscillator(blinker, out int period);

            // Assert
            Assert.IsTrue(isOscillator);
            Assert.AreEqual(2, period);
        }

        [Test]
        public void IsOscillator_WithBlock_ReturnsFalse()
        {
            // Arrange
            int[][] block = new int[][]
            {
                new int[] { 1, 1 },
                new int[] { 1, 1 }
            };

            // Act
            bool isOscillator = sochi.IsOscillator(block, out int period);

            // Assert
            Assert.IsFalse(isOscillator);
            Assert.AreEqual(0, period);
        }

        [Test]
        public void GenerateRandomBoard_WithGivenDimensions_ReturnsCorrectSize()
        {
            // Act
            var result = sochi.GenerateRandomBoard(5, 7, 0.5);

            // Assert
            Assert.AreEqual(5, result.Length);
            Assert.AreEqual(7, result[0].Length);
        }

        [Test]
        public void GenerateRandomBoard_WithZeroProbability_ReturnsAllDead()
        {
            // Act
            var result = sochi.GenerateRandomBoard(3, 3, 0.0);

            // Assert
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Assert.AreEqual(0, result[i][j]);
                }
            }
        }

        [Test]
        public void FindPatterns_WithBlock_ReturnsBlockPattern()
        {
            // Arrange
            int[][] board = new int[][]
            {
                new int[] { 1, 1, 0 },
                new int[] { 1, 1, 0 },
                new int[] { 0, 0, 0 }
            };

            // Act
            var result = sochi.FindPatterns(board);

            // Assert
            Assert.IsTrue(result.Count > 0);
            Assert.AreEqual((0, 0, "B"), result[0]);
        }

        [Test]
        public void RenderBoard_WithBlock_ReturnsCorrectString()
        {
            // Arrange
            int[][] board = new int[][]
            {
                new int[] { 1, 1 },
                new int[] { 1, 0 }
            };

            // Act
            var result = sochi.RenderBoard(board);

            // Assert
            Assert.AreEqual("██\n█·", result);
        }

        [Test]
        public void CountLiveNeighbors_AtCenter_ReturnsCorrectCount()
        {
            // Arrange
            int[][] board = new int[][]
            {
                new int[] { 1, 0, 1 },
                new int[] { 0, 0, 0 },
                new int[] { 1, 0, 1 }
            };
            
            // Используем рефлексию для тестирования приватного метода
            var method = typeof(Sochi).GetMethod("CountLiveNeighbors", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);
            
            // Act
            var result = method.Invoke(sochi, new object[] { board, 1, 1, 3, 3 });

            // Assert
            Assert.AreEqual(4, result);
        }

        [Test]
        public void NextGeneration_WithNullBoard_ReturnsEmptyArray()
        {
            // Act
            var result = sochi.NextGeneration(null);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Length);
        }

        [Test]
        public void AnalyzeGeneration_WithEmptyBoard_ReturnsZeroLiveCells()
        {
            // Arrange
            int[][] board = new int[][]
            {
                new int[] { 0, 0 },
                new int[] { 0, 0 }
            };

            // Act
            var result = sochi.AnalyzeGeneration(board);

            // Assert
            Assert.AreEqual(0, result.LiveCells);
            Assert.AreEqual(4, result.DeadCells);
            Assert.AreEqual(0.0, result.LiveDensity);
        }
    }
}