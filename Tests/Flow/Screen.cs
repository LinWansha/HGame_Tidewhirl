using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Tidewhirl;
using static Program;

// Fake host for the unmodified shared game. Input is always delivered through
// Game's public controls, with coordinates taken from the sprites on screen.
sealed class Screen : IPort
{
    internal readonly struct Sprite
    {
        public readonly string Id;
        public readonly float X, Y, W, Angle;

        public Sprite(string id, float x, float y, float w, float angle)
        {
            Id = id; X = x; Y = y; W = w; Angle = angle;
        }

        public bool Near(Sprite other) =>
            Math.Abs(X - other.X) < W * .25f && Math.Abs(Y - other.Y) < W * .25f;
    }

    static readonly HashSet<string> art = new HashSet<string>(StringComparer.Ordinal);
    static readonly HashSet<string> clips = new HashSet<string>(StringComparer.Ordinal);
    static readonly HashSet<string> drawn = new HashSet<string>();
    static readonly HashSet<string> played = new HashSet<string>();
    static int frames;
    readonly Game game;
    readonly float width, height;
    readonly List<Sprite> sprites = new List<Sprite>(256);
    internal readonly List<string> Audio = new List<string>();
    internal readonly List<string> Links = new List<string>();
    internal readonly Dictionary<string, int> Data;

    public Screen(int width = 390, int height = 844, Dictionary<string, int> data = null,
        string privacy = null, string support = null)
    {
        this.width = width;
        this.height = height;
        Data = data ?? new Dictionary<string, int>();
        game = new Game(this, privacy, support);
        Advance(6);
    }

