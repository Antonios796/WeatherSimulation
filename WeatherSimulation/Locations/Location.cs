using OpenTK.Mathematics;

namespace WeatherSimulation;

public abstract class Location : IDisposable
{
    private readonly WeatherManager _weather;

    // list order = drawing order, back to front
    protected readonly List<SceneObject> Objects = new();

    private const int MaxAddedClouds = 8;

    private readonly Queue<Cloud> _addedClouds = new();
    private SceneObject? _held;   // the object the mouse is dragging
    private Vector2 _grabOffset;  // object position minus mouse position at the moment of the grab

    protected Location(WeatherManager weather)
    {
        _weather = weather;
    }

    public virtual void Update(float deltaTime)
    {
        foreach (var obj in Objects)
            obj.Update(deltaTime, _weather);
    }

    public virtual void Draw(Shader shader)
    {
        var ambient = _weather.Ambient;

        foreach (var obj in Objects)
        {
            shader.SetVector3("uLight", obj.Lit ? ambient : Vector3.One);
            obj.Draw(shader);
        }
    }

    // mouse click in world coordinates
    public virtual void OnClick(float worldX, float worldY) { }

    // picks up the topmost object under the mouse that can be dragged; false if there is none
    public bool BeginDrag(float worldX, float worldY)
    {
        var mouse = new Vector2(worldX, worldY);

        for (int i = Objects.Count - 1; i >= 0; i--)
        {
            var obj = Objects[i];
            if (obj.PickRadius <= 0f || Vector2.Distance(obj.Position, mouse) > obj.PickRadius) continue;

            _held = obj;
            _held.Held = true;
            _grabOffset = obj.Position - mouse; // so the object doesn't jump to the mouse
            return true;
        }

        return false;
    }

    // moves the held object with the mouse; it can go down to the horizon but not off the top
    public void Drag(float worldX, float worldY)
    {
        if (_held == null) return;

        var target = new Vector2(worldX, worldY) + _grabOffset;
        _held.Position = new Vector2(target.X, Math.Clamp(target.Y, -0.2f, 1.05f));
    }

    public void EndDrag()
    {
        if (_held == null) return;

        _held.Held = false;
        _held = null;
    }

    // right click: a new cloud that is always visible, drawn behind the landscape
    public void AddCloud(float worldX, float worldY)
    {
        float size = 0.8f + Random.Shared.NextSingle() * 0.6f;
        float speed = 0.02f + Random.Shared.NextSingle() * 0.05f;
        var cloud = new Cloud(worldX, Math.Clamp(worldY, 0.15f, 1f), size, speed, -1f); // threshold -1: shown in any weather

        int afterLastCloud = Objects.FindLastIndex(o => o is Cloud) + 1;
        Objects.Insert(Math.Max(afterLastCloud, 1), cloud);
        _addedClouds.Enqueue(cloud);

        // keep it to a few: the oldest one goes
        if (_addedClouds.Count > MaxAddedClouds)
        {
            var oldest = _addedClouds.Dequeue();
            if (_held == oldest) _held = null;
            Objects.Remove(oldest);
            oldest.Dispose();
        }
    }

    public void Dispose()
    {
        foreach (var obj in Objects)
            obj.Dispose();
    }
}