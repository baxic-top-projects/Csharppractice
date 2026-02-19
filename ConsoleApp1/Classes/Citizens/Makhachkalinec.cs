using System;
using System.Collections.Generic;

public class Makhachkalinec
{
    public string Name { get; set; }

    public virtual void Sleep()
    {
        Console.WriteLine("Гражданин спит");
    }
}

public class Makhachkalin : Makhachkalinec
{
    public Makhachkalin()
    {
        this.Name = "Низам";
    }

    public void AnswerQuestion()
    {
        Console.WriteLine("Существуют ли летающие хинкали?");
        Console.WriteLine("Существуют, так же как и Сургут");
    }

    public override void Sleep()
    {
        Console.WriteLine("Махачкалинец спит");
    }
}
