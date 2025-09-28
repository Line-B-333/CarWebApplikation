namespace CarASP.Models;

public class Car
{
    public string licenseplate { get; set; }
    public string make { get; set; }
    public string model { get; set; }
    public string color { get; set; }


    public override string ToString()
    {
        return $"{color} {make} {model} ({licenseplate})";
    }
}