public class DocumentWorker
{

    public string _password;
    public string pass = "Default";

    public DocumentWorker(string password)
    {
        _password = password;
    }
    #region Методы
    public virtual void OpenDocument()
    {
        Console.WriteLine("Документ открыт");
    }
    public virtual void EditDocument()
    {
        Console.WriteLine("Редактирование документа доступно в версии Pro");
    }
    public virtual void SaveDocument()
    {
        Console.WriteLine("Сохранение документа доступно в версии Pro");
    }

    public virtual void Operations()
    {
        this.OpenDocument();
        this.EditDocument();
        this.SaveDocument();
    }
    #endregion
}

public class ProDocumentWorker : DocumentWorker
{
    private string _proKey = "34567";

    public ProDocumentWorker(string password) : base(password)
    {
        if (password == _proKey)
        {
            //Console.WriteLine("Получен доступ к Версии Про");
            this.pass = "PRO";
        }
    }
    #region Методы
    public override void EditDocument()
    {
        Console.WriteLine("Документ отредактирован.");
    }
    public override void SaveDocument()
    {
        Console.WriteLine("Документ сохранен в старом формате, сохранение в остальных форматах доступно в версии Expert");
    }

    public override void Operations()
    {
        base.OpenDocument();
        this.EditDocument();
        this.SaveDocument();
    }
    #endregion

}

public class ExpertDocumentWorker : ProDocumentWorker
{
    private string _expertKey = "56790";

    public ExpertDocumentWorker(string password) : base(password)
    {
        if (password == _expertKey)
        {
            //Console.WriteLine("Получен доступ к Версии Expert");
            this.pass = "Expert";
        }

    }

    public override void SaveDocument()
    {
        Console.WriteLine("Документ сохранён в новом формате.");
    }

    public override void Operations()
    {
        base.OpenDocument();
        base.EditDocument();
        this.SaveDocument();
    }
}

public class Program
{
    public static void Main()
    {
        string Password = Console.ReadLine();

        ExpertDocumentWorker ExpWorker = new(Password);
        switch (ExpWorker.pass)
        {
            case "Expert":
                ExpWorker.Operations(); break;
            case "PRO":
                ProDocumentWorker ProWorker = new(Password);
                ProWorker.Operations(); break;
            case "Default":
                DocumentWorker DefaultWorker = new(Password);
                DefaultWorker.Operations(); break;
        }
    }
}