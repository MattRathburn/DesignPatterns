namespace FacadePattern;

public class Projector
{
    public void TurnOn()
    {
        Console.WriteLine("Projector: on");
    }

    public void Play(string movie)
    {
        Console.WriteLine($"Projector: playing {movie}");
    }

    public void TurnOff()
    {
        Console.WriteLine("Projector: off");
    }
}
