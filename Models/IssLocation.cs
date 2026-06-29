namespace IssLocationTracker.Models;

public class IssLocation
{
    public string? Name { get; set; }
    public int Id { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Altitude { get; set; }
    public double Velocity { get; set; }
    public string? Visibility { get; set; }
    public string? Units { get; set; }
}