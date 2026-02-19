using Program;
namespace TestProject1
{
    [TestFixture]
    public class SeloZelenoeTests
    {
        private Piter zelenoe;
        
        [SetUp]
        public void Setup()
        {
            // Инициализация объекта перед каждым тестом
            zelenoe = new Piter("Зелёное", 5000, 15.5, 1200);
        }

        [Test]
        public void IzmNaselenie_PositiveDelta_IncreasesNaselenie()
        {
            // Arrange
            int initialNaselenie = zelenoe.Naselenie;
            int delta = 100;
            
            // Act
            zelenoe.IzmNaselenie(delta);
            
            // Assert
            Assert.AreEqual(initialNaselenie + delta, zelenoe.Naselenie);
        }

        [Test]
        public void IzmNaselenie_NegativeDeltaMoreThanNaselenie_SetsNaselenieToZero()
        {
            // Arrange
            int delta = -6000; // Больше чем население (5000)
            
            // Act
            zelenoe.IzmNaselenie(delta);
            
            // Assert
            Assert.AreEqual(0, zelenoe.Naselenie);
        }

        [Test]
        public void IzmPloshad_PositiveDelta_IncreasesPloshad()
        {
            // Arrange
            double initialPloshad = zelenoe.Ploshad;
            double delta = 2.5;
            
            // Act
            zelenoe.IzmPloshad(delta);
            
            // Assert
            Assert.AreEqual(initialPloshad + delta, zelenoe.Ploshad);
        }

        [Test]
        public void IzmPloshad_NegativeDeltaMoreThanPloshad_SetsPloshadToZero()
        {
            // Arrange
            double delta = -20.0; // Больше чем площадь (15.5)
            
            // Act
            zelenoe.IzmPloshad(delta);
            
            // Assert
            Assert.AreEqual(0, zelenoe.Ploshad);
        }

        [Test]
        public void IzmKolichestvoDomov_PositiveDelta_IncreasesKolichestvoDomov()
        {
            // Arrange
            int initialDomov = zelenoe.KolichestvoDomov;
            int delta = 50;
            
            // Act
            zelenoe.IzmKolichestvoDomov(delta);
            
            // Assert
            Assert.AreEqual(initialDomov + delta, zelenoe.KolichestvoDomov);
        }

        [Test]
        public void IzmKolichestvoDomov_NegativeDeltaMoreThanDomov_SetsKolichestvoDomovToZero()
        {
            // Arrange
            int delta = -1500; // Больше чем количество домов (1200)
            
            // Act
            zelenoe.IzmKolichestvoDomov(delta);
            
            // Assert
            Assert.AreEqual(0, zelenoe.KolichestvoDomov);
        }

        [Test]
        public void PlotnostNaseleniya_ValidData_ReturnsCorrectValue()
        {
            // Arrange
            int naselenie = 5000;
            double ploshad = 15.5;
            double expectedDensity = naselenie / ploshad;
            
            // Act
            double actualDensity = zelenoe.PlotnostNaseleniya();
            
            // Assert
            Assert.AreEqual(expectedDensity, actualDensity);
        }

        [Test]
        public void PlotnostNaseleniya_ZeroPloshad_ReturnsZero()
        {
            // Arrange
            zelenoe.Ploshad = 0;
            
            // Act
            double density = zelenoe.PlotnostNaseleniya();
            
            // Assert
            Assert.AreEqual(0, density);
        }

        [Test]
        public void VuvodInfo_DoesNotThrowException()
        {
            // Assert
            Console.SetOut(TextWriter.Null);
            Assert.DoesNotThrow(() => zelenoe.VuvodInfo());
        }

        [Test]
        public void Constructor_WithParameters_SetsPropertiesCorrectly()
        {
            // Arrange
            string nazvanie = "Новое Село";
            int naselenie = 3000;
            double ploshad = 10.0;
            int domov = 800;
            
            // Act
            var selo = new Piter(nazvanie, naselenie, ploshad, domov);
            
            // Assert
            Assert.AreEqual(nazvanie, selo.Nazvanie);
            Assert.AreEqual(naselenie, selo.Naselenie);
            Assert.AreEqual(ploshad, selo.Ploshad);
            Assert.AreEqual(domov, selo.KolichestvoDomov);
        }

        [Test]
        public void DefaultConstructor_SetsDefaultName()
        {
            // Act
            var selo = new Piter();
            
            // Assert
            Assert.AreEqual("Зелёное", selo.Nazvanie);
        }
    }
}