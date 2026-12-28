namespace FacadePattern;

public class Program
{
    public static void Main(string[] args)
    {
        Lights lights = new Lights();
        HomeTheaterFacade theater = new HomeTheaterFacade(lights, new SoundSystem(), new Projector());

        // One call replaces five
        theater.WatchMovie("Jaws");

        // The subsystem is still available when the client needs more control
        Console.WriteLine();
        Console.WriteLine("Snack break");
        lights.SetBrightness(50);

        Console.WriteLine();
        theater.EndMovie();
    }
}
