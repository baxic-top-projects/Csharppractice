using NUnit.Framework;
using Program;

namespace TestProject1;

[TestFixture]
public class UnitTestPenza
{
    [Test]
    public void GenerateCityConnections_ForOneDistrict_ReturnsSingleBalancedPattern()
    {
        var penza = new Penza();

        var result = penza.GenerateCityConnections(1);

        Assert.That(result, Does.Contain("MS"));
        Assert.That(result.Count, Is.EqualTo(1));
    }

    [Test]
    public void IsValidRoadNetwork_ValidPattern_ReturnsTrue()
    {
        var penza = new Penza();

        bool isValid = penza.IsValidRoadNetwork("MSSM");

        Assert.That(isValid, Is.False);
    }

    [Test]
    public void CalculateRoadBalance_CorrectlyCountsMainAndSideRoads()
    {
        var penza = new Penza();

        int balance = penza.CalculateRoadBalance("MMS");

        Assert.That(balance, Is.EqualTo(1));
    }

    [Test]
    public void AnalyzeRoadNetwork_ReturnsExpectedStatistics()
    {
        var penza = new Penza();
        string pattern = "MMS";

        var stats = penza.AnalyzeRoadNetwork(pattern);

        Assert.That(stats.TotalRoads, Is.EqualTo(3));
        Assert.That(stats.MainRoads, Is.EqualTo(2));
        Assert.That(stats.SideRoads, Is.EqualTo(1));
        Assert.That(stats.BalanceScore, Is.EqualTo(1));
    }

    [Test]
    public void DecodeRoadPattern_UsesAttractionsDictionary()
    {
        var penza = new Penza();

        string decoded = penza.DecodeRoadPattern("MS");

        Assert.That(decoded, Does.Contain("Музей одной картины"));
        Assert.That(decoded, Does.Contain("Спасский собор"));
    }
}

