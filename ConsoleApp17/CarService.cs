namespace ConsoleApp17;

internal class CarService
{
    public delegate void ServiceDelegate();
    public ServiceDelegate Services;

    public void PerformService()
    {
        if (Services != null) Services();
        else Console.WriteLine("Ishlemir.");
    }

    public void CheckOil()
    {
        Console.WriteLine("Yağ səviyyəsi yoxlanıldı.");
    }
    public void CheckBrakes()
    {
        Console.WriteLine("Əyləc sistemi yoxlanıldı.");
    }
    public void CheckEngine()
    {
        Console.WriteLine("Mühərrik vəziyyəti yoxlanıldı.");
    }
    public void CheckLights()
    {
        Console.WriteLine("İşıq sistemi yoxlanıldı.");
    }
}
