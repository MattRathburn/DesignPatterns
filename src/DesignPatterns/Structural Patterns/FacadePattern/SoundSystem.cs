namespace FacadePattern;

public class SoundSystem
{
    public void TurnOn()
    {
        Console.WriteLine("Sound system: on");
    }

    public void SetVolume(int level)
    {
        Console.WriteLine($"Sound system: volume {level}");
    }

    public void TurnOff()
    {
        Console.WriteLine("Sound system: off");
    }
}
