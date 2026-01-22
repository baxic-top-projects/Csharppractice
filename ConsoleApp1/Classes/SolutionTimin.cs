namespace Program;


public class SolutionTimin{
    public int LengthOfLastWord(string s) {
        int i = s.Length - 1;
        
        // Пропускаем пробелы в конце
        while (i >= 0 && s[i] == ' ') {
            i--;
        }
        
        // Подсчитываем длину последнего слова
        int length = 0;
        while (i >= 0 && s[i] != ' ') {
            length++;
            i--;
        }
        
        return length;
    }
}

