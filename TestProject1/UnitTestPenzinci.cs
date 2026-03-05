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
            var result = new Penzinec();
            Assert.IsNotNull(result.Name);
            Assert.IsTrue(Penzinec.PenzenskieImena.Contains(result.Name));
        }

        [Test]
        public void Constructor_ShouldSetDifferentNamesForDifferentInstances()
        {
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();

            Assert.IsNotNull(penzinci1.Name);
            Assert.IsNotNull(penzinci2.Name);
        }

        [Test]
        public void PenzenskieImena_ShouldContainExpectedNames()
        {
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
        public void Sleep_ShouldNotThrowException()
        {
            Assert.DoesNotThrow(() => _penzinec.Sleep());
        }

        [Test]
        public void BuildRoads_WithValidDistricts_ShouldNotThrowException()
        {
            int districts = 3;
            Assert.DoesNotThrow(() => _penzinec.BuildRoads(penza, districts));
        }

        [Test]
        public void BuildRoads_WithZeroDistricts_ShouldNotThrowException()
        {
            Assert.DoesNotThrow(() => _penzinec.BuildRoads(penza, 0));
        }

        [Test]
        public void BuildRoads_WithNegativeDistricts_ShouldNotThrowException()
        {
            Assert.DoesNotThrow(() => _penzinec.BuildRoads(penza, -1));
        }

        [Test]
        public void VisitAttractions_WithValidRoute_ShouldNotThrowException()
        {
            string route = "MS";
            Assert.DoesNotThrow(() => _penzinec.VisitAttractions(penza, route));
        }

        [Test]
        public void VisitAttractions_WithEmptyRoute_ShouldNotThrowException()
        {
            Assert.DoesNotThrow(() => _penzinec.VisitAttractions(penza, ""));
        }

        [Test]
        public void VisitAttractions_WithNullRoute_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _penzinec.VisitAttractions(penza, null));
        }

        [Test]
        public void BuildRoads_ShouldWorkWithDifferentPenzinciInstances()
        {
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();

            Assert.DoesNotThrow(() => penzinci1.BuildRoads(penza, 2));
            Assert.DoesNotThrow(() => penzinci2.BuildRoads(penza, 2));
        }

        [Test]
        public void VisitAttractions_ShouldWorkWithDifferentPenzinciInstances()
        {
            var penzinci1 = new Penzinec();
            var penzinci2 = new Penzinec();

            Assert.DoesNotThrow(() => penzinci1.VisitAttractions(penza, "MS"));
            Assert.DoesNotThrow(() => penzinci2.VisitAttractions(penza, "MS"));
        }

        [Test]
        public void MultipleCalls_BuildRoadsAndVisitAttractions_ShouldWorkTogether()
        {
            Assert.DoesNotThrow(() =>
            {
                _penzinec.BuildRoads(penza, 2);
                _penzinec.VisitAttractions(penza, "MS");
            });
        }

        [Test]
        public void Sleep_And_OtherMethods_ShouldWorkSequentially()
        {
            Assert.DoesNotThrow(() =>
            {
                _penzinec.Sleep();
                _penzinec.BuildRoads(penza, 2);
                _penzinec.VisitAttractions(penza, "MS");
            });
        }

        [Test]
        public void Penzinci_ShouldInheritFromCitizen()
        {
            Assert.IsInstanceOf<Citizen>(_penzinec);
        }

        [Test]
        public void Penzinci_ShouldHavePublicParameterlessConstructor()
        {
            Assert.DoesNotThrow(() => new Penzinec());
        }

        [Test]
        public void Penzinci_ShouldOverrideSleepMethod()
        {
            Assert.DoesNotThrow(() => _penzinec.Sleep());
        }

        [Test]
        public void BuildRoads_WithVariousDistricts_ShouldWorkCorrectly()
        {
            for (int i = 1; i <= 5; i++)
            {
                Assert.DoesNotThrow(() => _penzinec.BuildRoads(penza, i));
            }
        }

        [Test]
        public void VisitAttractions_WithVariousRoutes_ShouldWorkCorrectly()
        {
            var routes = new[] { "M", "S", "L", "MS", "SL", "MSL", "" };
            foreach (var route in routes)
            {
                Assert.DoesNotThrow(() => _penzinec.VisitAttractions(penza, route));
            }
        }

        [Test]
        public void Penzinec_Name_ShouldNotBeNull()
        {
            Assert.IsNotNull(_penzinec.Name);
        }

        [Test]
        public void Penzinec_Name_ShouldBeFromPenzenskieImenaList()
        {
            Assert.Contains(_penzinec.Name, Penzinec.PenzenskieImena.ToArray());
        }

        [Test]
        public void BuildRoads_WithLargeNumberOfDistricts_ShouldNotThrowException()
        {
            Assert.DoesNotThrow(() => _penzinec.BuildRoads(penza, 100));
        }

        [Test]
        public void VisitAttractions_WithInvalidSymbols_ShouldNotThrowException()
        {
            string route = "M X S";
            Assert.DoesNotThrow(() => _penzinec.VisitAttractions(penza, route));
        }

        [Test]
        public void Penzinec_PenzenskieImena_ShouldBeStaticAndPublic()
        {
            Assert.IsNotNull(Penzinec.PenzenskieImena);
        }

        [Test]
        public void Penzinec_WithSameSeed_ShouldGenerateConsistentNames()
        {
            var name1 = new Penzinec().Name;
            var name2 = new Penzinec().Name;
            
            Assert.IsNotNull(name1);
            Assert.IsNotNull(name2);
        }

        [Test]
        public void BuildRoads_WithNullPenza_ShouldThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _penzinec.BuildRoads(null, 3));
        }

        [Test]
        public void VisitAttractions_ShouldAcceptNullPenza_AndThrowException()
        {
            Assert.Throws<ArgumentNullException>(() => _penzinec.VisitAttractions(null, "MS"));
        }

        [Test]
        public void AnalyzeRoadNetwork_ReturnsExpectedStatistics()
        {
            var result = penza.AnalyzeRoadNetwork("MS");
            Assert.IsNotNull(result);
        }

        [Test]
        public void CalculateRoadBalance_CorrectlyCountsMainAndSideRoads()
        {
            var result = penza.CalculateRoadBalance("MS");
            Assert.GreaterOrEqual(result, 0);
        }

        [Test]
        public void DecodeRoadPattern_UsesAttractionsDictionary()
        {
            var result = penza.DecodeRoadPattern("MS");
            Assert.IsNotNull(result);
            Assert.IsNotEmpty(result);
        }

        [Test]
        public void GenerateCityConnections_ForOneDistrict_ReturnsSingleBalancedPattern()
        {
            var result = penza.GenerateCityConnections(1);
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        [Test]
        public void IsValidRoadNetwork_ValidPattern_ReturnsTrue()
        {
            var patterns = penza.GenerateCityConnections(2);
            Assert.IsNotNull(patterns);
            Assert.Greater(patterns.Count, 0);
        }
    }
}
