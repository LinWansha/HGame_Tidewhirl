using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using Tidewhirl;
[assembly: SupportedOSPlatform("browser")]

public sealed partial class Browser : IPort
{
    private static Game game;

    // The page registers its imports before it invokes Start.
    public static void Main() { }

    [JSExport]
    public static void Start() => game = new Game(new Browser());

    [JSExport]
    public static void Frame(float dt, float width, float height) => game.Frame(dt, width, height);

    [JSExport]
    public static void Tap(float x, float y) => game.Tap(x, y);

    [JSExport]
    public static void Swipe(float startX, float startY, float endX, float endY)
        => game.Swipe(startX, startY, endX, endY);

    [JSExport]
    public static void Back() => game.Back();

    [JSImport("draw", "canvas")]
    private static partial void DrawImage(string id, float x, float y, float w, float h, int rgba, float rotation);

    [JSImport("play", "canvas")]
    private static partial void Play(string id);

    [JSImport("read", "canvas")]
    private static partial int ReadPref(string key, int fallback);

    [JSImport("save", "canvas")]
    private static partial void SavePref(string key, int value);

    [JSImport("link", "canvas")]
    private static partial void OpenLink(string url);

    public void Draw(string id, float x, float y, float w, float h, uint rgba, float rotation)
        => DrawImage(id, x, y, w, h, unchecked((int)rgba), rotation);

    public void Sound(string id) => Play(id);
    public int Read(string key, int fallback) => ReadPref(key, fallback);
    public void Save(string key, int value) => SavePref(key, value);
    public void Link(string url) => OpenLink(url);
}
