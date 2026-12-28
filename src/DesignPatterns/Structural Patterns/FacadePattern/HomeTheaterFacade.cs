namespace FacadePattern;

public class HomeTheaterFacade
{
    private readonly Lights _lights;
    private readonly SoundSystem _soundSystem;
    private readonly Projector _projector;

    public HomeTheaterFacade(Lights lights, SoundSystem soundSystem, Projector projector)
    {
        _lights = lights;
        _soundSystem = soundSystem;
        _projector = projector;
    }

    // The facade knows which steps are needed and in what order, so the client doesn't have to
    public void WatchMovie(string movie)
    {
        _lights.SetBrightness(10);
        _soundSystem.TurnOn();
        _soundSystem.SetVolume(7);
        _projector.TurnOn();
        _projector.Play(movie);
    }

    public void EndMovie()
    {
        _projector.TurnOff();
        _soundSystem.TurnOff();
        _lights.SetBrightness(100);
    }
}
