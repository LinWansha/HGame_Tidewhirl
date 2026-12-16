using System;
using System.Linq;
using Tidewhirl;

namespace Tidewhirl
{
    // Test-only setup, not included in the shipped game.
    public sealed partial class Puzzle
    {
        internal void Trial(int variant, int limit)
        {
            Restart();
            MoveLimit = limit;
            SelectLayout(variant);
            FillBoard();
        }
        internal int LegalCount(out int specialCount)
        {
            int n = 0;
            specialCount = 0;
            for (int i = 0; i < Cells; i++)
            {
                for (int step = 1; step <= Width; step *= Width)
                {
                    int j = i + step;
                    if (j >= Cells || (step == 1 && j % Width == 0)) continue;
                    Swap(i, j);
                    if (Playable(i, j))
                    {
                        n++;
                        MarkWave(i, j);
                        if (reward.Any(x => x != Special.Normal)) specialCount++;
                    }
                    Swap(i, j);
                }
            }
            return n;
        }

        internal bool RollSwap(Random rng, out int a, out int b)
        {
            a = b = -1;
            int count = 0;
            for (int i = 0; i < Cells; i++)
            {
                for (int step = 1; step <= Width; step *= Width)
                {
                    int j = i + step;
                    if (j >= Cells || (step == 1 && j % Width == 0)) continue;
                    Swap(i, j);
                    if (Playable(i, j) && rng.Next(++count) == 0)
                    {
                        a = i;
                        b = j;
                    }
                    Swap(i, j);
                }
            }
            return count != 0;
        }
    }
}

static class Balance
{
    public static int Play(Puzzle p, int noise, int seed)
    {
        var rng = new Random(seed);
        while (!p.Finished)
        {
            int a, b;
            bool valid = rng.Next(100) < noise ? p.RollSwap(rng, out a, out b) : p.Hint(out a, out b);
            if (!valid || !p.Move(a, b)) throw new InvalidOperationException("Unplayable board");
        }
        return p.Won ? p.Moves : int.MaxValue;
    }

    public static void Tune()
    {
        var seeds = new int[Puzzle.Levels];
        var caps = new int[Puzzle.Levels];
        for (int level = 1; level <= Puzzle.Levels; level++)
        {
            var game = new Puzzle(level);
            int chapter = (level - 1) / 10;
            int scene = (level - 1) % 10;
            int floor = chapter == 0 ? 4 : 6 + chapter + scene / 3;
            int cap = chapter == 0 ? (level <= 5 ? 13 : 16) : 18 + chapter + scene / 2;
            if (game.SandTotal > 0 && chapter > 0) cap += 4;
            int selected = -1;
            int best = int.MinValue;
            int measure = 0;
            for (int variant = 0; variant < 500; variant++)
            {
                game.Trial(variant, cap);
                int legal = game.LegalCount(out int specials);
                if (legal < (level == 1 ? 16 : 5)) continue;
                if (level == 1 && specials < 3) continue;
                game.Hint(out int a, out int b);
                game.Move(a, b);
                if (level == 1 && (game.BestCombo != 1 ||
                    !game.Board.Any(g => g.Special == Special.Rainbow || g.Special == Special.Bomb))) continue;
                int moves = Play(game, 0, 0);
                if (moves < floor || moves > cap * 0.82) continue;
                int passed = 0;
                const int samples = 10;
                for (int rep = 0; rep < samples; rep++)
                {
                    game.Trial(variant, cap);
                    if (Play(game, 45, 3000 + rep * 17 + level) != int.MaxValue) passed++;
                }
                int target = chapter == 0 ? 10 : Math.Max(6, 9 - chapter / 3);
                int quality = -Math.Abs(passed - target) * 10 - Math.Abs(moves - cap * 2 / 3);
                if (quality > best)
                {
                    best = quality;
                    selected = variant;
                    measure = moves;
                }
                if (Math.Abs(passed - target) <= 1 && variant >= 2) break;
                if (variant >= 50 && selected >= 0) break;
            }
            if (selected < 0) throw new InvalidOperationException($"Failed to tune level {level}");
            seeds[level - 1] = selected;
            caps[level - 1] = cap;
            Console.WriteLine($"L{level} seed={selected} {measure}/{cap} quality={best}");
        }
        foreach (var items in new[] { seeds, caps })
            for (int i = 0; i < Puzzle.Levels; i += 10)
                Console.WriteLine("            " + string.Join(", ", items.Skip(i).Take(10)) + ",");
    }

    public static void Report()
    {
        // Disjoint from the tuning sample. No power-ups or restarts.
        const int samples = 24;
        int total = 0;
        for (int band = 0; band < 12; band++)
        {
            int wins = 0, turns = 0;
            for (int level = 10 * band + 1; level <= 10 * band + 10; level++)
            {
                int exact = Play(new Puzzle(level), 0, 0);
                if (exact == int.MaxValue) throw new InvalidOperationException("Hint path failed.");
                turns += exact;
                for (int i = 0; i < samples; i++)
                    if (Play(new Puzzle(level), 45, 100000 + level * 100 + i) != int.MaxValue) wins++;
            }
            total += wins;
            Console.WriteLine($"Chapter {band + 1}: hint turns {turns / 10.0:F1}, noisy wins {wins}/{10 * samples}");
        }
        Console.WriteLine($"Noisy wins {total}/{Puzzle.Levels * samples}");
    }
}
