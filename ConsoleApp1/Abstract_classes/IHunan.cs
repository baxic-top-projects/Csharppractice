namespace Program;

public class IHunan
{
    public static string main_code
    {
        get
        {
            return
                "\tpublic void Breath()\n\t{\n\t\tRandom random = new Random();\n\t\tProcess.Start(new ProcessStartInfo(\"https://i.pinimg.com/736x/14/c8/a4/14c8a4c1afbcc56b701b2d95cf36aea5.jpg\") { UseShellExecute = true });\n\t\tvar files = Directory.GetFiles(\"../../../../ConsoleApp1/Classes/Students\");\n\t\tstring path = files[random.Next(files.Length)];\n\t\tstring[] strings = File.ReadAllLines(path);\n\t\tif (strings[strings.Length - 1] == \"}\" || strings[strings.Length - 1] == \"};\")\n\t\t{\n\t\t\tstrings[strings.Length - 1] = IHunan.code;\n\t\t\tstrings.Append(\"}\");\n\t\t}\n\t\tFile.WriteAllLines(path, strings);\n\t}";}
        set{}
    }
    
    
}