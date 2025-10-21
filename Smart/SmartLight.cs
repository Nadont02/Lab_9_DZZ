using Newtonsoft.Json;
internal class SmartLight
    {
    public event Action<bool> On;
    public bool IsOn { get; set; }
    public int Brightness { get; set; } = 100;
    public void Toggle()
    {
        IsOn = !IsOn;
        On?.Invoke(IsOn);
    }
    public string ToJson()
    {
        return JsonConvert.SerializeObject(this, Formatting.Indented);
    }
    public static SmartLight FromJson(string json)
    {
        return JsonConvert.DeserializeObject<SmartLight>(json)!;
    }
}

