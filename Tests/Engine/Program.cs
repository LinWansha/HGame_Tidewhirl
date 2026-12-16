using System;
using System.Collections.Generic;
using System.Linq;
using Tidewhirl;

namespace Tidewhirl
{
    public sealed partial class Puzzle
    {
        // A deterministic refill for a fixture whose first cascade leaves no legal swaps.
        internal void SetNextDraws(params int[] expected)
        {
            for (uint seed = 1; seed < 100000; seed++)
            {
                random = seed;
                if (!expected.All(c => Next(Colors) == c)) continue;
                random = seed;
                return;
            }
            throw new InvalidOperationException("Fixture cannot be generated.");
        }
    }
}

static class Program
{
    static int turns, clears;
    static void Main(string[] args)
    {
        if (args.Contains("--tune")) { Balance.Tune(); return; }
        CheckRules();
        CheckCampaign();
        CheckModes();
        Console.WriteLine($"Passed. Inspected {turns} turns and {clears} clear snapshots.");
        if (args.Contains("--balance")) Balance.Report();
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static Puzzle Fixture(int level = 1)
    {
        var p = new Puzzle(level);
        for (int i = 0; i < 64; i++) p.Board[i] = new Gem((i % 8 + 2 * (i / 8)) % 5);
        return p;
    }

    static void Stable(Puzzle game)
    {
        Gem[] board = game.Board;
        for (int i = 0; i < 64; i++)
        {
            int c = board[i].Color;
            Require(c >= 0 && c < game.Colors, "Unfilled slot");
            bool Same(int j) => board[j].Special != Special.Rainbow && board[j].Color == c;
            if (board[i].Special == Special.Rainbow) continue;
            Require(i % 8 < 2 || !Same(i-1) || !Same(i-2), "Horizontal line remains");
            Require(i < 16 || !Same(i-8) || !Same(i-16), "Vertical line remains");
        }
    }

    static bool Equal(Gem x, Gem y) => x.Special == y.Special && x.Color == y.Color;

    static void CheckRules()
    {
        var p = Fixture();
        Require(!p.Hint(out _, out _), "Stable fixture should be a dead end");
        var before = p.Board.ToArray();
        Require(!p.Move(7, 8) && !p.Move(0, 9) && !p.Move(-1, 0) && !p.Move(63, 64)
            && p.Steps.Count == 0, "Invalid coordinates");
        Require(!p.Move(1, 2) && p.Steps.Count == 2 && p.Steps[1].Phase == Phase.Reject
            && p.Moves == 0 && p.Score == 0 && p.Board.SequenceEqual(before), "Reject must roll back");
        var rejected = p.Steps[1];
        p.Board[1] = new Gem(0);
        p.Board[2] = new Gem(3);
        p.Board[3] = new Gem(0);
        p.SetNextDraws(0, 1, 2);
        Require(p.Move(2, 3) && p.Steps.Count == 4 && p.Steps[3].Phase == Phase.Shuffle
            && p.Steps[2].Board.SequenceEqual(before) && p.Hint(out _, out _), "Forced automatic shuffle");
        Require(rejected.Board.SequenceEqual(before) && p.Moves == 1 && p.Score == 30,
            "Snapshots must survive later turns");
        Stable(p);

        foreach (var type in new[] { Special.Row, Special.Column, Special.Bomb, Special.Rainbow })
        {
            p = Fixture();
            bool vertical = type == Special.Column;
            int Cell(int x, int y) => vertical ? x * 8 + y : y * 8 + x;
            if (vertical)
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++) p.Board[Cell(x,y)] = new Gem((x + 2*y) % 5);
            if (type != Special.Bomb) p.Board[Cell(1, 3)] = new Gem(2);
            p.Board[Cell(2, 3)] = p.Board[Cell(4, 3)] = new Gem(2);
            if (type == Special.Rainbow) { p.Board[Cell(5, 3)] = new Gem(2); p.Board[Cell(6, 3)] = new Gem(1); }
            if (type == Special.Bomb) p.Board[Cell(3, 4)] = p.Board[Cell(3, 5)] = new Gem(2);
            Stable(p);
            Require(p.Move(Cell(3,2), Cell(3,3)) && p.Steps[1].Board[Cell(3,3)].Special == type,
                $"Failed to create {type}");
            Stable(p);
        }

        void Pair(Special a, Special b, int removed)
        {
            var game = Fixture(119);
            game.Board[26] = new Gem(3, a);
            game.Board[27] = new Gem(4, b);
            var initialSand = game.Sand.ToArray();
            Require(game.Move(26, 27), "Power pair failed");
            Step wave = game.Steps[1];
            Require(wave.Board.Count(g => g.Empty) == removed, $"Incorrect {a} + {b} coverage");
            if (removed == 64)
            {
                Require(initialSand.Contains(2) && wave.Sand.SequenceEqual(initialSand.Select(n => Math.Max(0, n-1))),
                    "Each sand cell must lose exactly one layer per wave");
                for (int color = 0; color < 6; color++)
                    Require(wave.Remaining[color] == Math.Max(0, game.Goals[color] -
                        game.Steps[0].Board.Count(g => g.Color == color)), "Wrong color count");
            }
            Stable(game);
        }
        Pair(Special.Row, Special.Column, 15);
        Pair(Special.Column, Special.Bomb, 39);
        Pair(Special.Bomb, Special.Bomb, 49);
        Pair(Special.Rainbow, Special.Row, 64);
        Pair(Special.Rainbow, Special.Rainbow, 64);
        p = Fixture();
        p.Board[26] = new Gem(3, Special.Rainbow);
        p.Board[27] = new Gem(4);
        Require(p.Move(26, 27), "Prism swap failed");
        for (int i = 0; i < 64; i++)
            Require(p.Steps[1].Board[i].Empty == (i == 27 || p.Steps[0].Board[i].Color == 4),
                "Prism must remove only the swapped color");
        p = Fixture();
        p.Board[26] = new Gem(3, Special.Row);
        p.Board[27] = new Gem(4, Special.Row);
        p.Board[25] = new Gem(2, Special.Column);
        Require(p.Move(26, 27) && p.Steps[1].Board.Count(g => g.Empty) == 22, "Power chain failed");

        p = new Puzzle(1);
        p.Trial(33, 1);
        Require(p.Move(0, 1) && p.Lost && !p.Won && p.Stars == 0 && !p.Move(0, 1)
            && !p.Hint(out _, out _), "Loss lock");
        p.Restart();
        Require(!p.Finished && p.Moves == 0 && p.Score == 0 && p.MoveLimit == 13, "Restart loss");
    }

