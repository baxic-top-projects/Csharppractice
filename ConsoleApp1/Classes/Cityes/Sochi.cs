using System.Text;
using System.Collections.Generic;

namespace Program;

public class Sochi
{
    protected Citizen cit = new Sochinec();
    // Основной метод для игры "Жизнь"
    public int[][] NextGeneration(int[][] currentState)
    {
        if (currentState == null || currentState.Length == 0)
            return new int[0][];
        
        int rows = currentState.Length;
        int cols = currentState[0].Length;
        var nextState = new int[rows][];
        
        for (int i = 0; i < rows; i++)
        {
            nextState[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = CountLiveNeighbors(currentState, i, j, rows, cols);
                nextState[i][j] = GetNextCellState(currentState[i][j], liveNeighbors);
            }
        }
        
        return nextState;
    }
    
    private int CountLiveNeighbors(int[][] board, int row, int col, int rows, int cols)
    {
        int count = 0;
        
        for (int di = -1; di <= 1; di++)
        {
            for (int dj = -1; dj <= 1; dj++)
            {
                if (di == 0 && dj == 0) continue;
                
                int ni = row + di;
                int nj = col + dj;
                
                if (ni >= 0 && ni < rows && nj >= 0 && nj < cols)
                {
                    count += board[ni][nj];
                }
            }
        }
        
        return count;
    }
    
    private int GetNextCellState(int currentState, int liveNeighbors)
    {
        // Правила игры "Жизнь"
        if (currentState == 1)
        {
            // Живая клетка
            return (liveNeighbors == 2 || liveNeighbors == 3) ? 1 : 0;
        }
        else
        {
            // Мертвая клетка
            return liveNeighbors == 3 ? 1 : 0;
        }
    }
    
    // Генерация всех возможных паттернов для заданного размера поля
    public IList<string> GenerateLifePatterns(int width, int height)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        int totalCells = width * height;
        
