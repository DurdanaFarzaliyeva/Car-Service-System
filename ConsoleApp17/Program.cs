using ConsoleApp17;

CarService service = new CarService();
Console.Write("Mühərrik yoxlansınmı? ");
if (Console.ReadLine().ToLower() == "y") service.Services += service.CheckEngine;

Console.Write("Yağ səviyyəsi yoxlansınmı? ");
if (Console.ReadLine().ToLower() == "y")  service.Services += service.CheckOil;

Console.Write("Əyləc sistemi yoxlansınmı? ");
if (Console.ReadLine().ToLower() == "y")  service.Services += service.CheckBrakes;

Console.Write("İşıq sistemi yoxlansınmı? ");
if (Console.ReadLine().ToLower() == "y") service.Services += service.CheckLights;

Console.WriteLine("\nSeçilmiş yoxlamalar yerinə yetirilir");
service.PerformService();
