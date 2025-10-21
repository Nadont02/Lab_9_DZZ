public class Temperature
{
    public event Action Temp;
    public void Measure(int value)
    {
        Console.WriteLine($"Температура: {value}°C");
        if (value > 100)
        {
            Temp?.Invoke();
        }
    }
}

