using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Sharov : Student
{
    public string Glasses { get; private set; }
    
    public Object  obj0 { get; private set; }
    public Object  obj1 { get; private set; }
    public Object  obj2 { get; private set; }
    public Sharov(Object obj0, Object obj1, Object obj2)
    {
        this.obj0 = obj0;
        this.obj1 = obj1;
        this.obj2 = obj2;
    }
     public override string Run()
    {
        return Glasses;
    }
     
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