    internal static void CheckResources()
    {
        string assetPath = Path.Combine("Client", "Tidewhirl", "Assets");
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !Directory.Exists(Path.Combine(root.FullName, assetPath, "Resources")))
            root = root.Parent;
        if (root == null) throw new IOException($"Cannot locate {assetPath}.");
        string assets = Path.Combine(root.FullName, assetPath);
        string dimensions = File.ReadAllText(Path.Combine(assets, "Scripts", "View", "Dimensions.cs"));
        foreach (string path in Directory.GetFiles(Path.Combine(assets, "Resources", "Art"), "*.png"))
        {
            string id = Path.GetFileNameWithoutExtension(path);
            Require(art.Add(id), "Duplicate sprite " + id);
            using var png = File.OpenRead(path);
            Require(png.Length > 24 && png.ReadByte() == 137 && png.ReadByte() == 'P'
                && png.ReadByte() == 'N' && png.ReadByte() == 'G', "Bad PNG " + id);
        }
        foreach (Match m in Regex.Matches(dimensions, "\"(\\w+)\"\\s*,\\s*\\("))
            Require(art.Contains(m.Groups[1].Value), "Missing sprite " + m.Groups[1].Value);
        foreach (string path in Directory.GetFiles(Path.Combine(assets, "Resources", "Audio"), "*.wav"))
        {
            string id = Path.GetFileNameWithoutExtension(path);
            clips.Add(id);
            using var wav = File.OpenRead(path);
            using var reader = new BinaryReader(wav);
            Require(wav.Length > 44 && reader.ReadUInt32() == 0x46464952, "Bad RIFF " + id);
            wav.Position = 8;
            Require(reader.ReadUInt32() == 0x45564157, "Bad WAVE " + id);
        }
        Require(art.Count > 0 && clips.Count > 0, "No resources found");
    }

    public void Draw(string id, float x, float y, float w, float h, uint rgba, float rotation)
    {
        if (id == "") return; // Plain modal shade.
        if (drawn.Add(id)) Require(art.Contains(id), "Unknown sprite: " + id);
        Require(w > 0 && h > 0 && float.IsFinite(x + y + w + h + rotation), "Invalid draw geometry");
        sprites.Add(new Sprite(id, x + w/2, y + h/2, w, rotation));
    }

    public void Sound(string id)
    {
        Require(clips.Contains(id), "Unknown sound " + id);
        played.Add(id);
        Audio.Add(id);
    }

    public int Read(string key, int fallback) => Data.GetValueOrDefault(key, fallback);
    public void Save(string key, int value) => Data[key] = value;
    public void Link(string url) => Links.Add(url);

    public static void Report()
    {
        Console.WriteLine($"Resource checks passed: {art.Count} PNGs, {clips.Count} WAVs. " +
            $"Observed {drawn.Count} sprite IDs and {played.Count} sound IDs across {frames} frames.");
    }

    internal void Advance(int ticks)
    {
        for (int i = 0; i < Math.Max(ticks, 1); i++)
        {
            sprites.Clear();
            game.Frame(ticks == 0 ? 0 : .1f, width, height);
            frames++;
        }
    }

    internal void Back() { game.Back(); Advance(5); }
    internal bool Has(string id) => sprites.Exists(s => s.Id == id);
    internal Sprite[] All(string id) => sprites.Where(s => s.Id == id).ToArray();
    internal Sprite Find(string id)
    {
        int index = sprites.FindLastIndex(s => s.Id == id);
        if (index < 0) throw new InvalidOperationException($"Missing {id}. Visible: " +
            string.Join(" ", sprites.Select(s => s.Id).Distinct()));
        return sprites[index];
    }

    internal void Tap(string id, int ticks = 6) => Tap(Find(id), ticks);
    internal void Tap(Sprite icon, int ticks = 6)
    {
        game.Tap(icon.X, icon.Y);
        Advance(ticks);
    }

    internal Sprite[] Board()
    {
        var board = Find("board");
        var cells = sprites.Where(s => s.Id.StartsWith("gem", StringComparison.Ordinal)
            && Math.Abs(s.X - board.X) < board.W / 2 && Math.Abs(s.Y - board.Y) < board.W / 2)
            .OrderBy(s => Math.Round(s.Y)).ThenBy(s => s.X).ToArray();
        Require(cells.Length == 64, $"Board has {cells.Length} pieces");
        return cells;
    }

    internal string Layout() => string.Concat(Board().Select(s => s.Id));

    // Decode the actual white number sprites next to a HUD heading.
    internal int Number(string id)
    {
        var marker = Find(id);
        float unit = Find("board").W / 372;
        var digits = sprites.Where(s => s.Id.Length == 2 && s.Id[0] == 'w' && char.IsDigit(s.Id[1])
            && Math.Abs(s.X-marker.X) < 38*unit && Math.Abs(s.Y-marker.Y) < 40*unit)
            .OrderBy(s => s.X);
        return int.Parse(string.Concat(digits.Select(d => d.Id[1])));
    }

    internal void Swap(Sprite a, Sprite b, bool swipe = true)
    {
        if (swipe) game.Swipe(a.X, a.Y, b.X, b.Y);
        else
        {
            Tap(a, 0);
            Require(All("selected").Length == 1, "Expected single selected tile");
            game.Tap(b.X, b.Y);
        }
        Advance(0);
    }

    internal void FollowHint(bool swipe, bool zen = false)
    {
        if (!Has("arrow")) Tap("hint", 0);
        var arrow = Find("arrow");
        var pair = All("selected");
        Require(pair.Length == 2, "Hint must highlight exactly two tiles");
        // Sprites are painted in row-major order. Left/up arrows begin with the latter one.
        int first = arrow.Angle == 180 || arrow.Angle == -90 ? 1 : 0;
        int before = Number("moves");
        Swap(pair[first], pair[1-first], swipe);
        Require(Number("moves") == before + (zen ? 1 : -1), "Hint did not spend exactly one move");
        AwaitTurn();
    }

    // Hint presses during movement must be ignored. A new arrow means the
    // player can act again. A result panel terminates play instead.
    internal void AwaitTurn()
    {
        for (int tick = 0; tick < 150; tick++)
        {
            Advance(1);
            if (Has("card")) { Advance(6); return; }
            Tap("hint", 0);
            if (Has("arrow")) return;
        }
        throw new InvalidOperationException("Animation did not return control");
    }
}
