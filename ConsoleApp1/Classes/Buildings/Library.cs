using System.Collections.Generic;
using System.Text;

namespace Program;

public class Library
{
    private List<string> books = new List<string>();
    
    public string AddBook(string title)
    {
        books.Add(title);
        return $"Book '{title}' added to library";
    }
    
    public string RemoveBook(string title)
    {
        if (books.Contains(title))
        {
            books.Remove(title);
            return $"Book '{title}' removed from library";
        }
        return $"Book '{title}' not found";
    }
    
    public int CountBooks()
    {
        return books.Count;
    }
    
    public string ListAllBooks()
    {
        if (books.Count == 0)
            return "Library is empty";
        
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Books in library:");
        for (int i = 0; i < books.Count; i++)
        {
            sb.AppendLine($"{i + 1}. {books[i]}");
        }
        return sb.ToString().Trim();
    }
    
    public string IntToBinary(int num)
    {
        return Convert.ToString(num, 2);
    }
}