using System;
using System.Collections.Generic;
using System.Linq;
using Tidewhirl;

static class Program
{
    internal static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void Main()
    {
        Screen.CheckResources();
        Settings();
        Controls();
        Loss();
        Whirl();
        Campaign();
        Modes();
        Screen.Report();
    }

    static void Settings()
    {
        var ui = new Screen(320, 568);
        ui.Tap("pause");
        ui.Tap("on");
        Require(ui.Has("off") && ui.Data["audio"] == 0, "Cannot mute");
        ui = new Screen(data: ui.Data);
        ui.Back();
        ui.Tap("information");
        Require(ui.Has("demo") && !ui.Has("privacy") && !ui.Has("support"), "Missing-link fallback");
        ui.Tap("okay");
        ui.Tap("rules");
        ui.Tap("powerButton");
        Require(ui.Has("power") && ui.Has("bomb") && ui.Has("gem6"), "Power tutorial");
        ui.Back();
        ui.Back();
        Require(ui.Has("off") && ui.Audio.Count == 0 && ui.Links.Count == 0, "Muted restart");
        ui.Tap("off");
        Require(ui.Has("on") && ui.Data["audio"] == 1 && ui.Audio.Contains("tap"), "Cannot unmute");
        const string privacy = "https://example.invalid/privacy", support = "https://example.invalid/help";
        ui = new Screen(1284, 2778, ui.Data, privacy, support);
        ui.Tap("pause");
        ui.Tap("information");
        Require(!ui.Has("demo") && ui.Links.Count == 0, "Info should not navigate automatically");
        ui.Tap("privacy");
        ui.Tap("support");
        Require(ui.Links.SequenceEqual(new[] { privacy, support }), "Wrong public links");
        ui.Tap("close");
        ui.Tap("resume");
        Require(!ui.Has("card"), "Close info and resume");
        Console.WriteLine("Verified sound persistence, tutorial, privacy and support link routing.");
    }

    static void Controls()
    {
        var ui = new Screen(360, 950);
        string initial = ui.Layout();
        ui.Advance(36);
        Require(ui.Has("arrow") && ui.All("selected").Length == 2, "No automatic first hint");
        var cells = ui.Board();
        ui.Swap(cells[2], cells[3]); // Identical adjacent pieces, no match.
        ui.Advance(5);
        Require(ui.Has("rejected") && ui.Audio.Contains("no") && ui.Number("moves") == 13
            && ui.Number("score") == 0 && ui.Layout() == initial, "Rejected swap changed state");
        ui.Tap("mix");
        Require(ui.Has("lockedTip") && ui.Layout() == initial, "Uncharged Whirl");
        ui.Tap("map");
        Require(ui.All("tiny").Length == 1, "Fresh map should unlock only one level");
        ui.Tap(ui.All("shade")[0]);
        Require(ui.Has("isle0") && ui.Audio.Last() == "no", "Locked level accepted");
        ui.Tap("left");
        Require(ui.Has("isle5") && ui.All("tiny").Length == 0, "Map wraparound");
        ui.Tap("right");
        ui.Tap("close");
        ui.FollowHint(false);
        string moved = ui.Layout();
        Require(moved != initial, "First move did not resolve");
        ui.Tap("restart");
        ui.Tap("stay");
        Require(ui.Layout() == moved, "Cancel restart");
        ui.Tap("map");
        ui.Tap("tiny");
        Require(ui.Has("resetWarn"), "Missing leave confirmation");
        ui.Tap("stay");
        Require(ui.Layout() == moved, "Cancel map travel");
        ui.Tap("restart");
        ui.Tap("yes");
        Require(ui.Layout() == initial && ui.Number("moves") == 13, "Restart campaign");
        Console.WriteLine("Verified automatic hints, invalid exchange, map locks, cancel and restart.");
    }

    static void Loss()
    {
        // Derive a legal losing path from the same public core, then replay it
        // through the UI. No score, move budget or board injection.
        var random = new Random(96);
        var path = new List<(int a,int b)>();
        for (int game = 0; game < 100; game++)
        {
            var puzzle = new Puzzle();
            path.Clear();
            for (int trial = 0; !puzzle.Finished && trial < 5000; trial++)
            {
                int a = random.Next(64), b = a + (random.Next(2) == 0 ? 1 : 8);
                if (puzzle.Move(a,b)) path.Add((a,b));
            }
            if (puzzle.Lost) break;
            path.Clear();
        }
        Require(path.Count > 0, "No losing fixture");
        var ui = new Screen();
        string initial = ui.Layout();
        foreach (var (a,b) in path)
        {
            var cells = ui.Board();
            ui.Swap(cells[a], cells[b]);
            ui.AwaitTurn();
        }
        Require(ui.Has("lost") && ui.Audio.Contains("loss") && !ui.Data.ContainsKey("level"),
            "Loss grants progress or lacks feedback");
        ui.Tap("try");
        Require(ui.Layout() == initial && ui.Number("moves") == 13, "Retry after loss");
        Console.WriteLine("Verified loss and retry.");
    }

