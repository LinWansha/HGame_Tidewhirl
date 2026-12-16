using System;
using System.Collections.Generic;

namespace Tidewhirl
{
    public enum Mode { Campaign, Daily, Zen }
    public enum Special { Normal, Row, Column, Bomb, Rainbow }
    public enum Phase { Swap, Reject, Clear, Fall, Shuffle }

    public readonly struct Gem
    {
        public readonly int Color;
        public readonly Special Special;
        public bool Empty => Color < 0;

        public Gem(int color, Special special = Special.Normal)
        {
            Color = color;
            Special = special;
        }
    }

    /// <summary>
    /// A self-contained snapshot after one animation phase. From[destination] is
    /// an index on the previous board; negative rows are freshly spawned pieces.
    /// </summary>
    public sealed class Step
    {
        public readonly Phase Phase;
        public readonly Gem[] Board;
        public readonly int[] Sand, From, Remaining;
        public readonly int Score, Combo, SandLeft, MovesLeft;

        internal Step(Puzzle game, Phase phase, int[] from, int combo)
        {
            Phase = phase;
            Board = (Gem[])game.Board.Clone();
            Sand = (int[])game.Sand.Clone();
            Remaining = (int[])game.Remaining.Clone();
            Score = game.Score;
            SandLeft = game.SandLeft;
            MovesLeft = game.MovesLeft;
            Combo = combo;
            From = (int[])from.Clone();
        }
    }

    /// <summary>Deterministic 8x8 simulation. The host treats all exposed arrays as read-only.</summary>
    public sealed partial class Puzzle
    {
        public const int Levels = 120;
        public const int Width = 8;
        const int Cells = Width * Width;
        readonly List<Step> steps = new List<Step>();
        readonly int[] origins = new int[Cells];
        uint random;

        public int Level { get; }
        public Mode Mode { get; }
        public int DailyKey { get; }
        public int Colors { get; private set; }
        public int MoveLimit { get; private set; }
        public int MovesLeft => Mode == Mode.Zen ? -1 : MoveLimit - Moves;
        public int Moves { get; private set; }
        public int Score { get; private set; }
        public int BestCombo { get; private set; }
        public int SandLeft { get; private set; }
        public int SandTotal { get; private set; }
        public int TargetScore { get; private set; }
        public int[] Goals { get; } = new int[6];
        public int[] Remaining { get; } = new int[6];
        public Gem[] Board { get; } = new Gem[Cells];
        public int[] Sand { get; } = new int[Cells];
        public IReadOnlyList<Step> Steps => steps;

        public bool Won
        {
            get
            {
                if (Mode == Mode.Daily) return MovesLeft == 0;
                if (Mode == Mode.Zen || SandLeft != 0 || Score < TargetScore) return false;
                foreach (int n in Remaining) if (n != 0) return false;
                return true;
            }
        }
        public bool Lost => Mode == Mode.Campaign && MovesLeft == 0 && !Won;
        public bool Finished => Won || Lost;
        public int Stars => !Won ? 0 : Mode == Mode.Daily
            ? (Score >= 3000 ? 3 : Score >= 2000 ? 2 : 1)
            : (MovesLeft * 6 >= MoveLimit ? 3 : MovesLeft * 12 >= MoveLimit ? 2 : 1);

        public Puzzle(int level = 1, Mode mode = Mode.Campaign, int dailyKey = 0)
        {
            if (level < 1 || level > Levels) throw new ArgumentOutOfRangeException(nameof(level));
            if (mode != Mode.Campaign && mode != Mode.Daily && mode != Mode.Zen)
                throw new ArgumentOutOfRangeException(nameof(mode));
            Level = level;
            Mode = mode;
            if (mode == Mode.Daily && dailyKey == 0)
            {
                DateTime today = DateTime.UtcNow;
                dailyKey = today.Year * 10000 + today.Month * 100 + today.Day;
            }
            DailyKey = dailyKey;
            Restart();
        }

        public void Restart()
        {
            steps.Clear();
            Moves = Score = BestCombo = TargetScore = SandTotal = 0;
            Array.Clear(Goals, 0, Goals.Length);
            Array.Clear(Sand, 0, Cells);
            Configure();
            Array.Copy(Goals, Remaining, Goals.Length);
            foreach (int layers in Sand) SandTotal += layers;
            SandLeft = SandTotal;
            FillBoard();
        }

        // Stable across Unity Mono, IL2CPP and .NET. Never seeded with zero.
        int Next(int limit)
        {
            random ^= random << 13;
            random ^= random >> 17;
            random ^= random << 5;
            return (int)(random % (uint)limit);
        }

