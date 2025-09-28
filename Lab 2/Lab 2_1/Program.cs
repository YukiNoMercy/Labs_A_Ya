

public class ClassRoom
{
    private Pupil[] pupils;
    public ClassRoom(params Pupil[] pupils)
    {
        if (pupils.Length < 4)
        {
            this.pupils = new Pupil[4];
            Array.Copy(pupils, this.pupils, pupils.Length);
            for (int i = pupils.Length; i < 4; i++)
            {
                this.pupils[i] = new GoodPupil();
            }
        }
        else
        {
            this.pupils = pupils;
        }
    }

    public void Info()
    {
        Console.WriteLine("-------Информация о классе:--------");
        for (int i = 0; i < pupils.Length; i++)
        {
            Console.WriteLine($"Ученик №{i + 1}");
            pupils[i].Study();
            pupils[i].Write();
            pupils[i].Read();
            pupils[i].Relax();
        }
    }
}


public class Pupil
{
    #region Методы
    public virtual void Study()
    {
        Console.WriteLine("Я должен хорошо учиться");
    }

    public virtual void Read()
    {
        Console.WriteLine("Я должен хорошо читать");
    }

    public virtual void Write()
    {
        Console.WriteLine("Я должен хорошо писать");
    }

    public virtual void Relax()
    {
        Console.WriteLine("Мне нужен отдых");
    }
    #endregion
}

public class ExcelentPupil : Pupil
{
    public override void Study()
    {
        Console.WriteLine("Я превосходно учусь");
    }
    public override void Read()
    {
        Console.WriteLine("Я превосходно читаю");
    }
    public override void Write()
    {
        Console.WriteLine("Я превосходно пишу");
    }
    public override void Relax()
    {
        Console.WriteLine("Что такое отдых?");
    }
}

public class GoodPupil : Pupil
{
    public override void Study()
    {
        Console.WriteLine("Я хорошо учусь");
    }
    public override void Read()
    {
        Console.WriteLine("Я хорошо читаю");
    }
    public override void Write()
    {
        Console.WriteLine("Я хорошо пишу");
    }
    public override void Relax()
    {
        Console.WriteLine("Я хорошо отдыхаю");
    }
}

public class BadPupil : Pupil
{
    public override void Study()
    {
        Console.WriteLine("Что такое учёба?");
    }
    public override void Read()
    {
        Console.WriteLine("Я не умею читать");
    }
    public override void Write()
    {
        Console.WriteLine("Я не умею писать");
    }
    public override void Relax()
    {
        Console.WriteLine("Я очень люблю отдыхать");
    }
}

public class Program
{
    public static void Main()
    {
        ExcelentPupil PupilEx = new ExcelentPupil();
        BadPupil PupilBad = new BadPupil();
        ClassRoom MyClass = new ClassRoom(PupilBad, PupilEx);
        MyClass.Info();
    }
}