    static Screen Charged()
    {
        var ui = new Screen();
        for (int i = 0; i < 10 && ui.All("charge").Length < 5; i++) ui.FollowHint(true);
        Require(ui.All("charge").Length == 5 && !ui.Has("card"), "Whirl charge");
        return ui;
    }

    static void Whirl()
    {
        var ui = Charged();
        int moves = ui.Number("moves"), score = ui.Number("score");
        var cells = ui.Board();
        var special = ui.All("stripe").Concat(ui.All("bomb")).Concat(ui.All("gem6")).ToArray();
        var target = cells.First(cell => !special.Any(cell.Near));
        Require(special.Length > 0, "Expected a power in the charged fixture");
        ui.Tap(special[0]);
        ui.Tap("mix");
        Require(ui.Has("needNormal") && ui.All("charge").Length == 5, "Power spent on non-normal piece");
        ui.Tap(target);
        Require(ui.Has("convert"), "Conversion action missing");
        ui.Tap("mix");
        Require(ui.All("charge").Length == 0 && ui.All("gem6").Any(target.Near) &&
            ui.Number("moves") == moves && ui.Number("score") == score, "Pearl conversion");
        ui.FollowHint(false);
        ui = Charged();
        string before = ui.Layout();
        ui.Tap("mix");
        Require(ui.Layout() != before && ui.Number("moves") == moves && ui.Number("score") == score
            && ui.All("charge").Length == 0 && ui.Has("boosted"), "Whirl shuffle");
        Console.WriteLine("Verified Whirl conversion, availability checks and free shuffle.");
    }

    static void Campaign()
    {
        var ui = new Screen(390, 655);
        int turns = 0;
        for (int level = 1; level <= Puzzle.Levels; level++)
        {
            int available = ui.Number("moves");
            Require(ui.Has("start") && ui.Number("score") == 0, "Campaign start " + level);
            for (int turn = 0; turn < available && !ui.Has("card"); turn++)
            {
                ui.FollowHint(turn % 2 == 0);
                turns++;
            }
            string expected = level == Puzzle.Levels ? "done" : level % 20 == 0 ? "victory" : "winner";
            Require(ui.Has(expected) && ui.Data["star" + level] == 3
                && ui.Data["level"] == Math.Min(Puzzle.Levels, level+1), "Bad result at " + level);
            if (level % 20 == 0 && level < Puzzle.Levels)
            {
                Require(ui.Has("earned"), "No island award");
                ui.Tap("isles");
                ui.Tap("right");
                Require(ui.Has("isle" + level/20) && ui.All("tiny").Length == 1, "Island unlock");
                ui.Tap("tiny");
            }
            else if (level < Puzzle.Levels) ui.Tap("next");
            if (level == 1)
            {
                string layout = ui.Layout();
                ui = new Screen(1024, 1366, ui.Data);
                Require(layout == ui.Layout(), "Saved level not restored");
                ui.Tap("map");
                Require(ui.All("tiny").Length == 2 && ui.All("stub").Length == 3, "Earned stars on map");
                ui.Tap("close");
            }
        }
        Require(ui.Data.Count(x => x.Key.StartsWith("star", StringComparison.Ordinal) && x.Value == 3)
            == Puzzle.Levels, "Star total");
        ui.Tap("again");
        Require(!ui.Has("card") && ui.Number("score") == 0, "Final-level replay");
        Console.WriteLine($"Verified fresh start through all {Puzzle.Levels} levels using {turns} visible hints.");
    }

    static void Modes()
    {
        var ui = new Screen();
        ui.Tap("pause");
        ui.Tap("daily");
        ui.Tap("go");
        Require(ui.Has("dailyTitle") && ui.Number("moves") == 25, "Daily mode");
        var first = ui.Layout();
        for (int i = 0; i < 25; i++) ui.FollowHint(i % 2 == 0);
        Require(ui.Has("endDay") && ui.Has("gold") && ui.Data["date"] > 0 &&
            ui.Data["daily"] == ui.Number("score") && !ui.Data.ContainsKey("level"), "Daily result");
        ui.Tap("again");
        Require(ui.Layout() == first, "Daily restart");
        ui.Tap("pause");
        ui.Tap("zen");
        ui.Tap("go");
        Require(ui.Has("zenTitle") && ui.Number("moves") == 0, "Zen start");
        for (int i = 0; i < 50; i++) ui.FollowHint(i % 2 == 0, true);
        Require(ui.Data["zen"] == ui.Number("score") && ui.Number("moves") == 50, "Zen personal best");
        ui.Tap("map");
        ui.Tap("tiny");
        ui.Tap("go");
        Require(ui.Has("start") && ui.Data.ContainsKey("daily") && ui.Data.ContainsKey("zen"),
            "Leave Zen for campaign");
        Console.WriteLine("Verified 25-move daily, 50 Zen turns, records and return to campaign.");
    }
}
