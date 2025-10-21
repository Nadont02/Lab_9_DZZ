static void PrintLength(string? input)
{
    if (input is null)
    {
        Console.WriteLine("Строка отсутствует (значение null).");
    }
    else
    {
        Console.WriteLine($"Длина строки: {input.Length}");
    }
}

PrintLength("Привет, мир!");
PrintLength(null);

