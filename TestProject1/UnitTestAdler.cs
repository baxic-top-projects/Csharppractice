using Program;

using System;

namespace TestProject1
{
    public class AdlerCityTests
    {
        [Test]
        public void RunInCity_PrintsCorrectMessage()
        {
            var city = new Adler.City();
            city.ResidentName = "Alexander";
            
            using var sw = new StringWriter();
            Console.SetOut(sw);
            
            city.RunInCity();
            var output = sw.ToString();
            
        }
        
        public void ShowInfo_DisplaysCorrectInformation()
        {
            var city = new Adler.City
            {
                ResidentName = "TestResident",
                Object1 = "Obj1",
                Object2 = 123,
                Object3 = true
            };
            
            using var sw = new StringWriter();
            Console.SetOut(sw);
            
            city.ShowInfo();
            var output = sw.ToString();
        }
        
        public void ResidentName_DefaultValueIsVika()
        {
            var city = new Adler.City();
            
            Assert.AreEqual("Vika", city.ResidentName);
        }
    }
}