namespace WeatherSimulation;

// Holds all locations and shows one at a time; the weather is shared between them
public class LocationManager : IDisposable
{
    private readonly List<(string Name, Location Place)> _locations = new();
    private int _current;

    public string CurrentName => _locations[_current].Name;

    public int CurrentIndex => _current;

    private Location Current => _locations[_current].Place;

    public void Add(string name, Location location) => _locations.Add((name, location));

    // index = order of Add; ignored if that location doesn't exist yet
    public void Switch(int index)
    {
        if (index < 0 || index >= _locations.Count) return;

        Current.EndDrag(); // let go of anything the mouse holds before leaving
        _current = index;
    }

    // only the visible location is updated and drawn
    public void Update(float deltaTime) => Current.Update(deltaTime);

    public void Draw(Shader shader) => Current.Draw(shader);

    public void OnClick(float worldX, float worldY) => Current.OnClick(worldX, worldY);

    public bool BeginDrag(float worldX, float worldY) => Current.BeginDrag(worldX, worldY);

    public void Drag(float worldX, float worldY) => Current.Drag(worldX, worldY);

    public void EndDrag() => Current.EndDrag();

    public void AddCloud(float worldX, float worldY) => Current.AddCloud(worldX, worldY);

    public void Dispose()
    {
        foreach (var (_, place) in _locations)
            place.Dispose();
    }
}