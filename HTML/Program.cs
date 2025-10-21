using HtmlAgilityPack;

class Program
{
    static void Main()
    {
        HtmlWeb web = new HtmlWeb();


        HtmlDocument doc = web.Load("https://animego.me/anime/mag-vody-2846");

        var titleNode = doc.DocumentNode.SelectSingleNode("//title");

        string title = titleNode.InnerText;

        Console.WriteLine($"Заголовок страницы: {title}");
    }
}