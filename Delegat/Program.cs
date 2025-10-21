
class Program
{
    public delegate void VisibleText(string message);
    static void Main(string[] args)
    {
        VisibleText text = ShowMessage;
        text("Привет от студентов!");
    }

    static void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }
}
