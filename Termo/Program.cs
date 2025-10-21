class Program
{
    static void Main()
    {
        // Создаём экземпляр термометра
        Temperature thermometer = new Temperature();

        // Подписываемся на событие
        thermometer.Temp += () =>
        {
            Console.WriteLine("Внимание! Температура превышает 100°C!");
        };

        thermometer.Measure(80);
        thermometer.Measure(105);
        thermometer.Measure(95);
    }
}
