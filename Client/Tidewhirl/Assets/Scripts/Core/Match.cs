using System;

namespace Tidewhirl
{
    public sealed partial class Puzzle
    {
        // Reused scratch buffers. Evaluating a hint touches neither the random
        // stream nor the timeline, and never consults future refill draws.
        readonly bool[] hit = new bool[Cells];
        readonly Special[] reward = new Special[Cells];
        readonly int[] groups = new int[Cells], priority = new int[Cells], pivot = new int[Cells];
        readonly int[] horizontal = new int[Cells], vertical = new int[Cells];
        readonly int[] queue = new int[Cells], counts = new int[6];
        int tail, comboBonus;

        public bool Hint(out int a, out int b)
        {
            a = b = -1;
            return !Finished && FindSwap(true, out a, out b);
        }

        bool FindSwap(bool rank, out int a, out int b)
        {
            a = b = -1;
            int best = int.MinValue;
            for (int i = 0; i < Cells; i++)
            {
                for (int stride = 1; stride <= Width; stride *= Width)
                {
                    int j = i + stride;
                    if (j >= Cells || (stride == 1 && j % Width == 0)) continue;
                    Swap(i, j);
                    if (Playable(i, j))
                    {
                        if (!rank)
                        {
                            Swap(i, j);
                            return true;
                        }
                        int value = Benefit(i, j);
                        if (value > best)
                        {
                            best = value;
                            a = i;
                            b = j;
                        }
                        // Crosses and paired bombs depend on which gem was dragged.
                        if (Board[i].Special != Special.Normal && Board[j].Special != Special.Normal)
                        {
                            value = Benefit(j, i);
                            if (value > best)
                            {
                                best = value;
                                a = j;
                                b = i;
                            }
                        }
                    }
                    Swap(i, j);
                }
            }
            return a >= 0;
        }

        int Benefit(int a, int b)
        {
            MarkWave(a, b);
            Array.Clear(counts, 0, counts.Length);
            int value = comboBonus;
            for (int i = 0; i < Cells; i++)
            {
                if (!hit[i]) continue;
                int color = Board[i].Color;
                value += 10;
                if (Board[i].Special != Special.Normal) value += 25;
                if (++counts[color] <= Remaining[color]) value += 75;
                if (Sand[i] > 0) value += Sand[i] == 2 ? 150 : 115;
                switch (reward[i])
                {
                    case Special.Rainbow: value += 230; break;
                    case Special.Bomb: value += 140; break;
                    case Special.Row:
                    case Special.Column: value += 95; break;
                }
            }
            return value;
        }

        int ColorAt(int i) => Board[i].Special == Special.Rainbow ? -1 : Board[i].Color;

        bool WouldMatch(int i, int color) =>
            (i % Width >= 2 && ColorAt(i - 1) == color && ColorAt(i - 2) == color) ||
            (i >= 2 * Width && ColorAt(i - Width) == color && ColorAt(i - 2 * Width) == color);

        bool FormsLine(int i)
        {
            int c = ColorAt(i);
            if (c < 0) return false;
            int x = i % Width;
            return WouldMatch(i, c)
                || (x >= 1 && x + 1 < Width && ColorAt(i - 1) == c && ColorAt(i + 1) == c)
                || (x + 2 < Width && ColorAt(i + 1) == c && ColorAt(i + 2) == c)
                || (i >= Width && i + Width < Cells && ColorAt(i - Width) == c && ColorAt(i + Width) == c)
                || (i + Width * 2 < Cells && ColorAt(i + Width) == c && ColorAt(i + Width * 2) == c);
        }

        bool Activates(int a, int b)
        {
            Special first = Board[a].Special, second = Board[b].Special;
            return first == Special.Rainbow || second == Special.Rainbow ||
                (first != Special.Normal && second != Special.Normal);
        }

        bool Playable(int a, int b) => Activates(a, b) || FormsLine(a) || FormsLine(b);

        bool MarkWave(int a, int b)
        {
            Array.Clear(hit, 0, Cells);
            Array.Clear(reward, 0, Cells);
            tail = comboBonus = 0;
            if (a >= 0 && Activates(a, b)) Pair(a, b);
            else if (!Scan(a, b)) return false;

            // Mark schedules an existing power once, even if several other
            // powers hit it simultaneously. A new reward waits until next wave.
            for (int q = 0; q < tail; q++)
            {
                int i = queue[q];
                Activate(i, Board[i].Special);
            }
            return true;
        }

