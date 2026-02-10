using System.Text;
using System.Collections.Generic;

namespace Program;

public class Penza
{
    public IList<string> GenerateCityConnections(int districts)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        GenerateConnections(result, sb, districts, districts);
        return result;
    }

    private void GenerateConnections(List<string> result, StringBuilder sb, int mainRoads, int sideRoads)
    {
        // Если все дороги использованы
        if (mainRoads == 0 && sideRoads == 0)
        {
            result.Add(sb.ToString());
            return;
        }

        // Можем построить главную дорогу (M)
        if (mainRoads > 0)
        {
            sb.Append('M');
            GenerateConnections(result, sb, mainRoads - 1, sideRoads);
            sb.Remove(sb.Length - 1, 1); // Откат
        }

        // Можем построить боковую дорогу (S), если есть главные для соединения
        if (sideRoads > mainRoads)
        {
            sb.Append('S');
            GenerateConnections(result, sb, mainRoads, sideRoads - 1);
            sb.Remove(sb.Length - 1, 1); // Откат
        }
    }
    
    // Дополнительные методы для работы с городом Пенза
    
    public int CalculateRoadBalance(string roadPattern)
    {
        int balance = 0;
        foreach (char road in roadPattern)
        {
            if (road == 'M') balance++;
            else if (road == 'S') balance--;
        }
        return balance;
    }
    
    public bool IsValidRoadNetwork(string pattern)
    {
        int balance = 0;
        foreach (char road in pattern)
        {
            if (road == 'M') balance++;
            else if (road == 'S') balance--;
            else return false;
            
            if (balance < 0) return false;
        }
        return balance == 0;
    }
    
    public IList<string> GenerateBridgeCrossings(int bridges)
    {
        var result = new List<string>();
        GenerateBridges(result, new StringBuilder(), bridges, bridges);
        return result;
    }
    
    private void GenerateBridges(List<string> result, StringBuilder sb, 
                                int leftBridges, int rightBridges)
    {
        if (leftBridges == 0 && rightBridges == 0)
        {
            result.Add(sb.ToString());
            return;
        }
        
        if (leftBridges > 0)
        {
            sb.Append('L');
            GenerateBridges(result, sb, leftBridges - 1, rightBridges);
            sb.Remove(sb.Length - 1, 1);
        }
        
        if (rightBridges > leftBridges)
        {
            sb.Append('R');
            GenerateBridges(result, sb, leftBridges, rightBridges - 1);
            sb.Remove(sb.Length - 1, 1);
        }
    }
    
    public IList<string> GenerateDistrictRoutes(int districtPairs)
    {
        var result = new List<string>();
        GenerateDistrictPaths(result, new StringBuilder(), districtPairs, districtPairs);
        return result;
    }
    
    private void GenerateDistrictPaths(List<string> result, StringBuilder sb,
                                      int startDistricts, int endDistricts)
    {
        if (startDistricts == 0 && endDistricts == 0)
        {
            result.Add(sb.ToString());
            return;
        }
        
        if (startDistricts > 0)
        {
            sb.Append('{');
            GenerateDistrictPaths(result, sb, startDistricts - 1, endDistricts);
            sb.Remove(sb.Length - 1, 1);
        }
        
        if (endDistricts > startDistricts)
        {
            sb.Append('}');
            GenerateDistrictPaths(result, sb, startDistricts, endDistricts - 1);
            sb.Remove(sb.Length - 1, 1);
        }
    }
    
    // Методы для работы с достопримечательностями Пензы
    public Dictionary<string, string> GetPenzaAttractions()
    {
        return new Dictionary<string, string>
        {
            { "M", "Музей одной картины" },
            { "S", "Спасский собор" },
            { "L", "Набережная реки Суры" },
            { "R", "Пензенский зоопарк" },
            { "{", "Улица Московская" },
            { "}", "Парк Белинского" }
        };
    }
    
    public string DecodeRoadPattern(string pattern)
    {
        var attractions = GetPenzaAttractions();
        var decoded = new List<string>();
        
        foreach (char symbol in pattern)
        {
            if (attractions.ContainsKey(symbol.ToString()))
            {
                decoded.Add(attractions[symbol.ToString()]);
            }
        }
        
        return string.Join(" → ", decoded);
    }
    
    // Статистика по дорожным сетям
    public RoadStatistics AnalyzeRoadNetwork(string pattern)
    {
        return new RoadStatistics
        {
            TotalRoads = pattern.Length,
            MainRoads = pattern.Count(c => c == 'M'),
            SideRoads = pattern.Count(c => c == 'S'),
            IsBalanced = IsValidRoadNetwork(pattern),
            BalanceScore = CalculateRoadBalance(pattern)
        };
    }
    
    public class RoadStatistics
    {
        public int TotalRoads { get; set; }
        public int MainRoads { get; set; }
        public int SideRoads { get; set; }
        public bool IsBalanced { get; set; }
        public int BalanceScore { get; set; }
        
        public override string ToString()
        {
            return $"Дорог: {TotalRoads}, Главных: {MainRoads}, Боковых: {SideRoads}, " +
                   $"Сбалансировано: {IsBalanced}, Баланс: {BalanceScore}";
        }
    }
    
    // Генерация маршрутов общественного транспорта
    public IList<string> GenerateTransportRoutes(int stops)
    {
        var result = new List<string>();
        GenerateTransportPaths(result, new StringBuilder(), stops, stops, stops);
        return result;
    }
    
    private void GenerateTransportPaths(List<string> result, StringBuilder sb,
                                       int busStops, int tramStops, int totalStops)
    {
        if (busStops == 0 && tramStops == 0 && totalStops == 0)
        {
            result.Add(sb.ToString());
            return;
        }
        
        // Автобусная остановка (A)
        if (busStops > 0)
        {
            sb.Append('A');
            GenerateTransportPaths(result, sb, busStops - 1, tramStops, totalStops - 1);
            sb.Remove(sb.Length - 1, 1);
        }
        
        // Трамвайная остановка (T) - должна следовать за автобусной
        if (tramStops > busStops)
        {
            sb.Append('T');
            GenerateTransportPaths(result, sb, busStops, tramStops - 1, totalStops - 1);
            sb.Remove(sb.Length - 1, 1);
        }
    }
    
    // Проверка связности районов
    public bool CheckDistrictConnectivity(string pattern)
    {
        int depth = 0;
        int maxDepth = 0;
        
        foreach (char c in pattern)
        {
            if (c == '{') 
            {
                depth++;
                maxDepth = Math.Max(maxDepth, depth);
            }
            else if (c == '}') 
            {
                depth--;
            }
            
            if (depth < 0) return false;
        }
        
        return depth == 0 && maxDepth > 0;
    }
    
    // Генерация пешеходных маршрутов
    public IList<string> GenerateWalkingPaths(int parks, int squares)
    {
        var result = new List<string>();
        GenerateWalks(result, new StringBuilder(), parks, squares);
        return result;
    }
    
    private void GenerateWalks(List<string> result, StringBuilder sb,
                              int parksRemaining, int squaresRemaining)
    {
        if (parksRemaining == 0 && squaresRemaining == 0)
        {
            result.Add(sb.ToString());
            return;
        }
        
        // Прогулка по парку (P)
        if (parksRemaining > 0)
        {
            sb.Append('P');
            GenerateWalks(result, sb, parksRemaining - 1, squaresRemaining);
            sb.Remove(sb.Length - 1, 1);
        }
        
        // Прогулка по площади (Q) - должна чередоваться с парками
        if (squaresRemaining > parksRemaining)
        {
            sb.Append('Q');
            GenerateWalks(result, sb, parksRemaining, squaresRemaining - 1);
            sb.Remove(sb.Length - 1, 1);
        }
    }
}