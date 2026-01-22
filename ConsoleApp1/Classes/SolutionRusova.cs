namespace Program;

public class SolutionRusova
{
    public class Solution {
        public bool IsValid(string s) {
            // Стек для хранения открывающих скобок
            Stack<char> stack = new Stack<char>();
        
            // Словарь для сопоставления закрывающих и открывающих скобок
            Dictionary<char, char> bracketPairs = new Dictionary<char, char> {
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };
        
            // Проходим по всем символам строки
            foreach (char c in s) {
                // Если это закрывающая скобка
                if (bracketPairs.ContainsKey(c)) {
                    // Проверяем, есть ли соответствующая открывающая скобка на вершине стека
                    char top = stack.Count > 0 ? stack.Pop() : '#';
                
                    // Если скобка не соответствует ожидаемой
                    if (top != bracketPairs[c]) {
                        return false;
                    }
                } 
                // Если это открывающая скобка
                else {
                    stack.Push(c);
                }
            }
        
            // Строка валидна, если стек пуст
            return stack.Count == 0;
        }
    }
}