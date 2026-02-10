using System.Linq;
using System.Collections.Generic;

namespace Program;

public class Penza
{
    private int[] _populationByYear = { 500000, 510000, 520000, 525000, 530000 };
    
    public bool HasPopulationData(int yearIndex)
    {
        return yearIndex >= 0 && yearIndex < _populationByYear.Length;
    }
    
    public int GetPopulation(int yearIndex)
    {
        if (HasPopulationData(yearIndex))
            return _populationByYear[yearIndex];
        return -1;
    }
    
    public IList<string> GenerateCityRoads(int intersections)
    {
        var result = new List<string>();
        GenerateRoadPatterns(result, "", 0, 0, intersections);
        return result;
    }

    private void GenerateRoadPatterns(List<string> result, string pattern,
                                     int northRoads, int southRoads, int total)
    {
        if (pattern.Length == total * 2)
        {
            result.Add(pattern);
            return;
        }

        // Добавляем северное направление (N)
        if (northRoads < total)
        {
            GenerateRoadPatterns(result, pattern + "N", northRoads + 1, southRoads, total);
        }

        // Добавляем южное направление (S), если есть северные дороги для соединения
        if (southRoads < northRoads)
        {
            GenerateRoadPatterns(result, pattern + "S", northRoads, southRoads + 1, total);
        }
    }
    
    // Дополнительные методы для работы с городом Пенза
    
    public int CountRoadConnections(string roadPattern)
    {
        int connections = 0;
        int balance = 0;
        
        foreach (char direction in roadPattern)
        {
            if (direction == 'N')
                balance++;
            else if (direction == 'S')
                balance--;
            
            if (balance == 0)
                connections++;
        }
        
        return connections;
    }
    
    public double CalculateAveragePopulation()
    {
        if (_populationByYear.Length == 0)
            return 0;
            
        return _populationByYear.Average();
    }
    
    public List<int> GetPopulationGrowth()
    {
        var growth = new List<int>();
        
        for (int i = 1; i < _populationByYear.Length; i++)
        {
            growth.Add(_populationByYear[i] - _populationByYear[i - 1]);
        }
        
        return growth;
    }
    
    public bool IsValidRoadPattern(string pattern)
    {
        int balance = 0;
        
        foreach (char direction in pattern)
        {
            if (direction == 'N')
                balance++;
            else if (direction == 'S')
                balance--;
            else
                return false; // Недопустимый символ
            
            if (balance < 0)
                return false; // Южная дорога без северной
        }
        
        return balance == 0; // Все дороги должны быть соединены
    }
    
    // Метод для генерации всех возможных маршрутов между районами
    public IList<string> GenerateDistrictRoutes(int districts)
    {
        var routes = new List<string>();
        
        // Генерация всех перестановок маршрутов
        GenerateRoutePermutations(routes, "", districts, districts);
        
        return routes;
    }
    
    private void GenerateRoutePermutations(List<string> routes, string current,
                                          int remainingA, int remainingB)
    {
        if (remainingA == 0 && remainingB == 0)
        {
            routes.Add(current);
            return;
        }
        
        if (remainingA > 0)
        {
            GenerateRoutePermutations(routes, current + "A", 
                                     remainingA - 1, remainingB);
        }
        
        if (remainingB > remainingA)
        {
            GenerateRoutePermutations(routes, current + "B",
                                     remainingA, remainingB - 1);
        }
    }
    
    // Метод для подсчета достопримечательностей по районам
    public Dictionary<string, int> GetAttractions()
    {
        return new Dictionary<string, int>
        {
            { "Центральный", 15 },
            { "Заречный", 8 },
            { "Октябрьский", 12 },
            { "Первомайский", 6 },
            { "Ленинский", 10 }
        };
    }
    
    // Метод для проверки возможности постройки мостов
    public IList<string> GenerateBridgePatterns(int bridges)
    {
        var patterns = new List<string>();
        GenerateBridges(patterns, "", bridges, bridges);
        return patterns;
    }
    
    private void GenerateBridges(List<string> patterns, string current,
                                int leftBank, int rightBank)
    {
        if (leftBank == 0 && rightBank == 0)
        {
            patterns.Add(current);
            return;
        }
        
        // Строим мост с левого берега (L)
        if (leftBank > 0)
        {
            GenerateBridges(patterns, current + "L", 
                           leftBank - 1, rightBank);
        }
        
        // Строим мост с правого берега (R), если уже есть мосты с левого
        if (rightBank > leftBank)
        {
            GenerateBridges(patterns, current + "R",
                           leftBank, rightBank - 1);
        }
    }
}