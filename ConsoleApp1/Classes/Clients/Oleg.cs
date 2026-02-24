using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Program;

[JsonObject(MemberSerialization.OptIn)]
public class OlegClient
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("full_name")]
    public string Name { get; set; }

    [JsonProperty("email_address")]
    [JsonRequired]
    public string Email { get; set; }

    [JsonIgnore]
    public string Password { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public Role Role { get; set; }

    [JsonProperty("solution")]
    public Solution Solution { get; set; }
}

public class Solution
{
    public string ReverseWords(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        
        char[] chars = s.ToCharArray();
        int n = chars.Length;
        
        Reverse(chars, 0, n - 1);
        
        int start = 0;
        int end = 0;
        int currentIndex = 0;
        
        while (start < n)
        {
            while (start < n && chars[start] == ' ')
            {
                start++;
            }
            
            if (start >= n) break;
            
            end = start;
            while (end < n && chars[end] != ' ')
            {
                end++;
            }
            
            Reverse(chars, start, end - 1);
            
            if (currentIndex > 0)
            {
                chars[currentIndex++] = ' ';
            }
            
            for (int i = start; i < end; i++)
            {
                chars[currentIndex++] = chars[i];
            }
            
            start = end;
        }
        
        return new string(chars, 0, currentIndex);
    }
    
    private void Reverse(char[] chars, int left, int right)
    {
        while (left < right)
        {
            char temp = chars[left];
            chars[left] = chars[right];
            chars[right] = temp;
            left++;
            right--;
        }
    }
}
