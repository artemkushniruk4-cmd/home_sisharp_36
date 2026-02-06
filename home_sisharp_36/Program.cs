using System;

// ===== Абстрактні компоненти =====
interface IProcessor
{
    string GetName();
}

interface IMotherboard
{
    string GetName();
}

interface IVideoCard
{
    string GetName();
}

interface IMemory
{
    string GetName();
}

// ===== Абстрактна фабрика =====
interface IPCFactory
{
    IProcessor CreateProcessor();
    IMotherboard CreateMotherboard();
    IVideoCard CreateVideoCard();
    IMemory CreateMemory();
}

// ===== Home PC компоненти =====
class IntelProcessor : IProcessor
{
    public string GetName() => "Intel Processor";
}

class MSIMotherboard : IMotherboard
{
    public string GetName() => "MSI Motherboard";
}

class NvidiaVideoCard : IVideoCard
{
    public string GetName() => "Nvidia Video Card";
}

class DDR4Memory : IMemory
{
    public string GetName() => "DDR4 Memory";
}

// ===== Office PC компоненти =====
class AMDProcessor : IProcessor
{
    public string GetName() => "AMD Processor";
}

class AsusMotherboard : IMotherboard
{
    public string GetName() => "Asus Motherboard";
}

class IntegratedVideoCard : IVideoCard
{
    public string GetName() => "Integrated Video Card";
}

class DDR3Memory : IMemory
{
    public string GetName() => "DDR3 Memory";
}

// ===== Фабрики =====
class HomePCFactory : IPCFactory
{
    public IProcessor CreateProcessor() => new IntelProcessor();
    public IMotherboard CreateMotherboard() => new MSIMotherboard();
    public IVideoCard CreateVideoCard() => new NvidiaVideoCard();
    public IMemory CreateMemory() => new DDR4Memory();
}

class OfficePCFactory : IPCFactory
{
    public IProcessor CreateProcessor() => new AMDProcessor();
    public IMotherboard CreateMotherboard() => new AsusMotherboard();
    public IVideoCard CreateVideoCard() => new IntegratedVideoCard();
    public IMemory CreateMemory() => new DDR3Memory();
}

// ===== Головний клас =====
class Program
{
    static void Main()
    {
        IPCFactory factory;

        string pcType = "Home";

        if (pcType == "Home")
            factory = new HomePCFactory();
        else
            factory = new OfficePCFactory();

        var cpu = factory.CreateProcessor();
        var motherboard = factory.CreateMotherboard();
        var video = factory.CreateVideoCard();
        var memory = factory.CreateMemory();

        Console.WriteLine($"{pcType} PC configuration:");
        Console.WriteLine("CPU: " + cpu.GetName());
        Console.WriteLine("Motherboard: " + motherboard.GetName());
        Console.WriteLine("Video Card: " + video.GetName());
        Console.WriteLine("Memory: " + memory.GetName());

        Console.ReadLine();
    }
}
