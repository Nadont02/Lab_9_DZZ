using Newtonsoft.Json;

class Program
{
    static void Main(string[] args)
    {
        SmartLight lamp = new SmartLight();
        lamp.On += isOn =>Console.WriteLine(isOn ? "Свет включён" : "Свет выключен");
        lamp.Toggle();
        lamp.Toggle();
        lamp.Toggle();
        string json = lamp.ToJson();
        Console.WriteLine("\n В JSON ");
        Console.WriteLine(json);
        SmartLight Lamp = SmartLight.FromJson(json);
        Console.WriteLine($"\n Из JSON ");
        Console.WriteLine($"Включена: {Lamp.IsOn}, Яркость: {Lamp.Brightness}");
    }
}