        void Mark(int i)
        {
            if (hit[i]) return;
            hit[i] = true;
            if (Board[i].Special != Special.Normal) queue[tail++] = i;
        }

        // Union intersecting runs, so a complex match yields exactly one power.
        int Root(int i)
        {
            while (groups[i] != i) i = groups[i];
            return i;
        }

        bool Scan(int a, int b)
        {
            Array.Clear(horizontal, 0, Cells);
            Array.Clear(vertical, 0, Cells);
            Array.Clear(priority, 0, Cells);
            for (int i = 0; i < Cells; i++) groups[i] = i;
            bool found = false;
            for (int stride = 1; stride <= Width; stride *= Width)
            {
                int[] lengths = stride == 1 ? horizontal : vertical;
                for (int line = 0; line < Width; line++)
                {
                    int first = stride == 1 ? line * Width : line;
                    int end = first + Width * stride;
                    for (int i = first; i < end;)
                    {
                        int j = i + stride;
                        int color = ColorAt(i);
                        while (j < end && ColorAt(j) == color) j += stride;
                        int length = (j - i) / stride;
                        if (color >= 0 && length >= 3)
                        {
                            found = true;
                            int root = Root(i);
                            for (int k = i; k < j; k += stride)
                            {
                                groups[Root(k)] = root;
                                lengths[k] = length;
                                Mark(k);
                            }
                        }
                        i = j;
                    }
                }
            }
            if (!found) return false;
            for (int i = 0; i < Cells; i++)
            {
                int h = horizontal[i], v = vertical[i];
                Special type = h >= 5 || v >= 5 ? Special.Rainbow :
                    h >= 3 && v >= 3 ? Special.Bomb :
                    h == 4 ? Special.Row : v == 4 ? Special.Column : Special.Normal;
                if (type == Special.Normal) continue;
                int root = Root(i);
                int rank = (type == Special.Rainbow ? 300 : type == Special.Bomb ? 200 : 100)
                    + (i == b ? 20 : i == a ? 10 : 0);
                if (rank <= priority[root]) continue;
                if (priority[root] > 0) reward[pivot[root]] = Special.Normal;
                priority[root] = rank;
                pivot[root] = i;
                reward[i] = type;
            }
            return true;
        }

        void Pair(int a, int b)
        {
            hit[a] = hit[b] = true;
            Special first = Board[a].Special, second = Board[b].Special;
            comboBonus = first != Special.Normal && second != Special.Normal ? 100 : 0;
            if (first == Special.Rainbow && second == Special.Rainbow)
            {
                for (int i = 0; i < Cells; i++) Mark(i);
            }
            else if (first == Special.Rainbow || second == Special.Rainbow)
            {
                int partner = first == Special.Rainbow ? b : a;
                for (int i = 0; i < Cells; i++)
                {
                    if (ColorAt(i) != Board[partner].Color) continue;
                    Mark(i);
                    Activate(i, Board[partner].Special);
                }
            }
            else if (first == Special.Bomb && second == Special.Bomb) Area(b, 3, 3);
            else
            {
                int radius = first == Special.Bomb || second == Special.Bomb ? 1 : 0;
                Area(b, Width, radius);
                Area(b, radius, Width);
            }
        }

        void Activate(int i, Special type)
        {
            switch (type)
            {
                case Special.Row: Area(i, Width, 0); break;
                case Special.Column: Area(i, 0, Width); break;
                case Special.Bomb: Area(i, 1, 1); break;
                case Special.Rainbow:
                    Array.Clear(counts, 0, counts.Length);
                    int best = 0;
                    for (int k = 0; k < Cells; k++)
                    {
                        int color = ColorAt(k);
                        if (!hit[k] && color >= 0 && ++counts[color] > counts[best]) best = color;
                    }
                    for (int k = 0; k < Cells; k++) if (ColorAt(k) == best) Mark(k);
                    break;
            }
        }

        void Area(int i, int dx, int dy)
        {
            int cx = i % Width, cy = i / Width;
            for (int y = Math.Max(0, cy - dy); y <= Math.Min(Width - 1, cy + dy); y++)
                for (int x = Math.Max(0, cx - dx); x <= Math.Min(Width - 1, cx + dx); x++)
                    Mark(y * Width + x);
        }
    }
}
