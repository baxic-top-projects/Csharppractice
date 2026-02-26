using Program;
namespace TestProject1
{
    [TestFixture]
    public class FloorTests
    {
        [Test]
        public void Constructor_SetsNumberCorrectly()
        {
            // Arrange
            int expectedNumber = 42;

            // Act
            var floor = new Floor(expectedNumber); // Теперь работает

            // Assert
            Assert.That(floor.Number, Is.EqualTo(expectedNumber));
        }

        [Test]
        public void Constructor_InitializesEmptyTenantsList()
        {
            // Act
            var floor = new Floor(1);

            // Assert
            Assert.That(floor.Tenants, Is.Not.Null);
            Assert.That(floor.Tenants, Is.Empty);
        }

        [Test]
        public void IsOccupied_WhenNoTenants_ReturnsFalse()
        {
            // Arrange
            var floor = new Floor(1);

            // Act & Assert
            Assert.That(floor.IsOccupied, Is.False);
        }

        [Test]
        public void IsOccupied_WhenHasTenants_ReturnsTrue()
        {
            // Arrange
            var floor = new Floor(1);
            floor.AddTenant("Test Tenant");

            // Act & Assert
            Assert.That(floor.IsOccupied, Is.True);
        }

        [Test]
        public void AddTenant_AddsTenantToList()
        {
            // Arrange
            var floor = new Floor(1);
            string tenantName = "Test Company";

            // Act
            floor.AddTenant(tenantName);

            // Assert
            Assert.That(floor.Tenants, Does.Contain(tenantName));
            Assert.That(floor.Tenants.Count, Is.EqualTo(1));
        }


        [TestFixture]
        public class TowerTests
        {
            [Test]
            public void Constructor_SetsNameCorrectly()
            {
                // Arrange
                string expectedName = "Северная башня";

                // Act
                var tower = new Tower(expectedName, 10); // Теперь работает

                // Assert
                Assert.That(tower.Name, Is.EqualTo(expectedName));
            }

            [Test]
            public void Constructor_CreatesCorrectNumberOfFloors()
            {
                // Arrange
                int expectedFloors = 110;

                // Act
                var tower = new Tower("Тестовая башня", expectedFloors);

                // Assert
                Assert.That(tower.TotalFloors, Is.EqualTo(expectedFloors));
                Assert.That(tower.Floors.Count, Is.EqualTo(expectedFloors));
            }

            [Test]
            public void Constructor_FloorsHaveCorrectNumbers()
            {
                // Arrange
                int numberOfFloors = 5;

                // Act
                var tower = new Tower("Тестовая башня", numberOfFloors);

                // Assert
                for (int i = 1; i <= numberOfFloors; i++)
                {
                    Assert.That(tower.Floors[i - 1].Number, Is.EqualTo(i));
                }
            }

            [Test]
            public void GetFloor_WithValidNumber_ReturnsCorrectFloor()
            {
                // Arrange
                var tower = new Tower("Тестовая башня", 100);

                // Act
                var floor = tower.GetFloor(50);

                // Assert
                Assert.That(floor, Is.Not.Null);
                Assert.That(floor.Number, Is.EqualTo(50));
            }

            [Test]
            public void GetFloor_WithInvalidNumber_ReturnsNull()
            {
                // Arrange
                var tower = new Tower("Тестовая башня", 100);

                // Act
                var floor = tower.GetFloor(200);

                // Assert
                Assert.That(floor, Is.Null);
            }

            [Test]
            public void OccupiedFloors_WhenNoTenants_ReturnsZero()
            {
                // Arrange
                var tower = new Tower("Тестовая башня", 10);

                // Act & Assert
                Assert.That(tower.OccupiedFloors, Is.EqualTo(0));
            }

            [Test]
            public void OccupiedFloors_AfterAddingTenants_ReturnsCorrectCount()
            {
                // Arrange
                var tower = new Tower("Тестовая башня", 10);

                // Act
                tower.GetFloor(1).AddTenant("Компания 1");
                tower.GetFloor(3).AddTenant("Компания 2");
                tower.GetFloor(5).AddTenant("Компания 3");

                // Assert
                Assert.That(tower.OccupiedFloors, Is.EqualTo(3));
            }
        }
    }
}