    static void Inspect(Puzzle p, int a, int b)
    {
        var previous = p.Board.ToArray();
        int count = p.Moves;
        int score = p.Score;
        int layers = p.SandLeft;
        int combo = 0;
        Require(p.Move(a, b) && p.Moves == count+1, "Wrong move count");
        Require(p.Steps[0].Phase == Phase.Swap && p.Steps[1].Phase == Phase.Clear, "Missing swap");
        foreach (Step s in p.Steps)
        {
            Require(s.Sand.Sum() == s.SandLeft && s.SandLeft <= layers &&
                s.Score >= score && s.MovesLeft == p.MovesLeft, "Broken counters");
            if (s.Phase == Phase.Clear)
            {
                clears++;
                Require(s.Combo == ++combo && s.Score > score && s.Board.Any(g => g.Empty), "Clear order");
            }
            else
            {
                Require(s.Score == score && s.SandLeft == layers, "Counters outside clear");
                var seen = new HashSet<int>();
                for (int i = 0; i < 64; i++)
                {
                    int source = s.From[i];
                    Require(!s.Board[i].Empty && seen.Add(source), "Two destinations share one piece");
                    if (source >= 0) Require(Equal(previous[source], s.Board[i]), "Invalid origin");
                    if (s.Phase == Phase.Fall)
                        Require(source <= i && (i - source) % 8 == 0 && s.Combo == combo, "Gravity violation");
                }
            }
            layers = s.SandLeft;
            score = s.Score;
            previous = s.Board;
        }
        Require(p.Score == score && p.Board.SequenceEqual(previous) && p.BestCombo >= combo, "Final frame");
        Stable(p);
        turns++;
    }

