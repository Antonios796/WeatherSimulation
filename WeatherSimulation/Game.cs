using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace WeatherSimulation;

public class Game : GameWindow
{
    private const string BaseTitle = "Weather Simulation - Dalil El-Gew";
    private const float WindStep = 0.5f;

    private Shader _shader = null!;
    private WeatherManager _weather = null!;
    private AudioEngine _audio = null!;
    private Hud _hud = null!;
    private LocationManager _locations = null!;
    private Matrix4 _projection = Matrix4.Identity;
    private bool _paused;
    private int _frames;
    private float _fpsTimer;

    public float DeltaTime { get; private set; } // seconds since the last update
    public float TotalTime { get; private set; } // seconds since start

    public Game(int width, int height)
        : base(GameWindowSettings.Default, new NativeWindowSettings
        {
            ClientSize = new Vector2i(width, height),
            Title = BaseTitle,
            API = ContextAPI.OpenGL,
            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Core
        })
    {
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        VSync = VSyncMode.On;

        GL.ClearColor(0.53f, 0.81f, 0.92f, 1f); // sky blue
        GL.Enable(EnableCap.Blend); // alpha blending for clouds, fog and the sun rays
        GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
        GL.Enable(EnableCap.ProgramPointSize); // lets the vertex shader set the size of points

        _shader = new Shader("Shaders/basic.vert", "Shaders/basic.frag");
        _weather = new WeatherManager();
        _audio = new AudioEngine();
        _hud = new Hud(_weather);
        _locations = new LocationManager();
        _locations.Add("Desert", new DesertLocation(_weather));
        _locations.Add("Sea", new SeaLocation(_weather));
        _locations.Add("City", new CityLocation(_weather));

        UpdateProjection();
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        // clamp so a long stall (e.g. dragging the window) doesn't make a big jump
        DeltaTime = Math.Min((float)args.Time, 0.1f);
        TotalTime += DeltaTime;

        if (KeyboardState.IsKeyPressed(Keys.Escape))
            Close();

        HandleInput();

        // safety: let go of the object if the button was released outside the window
        if (!MouseState.IsButtonDown(MouseButton.Left))
            _locations.EndDrag();

        // while paused the scene gets no time, so everything freezes
        float sceneDelta = _paused ? 0f : DeltaTime;
        _weather.Update(sceneDelta);
        _locations.Update(sceneDelta);
        _audio.Update(_weather, _paused);

        UpdateTitle();
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        _shader.Use();
        _shader.SetMatrix4("uProjection", _projection);
        _locations.Draw(_shader);

        // icon panel on top of the scene
        _hud.Aspect = ClientSize.X / (float)Math.Max(ClientSize.Y, 1);
        _hud.LocationIndex = _locations.CurrentIndex;
        _hud.Paused = _paused;
        _hud.Muted = _audio.Muted;
        _hud.Draw(_shader);

        SwapBuffers();
        _frames++;
    }

    // left button: drag the sun, moon or a cloud; on an empty spot it strikes lightning. Right button: new cloud.
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (ClientSize.Y == 0) return;

        var mouse = MouseWorld();

        if (e.Button == MouseButton.Left)
        {
            bool picked = _locations.BeginDrag(mouse.X, mouse.Y);
            if (!picked && !_paused)
                _locations.OnClick(mouse.X, mouse.Y);
        }
        else if (e.Button == MouseButton.Right && !_paused)
        {
            _locations.AddCloud(mouse.X, mouse.Y);
        }
    }

    protected override void OnMouseMove(MouseMoveEventArgs e)
    {
        base.OnMouseMove(e);
        if (ClientSize.Y == 0) return;

        var mouse = MouseWorld();
        _locations.Drag(mouse.X, mouse.Y);
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);

        if (e.Button == MouseButton.Left)
            _locations.EndDrag();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
        UpdateProjection();
    }

    protected override void OnUnload()
    {
        _hud.Dispose();
        _audio.Dispose();
        _locations.Dispose();
        _shader.Dispose();
        base.OnUnload();
    }

    // 1-5 weather, 6-8 location, D / N day and night, left / right arrows wind, Space pause, M mute, H hide the icons
    private void HandleInput()
    {
        if (KeyboardState.IsKeyPressed(Keys.D1)) _weather.SetWeather(WeatherType.Sunny);
        if (KeyboardState.IsKeyPressed(Keys.D2)) _weather.SetWeather(WeatherType.ScatteredClouds);
        if (KeyboardState.IsKeyPressed(Keys.D3)) _weather.SetWeather(WeatherType.Rain);
        if (KeyboardState.IsKeyPressed(Keys.D4)) _weather.SetWeather(WeatherType.Thunderstorm);
        if (KeyboardState.IsKeyPressed(Keys.D5)) _weather.SetWeather(WeatherType.Khamsin);

        if (KeyboardState.IsKeyPressed(Keys.D6)) _locations.Switch(0);
        if (KeyboardState.IsKeyPressed(Keys.D7)) _locations.Switch(1);
        if (KeyboardState.IsKeyPressed(Keys.D8)) _locations.Switch(2);

        if (KeyboardState.IsKeyPressed(Keys.D)) _weather.SetDay(true);
        if (KeyboardState.IsKeyPressed(Keys.N)) _weather.SetDay(false);

        if (KeyboardState.IsKeyPressed(Keys.Left)) _weather.ChangeWind(-WindStep);
        if (KeyboardState.IsKeyPressed(Keys.Right)) _weather.ChangeWind(WindStep);

        if (KeyboardState.IsKeyPressed(Keys.Space)) _paused = !_paused;
        if (KeyboardState.IsKeyPressed(Keys.M)) _audio.Muted = !_audio.Muted;
        if (KeyboardState.IsKeyPressed(Keys.H)) _hud.Visible = !_hud.Visible;
    }

    // mouse position: window pixels -> world coordinates (y points up, x spans the aspect ratio)
    private Vector2 MouseWorld()
    {
        float aspect = ClientSize.X / (float)ClientSize.Y;
        return new Vector2((MousePosition.X / ClientSize.X * 2f - 1f) * aspect,
                           1f - MousePosition.Y / ClientSize.Y * 2f);
    }

    // world height stays 2 units (-1..1); width follows the window aspect
    private void UpdateProjection()
    {
        if (ClientSize.Y == 0) return; // minimized
        float aspect = ClientSize.X / (float)ClientSize.Y;
        _projection = Matrix4.CreateOrthographicOffCenter(-aspect, aspect, -1f, 1f, -1f, 1f);
    }

    // shows the weather, pause state and FPS in the window title four times a second
    private void UpdateTitle()
    {
        _fpsTimer += DeltaTime;
        if (_fpsTimer < 0.25f) return;

        int fps = (int)(_frames / _fpsTimer);
        string state = (_paused ? " | PAUSED" : "") + (_audio.Muted ? " | MUTED" : "");
        Title = $"{BaseTitle} | {_locations.CurrentName} | {_weather.Type}{state} | {fps} FPS";

        _frames = 0;
        _fpsTimer = 0f;
    }
}