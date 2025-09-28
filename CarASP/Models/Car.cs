namespace CarASP.Models;

public class Car
{
    public string Licenseplate { get; set; }
    public string Make { get; set; } // Car name like yota, BMW etc
    public string Model { get; set; } // Car model like Corolla, X5 etc
    public string Color { get; set; }


    public override string ToString()
    {
        return $"Licensplate: {Licenseplate}, Car name: {Make}, Model: {Model}, Color: {Color}";
    }
}