        void FillBoard()
        {
            do
            {
                for (int i = 0; i < Cells; i++)
                {
                    int color;
                    do { color = Next(Colors); } while (WouldMatch(i, color));
                    Board[i] = new Gem(color);
                }
            } while (!FindSwap(false, out _, out _));
        }

        public bool Move(int a, int b)
        {
            steps.Clear();
            if (Finished || a < 0 || a >= Cells || b < 0 || b >= Cells ||
                Math.Abs(a % Width - b % Width) + Math.Abs(a / Width - b / Width) != 1) return false;

            Identity();
            origins[a] = b;
            origins[b] = a;
            Swap(a, b);
            bool valid = Playable(a, b);
            if (valid) Moves++;
            Record(Phase.Swap, 0);
            if (!valid)
            {
                Swap(a, b);
                Record(Phase.Reject, 0);
                return false;
            }

            int combo = 0;
            while (MarkWave(a, b))
            {
                combo++;
                BestCombo = Math.Max(BestCombo, combo);
                Resolve(combo);
                Drop();
                Record(Phase.Fall, combo);
                a = b = -1; // Subsequent waves have no player swap or combo activation.
            }
            if (!Finished && !FindSwap(false, out _, out _)) Shuffle();
            return true;
        }

        void Resolve(int combo)
        {
            Identity();
            int points = comboBonus;
            for (int i = 0; i < Cells; i++)
            {
                if (!hit[i]) continue;
                int color = Board[i].Color;
                if (Remaining[color] > 0) Remaining[color]--;
                if (Sand[i] > 0)
                {
                    Sand[i]--;
                    SandLeft--;
                    points += 5;
                }
                points += 10;
                if (Board[i].Special != Special.Normal) points += 25;
                Special created = reward[i];
                if (created != Special.Normal) points += 30;
                Board[i] = created == Special.Normal ? new Gem(-1) : new Gem(color, created);
            }
            Score += points * Math.Min(combo, 5);
            Record(Phase.Clear, combo);
        }

        void Drop()
        {
            for (int x = 0; x < Width; x++)
            {
                int destination = Cells - Width + x;
                for (int i = destination; i >= 0; i -= Width)
                {
                    if (Board[i].Empty) continue;
                    Board[destination] = Board[i];
                    origins[destination] = i;
                    destination -= Width;
                }
                int source = x - Width;
                while (destination >= 0)
                {
                    Board[destination] = new Gem(Next(Colors));
                    origins[destination] = source;
                    source -= Width;
                    destination -= Width;
                }
            }
        }

        // Replacing a normal gem with a wild one cannot create a passive line.
        // An adjacent swap with the new pearl is always legal.
        internal bool CreatePearl(int index)
        {
            if (Finished || index < 0 || index >= Cells || Board[index].Special != Special.Normal)
                return false;
            steps.Clear();
            Board[index] = new Gem(Board[index].Color, Special.Rainbow);
            return true;
        }

        public void Mix()
        {
            steps.Clear();
            if (!Finished) Shuffle();
        }

        void Shuffle()
        {
            // Pick an unused piece at random for each position. Reject triples
            // as we go, rather than waiting for a whole random board to work.
            var old = (Gem[])Board.Clone();
            for (int attempt = 0; attempt < 128; attempt++)
            {
                Identity();
                int i = 0;
                bool changed = false;
                for (; i < Cells; i++)
                {
                    int j = i + Next(Cells - i);
                    int tries = 0;
                    while (tries < Cells - i)
                    {
                        Gem gem = old[origins[j]];
                        if (gem.Special == Special.Rainbow || !WouldMatch(i, gem.Color)) break;
                        if (++j == Cells) j = i;
                        tries++;
                    }
                    if (tries == Cells - i) break;
                    int origin = origins[j];
                    origins[j] = origins[i];
                    origins[i] = origin;
                    Board[i] = old[origin];
                    changed |= Board[i].Color != old[i].Color || Board[i].Special != old[i].Special;
                }
                if (i == Cells && changed && FindSwap(false, out _, out _))
                {
                    Record(Phase.Shuffle, 0);
                    return;
                }
            }
            // Exceptional, highly skewed bags: deal a fresh legal board while
            // preserving every earned power on its original square.
            do
            {
                FillBoard();
                for (int i = 0; i < Cells; i++)
                {
                    Board[i] = new Gem(Board[i].Color, old[i].Special);
                    origins[i] = i - Cells;
                }
            } while (!FindSwap(false, out _, out _));
            Record(Phase.Shuffle, 0);
        }

        void Identity()
        {
            for (int i = 0; i < Cells; i++) origins[i] = i;
        }

        void Swap(int a, int b)
        {
            Gem temp = Board[a];
            Board[a] = Board[b];
            Board[b] = temp;
        }

        void Record(Phase phase, int combo) => steps.Add(new Step(this, phase, origins, combo));
    }
}
