using System;
using System.Collections.Generic;

public class Makhachkalinec
{
    public string Name { get; set; }

    public virtual void Sleep()
    {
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
    }

    public override void Sleep()
    {
    }
}