    static void CheckCampaign()
    {
        var layouts = new HashSet<string>();
        for (int level = 1; level <= Puzzle.Levels; level++)
        {
            var p = new Puzzle(level);
            int goals = p.Goals.Count(n => n > 0) + (p.SandTotal > 0 ? 1 : 0) + (p.TargetScore > 0 ? 1 : 0);
            Require(goals >= 1 && goals <= (p.TargetScore > 0 ? 2 : 3), "Goal count");
            Require(p.Sand.Sum() == p.SandTotal && p.Sand.All(n => n >= 0 && n <= 2), "Sand layout");
            Require(p.LegalCount(out int powers) >= 5 && (level > 1 || powers >= 3), "Low opening variety");
            Stable(p);
            var initial = p.Board.ToArray();
            Require(layouts.Add(string.Concat(initial.Select(g => g.Color))), "Duplicate board");
            var mirror = new Puzzle(level);
            while (p.Hint(out int a, out int b))
            {
                Require(p.Hint(out int c, out int d) && c == a && d == b, "Unstable hint");
                Inspect(p, a, b);
                Require(mirror.Move(a,b) && mirror.Board.SequenceEqual(p.Board) && mirror.Score == p.Score,
                    "Hint consumed RNG");
            }
            Require(p.Won && p.Stars == 3 && !p.Lost && p.SandLeft == 0 && p.Remaining.Sum() == 0 &&
                p.Score >= p.TargetScore && !p.Move(0, 1), $"Unsolved level {level}");
            p.Restart();
            Require(p.Board.SequenceEqual(initial) && p.Goals.SequenceEqual(p.Remaining) && p.Steps.Count == 0,
                "Restart must reconstruct initial state");
        }
        Console.WriteLine($"Campaign: {layouts.Count} distinct boards, all won at three stars using hints.");
    }

    static void CheckModes()
    {
        var daily = new Puzzle(1, Mode.Daily, 20261216);
        var same = new Puzzle(120, Mode.Daily, 20261216);
        var other = new Puzzle(1, Mode.Daily, 20261217);
        Require(daily.Board.SequenceEqual(same.Board) && !daily.Board.SequenceEqual(other.Board), "UTC seed");
        while (daily.Hint(out int i, out int j))
        {
            Inspect(daily, i, j);
            Require(same.Move(i,j) && same.Score == daily.Score && same.Board.SequenceEqual(daily.Board),
                "Daily determinism");
        }
        Require(daily.Moves == 25 && daily.Won && daily.MovesLeft == 0 && !daily.Lost, "Daily limit");

        var zen = new Puzzle(1, Mode.Zen);
        for (int i = 0; i < 500; i++)
        {
            if (i % 10 == 0)
            {
                var before = zen.Board.ToArray();
                zen.Mix();
                Require(zen.Moves == i && zen.Steps.Count == 1 && zen.Steps[0].Phase == Phase.Shuffle,
                    "Boosted shuffle costs");
                for (int j = 0; j < 64; j++)
                    Require(Equal(before[zen.Steps[0].From[j]], zen.Board[j]), "Shuffle lost a power");
                Stable(zen);
            }
            Require(zen.Hint(out int a, out int b), "Zen stalled");
            Inspect(zen, a, b);
        }
        Require(!zen.Finished && zen.MovesLeft == -1 && zen.Stars == 0, "Zen mode");
        Console.WriteLine("Verified deterministic 25-move daily and 500-move Zen run including 50 mixes.");
    }
}