        GeneratePatterns(result, sb, totalCells, 0);
        return result;
    }
    
    private void GeneratePatterns(List<string> result, StringBuilder sb, int totalCells, int position)
    {
        if (position == totalCells)
        {
            result.Add(sb.ToString());
            return;
        }
        
        // Мертвая клетка
        sb.Append('0');
        GeneratePatterns(result, sb, totalCells, position + 1);
        sb.Remove(sb.Length - 1, 1);
        
        // Живая клетка
        sb.Append('1');
        GeneratePatterns(result, sb, totalCells, position + 1);
        sb.Remove(sb.Length - 1, 1);
    }
    
    // Генерация всех возможных глайдеров
    public IList<string> GenerateGliders()
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        GenerateGliderPatterns(result, sb, 9, 0); // 3x3 = 9 клеток
        return result;
    }
    
    private void GenerateGliderPatterns(List<string> result, StringBuilder sb, int totalCells, int position)
    {
        if (position == totalCells)
        {
            if (IsValidGlider(sb.ToString()))
            {
                result.Add(sb.ToString());
            }
            return;
        }
        
        sb.Append('0');
        GenerateGliderPatterns(result, sb, totalCells, position + 1);
        sb.Remove(sb.Length - 1, 1);
        
        sb.Append('1');
        GenerateGliderPatterns(result, sb, totalCells, position + 1);
        sb.Remove(sb.Length - 1, 1);
    }
    
    private bool IsValidGlider(string pattern)
    {
        // Проверка, является ли паттерн глайдером
        int liveCells = pattern.Count(c => c == '1');
        
        if (liveCells != 5) return false; // Классический глайдер имеет 5 живых клеток
        
        // Проверяем специфическую форму глайдера
        // [0,1,0]
        // [0,0,1]
        // [1,1,1]
        char[,] grid = new char[3, 3];
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                grid[i, j] = pattern[i * 3 + j];
            }
        }
        
        // Проверяем все 4 ориентации глайдера
        return IsGliderOrientation(grid) || 
               IsGliderOrientation(RotateClockwise(grid)) ||
               IsGliderOrientation(RotateClockwise(RotateClockwise(grid))) ||
               IsGliderOrientation(RotateClockwise(RotateClockwise(RotateClockwise(grid))));
    }
    
    private bool IsGliderOrientation(char[,] grid)
    {
        // Проверка конкретной ориентации глайдера
        return grid[0, 1] == '1' &&  // Верхний центр
               grid[1, 2] == '1' &&  // Средний правый
               grid[2, 0] == '1' &&  // Нижний левый
               grid[2, 1] == '1' &&  // Нижний центр
               grid[2, 2] == '1';     // Нижний правый
    }
    
    private char[,] RotateClockwise(char[,] grid)
    {
        int size = 3;
        char[,] rotated = new char[size, size];
        
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                rotated[j, size - 1 - i] = grid[i, j];
            }
        }
        
        return rotated;
    }
    
    // Генерация стабильных структур (блоки, ульи, и т.д.)
    public IList<string> GenerateStablePatterns(int size)
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        GenerateStable(result, sb, size * size, 0, size);
        return result;
    }
    
    private void GenerateStable(List<string> result, StringBuilder sb, int totalCells, int position, int size)
    {
        if (position == totalCells)
        {
            string pattern = sb.ToString();
            if (IsStablePattern(pattern, size))
            {
                result.Add(pattern);
            }
            return;
        }
        
        sb.Append('0');
        GenerateStable(result, sb, totalCells, position + 1, size);
        sb.Remove(sb.Length - 1, 1);
        
        sb.Append('1');
        GenerateStable(result, sb, totalCells, position + 1, size);
        sb.Remove(sb.Length - 1, 1);
    }
    
    private bool IsStablePattern(string pattern, int size)
    {
        // Проверка на стабильность (паттерн не меняется в следующем поколении)
        int[][] board = new int[size][];
        for (int i = 0; i < size; i++)
        {
            board[i] = new int[size];
            for (int j = 0; j < size; j++)
            {
                board[i][j] = pattern[i * size + j] - '0';
            }
        }
        
        var nextState = NextGeneration(board);
        
        // Сравниваем с исходным состоянием
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if (board[i][j] != nextState[i][j])
                    return false;
            }
        }
        
        return true;
    }
    
    // Словарь известных паттернов Сочи
    public Dictionary<string, string> GetSochiPatterns()
    {
        return new Dictionary<string, string>
        {
            { "B", "Блок (квадрат 2x2)" },
            { "G", "Глайдер" },
            { "P", "Пульсар" },
            { "H", "Планер" },
            { "U", "Улей" },
            { "S", "Мигалка (Blinker)" },
            { "T", "Корабль (Spaceship)" }
        };
    }
    
    // Декодирование паттерна в название
    public string DecodePattern(string pattern)
    {
        var patterns = GetSochiPatterns();
        var decoded = new List<string>();
        
        foreach (char symbol in pattern)
        {
            if (patterns.ContainsKey(symbol.ToString()))
            {
                decoded.Add(patterns[symbol.ToString()]);
            }
        }
        
        return string.Join(" + ", decoded);
    }
    
    // Статистика по поколению
    public GenerationStatistics AnalyzeGeneration(int[][] board)
    {
        return new GenerationStatistics
        {
            Rows = board.Length,
            Cols = board[0].Length,
            LiveCells = CountLiveCells(board),
            DeadCells = board.Length * board[0].Length - CountLiveCells(board),
            LiveDensity = (double)CountLiveCells(board) / (board.Length * board[0].Length)
        };
    }
    
    private int CountLiveCells(int[][] board)
    {
        int count = 0;
        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                count += board[i][j];
            }
        }
        return count;
    }
    
    public class GenerationStatistics
    {
        public int Rows { get; set; }
        public int Cols { get; set; }
        public int LiveCells { get; set; }
        public int DeadCells { get; set; }
        public double LiveDensity { get; set; }
        
        public override string ToString()
        {
            return $"Поле: {Rows}×{Cols}, Живых: {LiveCells}, Мертвых: {DeadCells}, " +
                   $"Плотность: {LiveDensity:P2}";
        }
    }
    
    // Генерация эволюции нескольких поколений
    public IList<int[][]> SimulateEvolution(int[][] initialState, int generations)
    {
        var evolution = new List<int[][]>();
        var currentState = initialState;
        
        evolution.Add(CopyBoard(currentState));
        
        for (int g = 0; g < generations; g++)
        {
            currentState = NextGeneration(currentState);
            evolution.Add(CopyBoard(currentState));
        }
        
        return evolution;
    }
    
    private int[][] CopyBoard(int[][] board)
    {
        int rows = board.Length;
        int cols = board[0].Length;
        var copy = new int[rows][];
        
        for (int i = 0; i < rows; i++)
        {
            copy[i] = new int[cols];
            Array.Copy(board[i], copy[i], cols);
        }
        
        return copy;
    }
    
    // Проверка на цикличность паттерна
    public bool IsOscillator(int[][] pattern, out int period)
    {
        period = 0;
        var current = CopyBoard(pattern);
        var seen = new Dictionary<string, int>();
        
        for (int gen = 0; gen < 100; gen++)
        {
            string state = BoardToString(current);
            
            if (seen.ContainsKey(state))
            {
                period = gen - seen[state];
                // Считаем осциллятором только, если период > 1.
                if (period > 1)
                {
                    return true;
                }
                else
                {
                    period = 0;
                    return false;
                }
            }
            
            seen[state] = gen;
            current = NextGeneration(current);
        }
        
        return false;
    }
    
    private string BoardToString(int[][] board)
    {
        var sb = new StringBuilder();
        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                sb.Append(board[i][j]);
            }
        }
        return sb.ToString();
    }
    
    // Генерация случайного поля
    public int[][] GenerateRandomBoard(int rows, int cols, double liveProbability = 0.3)
    {
        var random = new Random();
        var board = new int[rows][];
        
        for (int i = 0; i < rows; i++)
        {
            board[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                board[i][j] = random.NextDouble() < liveProbability ? 1 : 0;
            }
        }
        
        return board;
    }
    
    // Поиск устойчивых структур на поле
    public IList<(int x, int y, string type)> FindPatterns(int[][] board)
    {
        var patterns = new List<(int x, int y, string type)>();
        var patternsDict = GetSochiPatterns();
        
        // Поиск блоков 2x2
        for (int i = 0; i < board.Length - 1; i++)
        {
            for (int j = 0; j < board[i].Length - 1; j++)
            {
                if (board[i][j] == 1 && board[i][j + 1] == 1 &&
                    board[i + 1][j] == 1 && board[i + 1][j + 1] == 1)
                {
                    patterns.Add((i, j, "B"));
                }
            }
        }
        
        return patterns;
    }
    
    // Визуализация поля в строку
    public string RenderBoard(int[][] board)
    {
        var sb = new StringBuilder();
        
        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                sb.Append(board[i][j] == 1 ? '█' : '·');
            }
            if (i < board.Length - 1)
                sb.Append('\n');
        }
        
        return sb.ToString();
    }
    
    public void UseASochinec()
    {
        Console.WriteLine($"Житель Сочи: {cit.Name}");
        cit.Sleep();
    }

    
    /// <summary>Сравнивает две версии через адлерца (метод CompareVersion у Adlerec).</summary>
    /// <returns>-1 если version1 меньше, 0 если равны, 1 если version1 больше</returns>
    public int CompareVersionsViaSochinec(string version1, string version2)
    {
        if (cit is Sochinec sochinec)
            return sochinec.CompareVersion(version1, version2);
        return 0;
    }
}