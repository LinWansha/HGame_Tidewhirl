using System;

namespace Tidewhirl
{
    public sealed partial class Puzzle
    {
        // Authored by chapter (10 levels). The offline balance tool replays
        // these exact seeds and checks move limits, hint solvability and goal variety.
        void Configure()
        {
            if (Mode != Mode.Campaign)
            {
                MoveLimit = Mode == Mode.Daily ? 25 : -1;
                Colors = Mode == Mode.Daily ? 6 : 5;
                random = Seed(Mode == Mode.Daily ? DailyKey : 62057 + Level);
                return;
            }

            int chapter = (Level - 1) / 10;
            int scene = (Level - 1) % 10;
            Colors = chapter < 2 || (scene == 0 && chapter < 8) ? 5 : 6;
            MoveLimit = Limits[Level - 1];
            random = Seed(Level);
            int a = Next(Colors);
            int b = (a + 1 + Next(Colors - 1)) % Colors;
            int c;
            do { c = Next(Colors); } while (c == a || c == b);
            int amount = 7 + chapter + scene / 3;
            if (Level <= 5)
            {
                Goals[a] = 6 + Level;
                Goals[b] = 5 + Level;
            }
            else if (chapter == 0)
            {
                PaintSand(0, Level - 2, 0);
                if (Level >= 8) Goals[a] = 8;
            }
            else
            {
                int grit = 6 + chapter + scene / 2;
                int layers = chapter < 3 ? 0 : 1 + (chapter - 3) * 2 / 3;
                switch (scene)
                {
                    case 0:
                    case 5:
                        Goals[a] = amount;
                        Goals[b] = amount - 1;
                        if (chapter > 1) Goals[c] = amount - (scene == 0 ? 4 : 2);
                        break;
                    case 2:
                        TargetScore = 800 + chapter * 130;
                        if (chapter > 2) Goals[a] = amount;
                        break;
                    case 7:
                        TargetScore = 900 + chapter * 140;
                        PaintSand(chapter + scene, grit - 3, layers);
                        break;
                    default:
                        PaintSand(chapter + scene, grit, layers);
                        if (scene != 1) Goals[a] = amount - 2;
                        if (scene == 8 || scene == 9) Goals[b] = amount - 3;
                        break;
                }
            }
            SelectLayout(Variants[Level - 1]);
        }

        static readonly int[] Variants =
        {
            33, 0, 1, 1, 1, 0, 4, 2, 1, 0,
            3, 16, 2, 2, 3, 1, 0, 4, 1, 3,
            3, 2, 0, 2, 7, 3, 1, 4, 4, 0,
            63, 0, 2, 3, 4, 2, 8, 3, 1, 10,
            53, 4, 2, 2, 7, 9, 5, 3, 30, 4,
            25, 18, 2, 2, 7, 9, 5, 10, 5, 2,
            29, 2, 7, 1, 3, 20, 6, 8, 3, 6,
            30, 11, 3, 3, 2, 24, 0, 9, 0, 9,
            0, 9, 24, 6, 13, 22, 1, 3, 7, 5,
            13, 6, 44, 4, 39, 50, 5, 26, 2, 15,
            50, 1, 32, 0, 8, 2, 7, 13, 19, 20,
            18, 5, 6, 6, 5, 17, 1, 12, 4, 47,
        };
        static readonly int[] Limits =
        {
            13, 13, 13, 13, 13, 16, 16, 16, 16, 16,
            19, 23, 20, 24, 25, 21, 26, 26, 27, 27,
            20, 24, 21, 25, 26, 22, 27, 27, 28, 28,
            21, 25, 22, 26, 27, 23, 28, 28, 29, 29,
            22, 26, 23, 27, 28, 24, 29, 29, 30, 30,
            23, 27, 24, 28, 29, 25, 30, 30, 31, 31,
            24, 28, 25, 29, 30, 26, 31, 31, 32, 32,
            25, 29, 26, 30, 31, 27, 32, 32, 33, 33,
            26, 30, 27, 31, 32, 28, 33, 33, 34, 34,
            27, 31, 28, 32, 33, 29, 34, 34, 35, 35,
            28, 32, 29, 33, 34, 30, 35, 35, 36, 36,
            29, 33, 30, 34, 35, 31, 36, 36, 37, 37,
        };

        void SelectLayout(int variant)
        {
            random = Seed(Level + variant * Levels);
        }

        static uint Seed(int value)
        {
            uint result = unchecked((uint)value * 0x9e3779b9u + 0x85ebca6bu);
            return result == 0 ? 1u : result;
        }

        // Choose from compact silhouettes. Resolve equal-distance shells using
        // the seed and split reinforced cells across the shape.
        void PaintSand(int shape, int size, int reinforced)
        {
            var priority = new int[Cells];
            for (int i = 0; i < Cells; i++)
            {
                int x = Math.Abs(2 * (i % Width) - 7);
                int y = Math.Abs(2 * (i / Width) - 7);
                int cost;
                switch (shape % 8)
                {
                    case 0: cost = x + y; break;                         // lagoon
                    case 1: cost = Math.Abs(x - y); break;               // diagonals
                    case 2: cost = Math.Min(x, y); break;                // cross
                    case 3: cost = Math.Abs(Math.Max(x, y) - 5); break;  // ring
                    case 4: cost = 14 - x - y; break;                    // islands
                    case 5: cost = Math.Abs(x - 5) + y; break;           // twin coves
                    case 6: cost = 7 - y; break;                         // banks
                    default: cost = Math.Abs(x + y - 6); break;          // diamond
                }
                if (x == 7 || y == 7) cost += 8;
                priority[i] = cost * 100 + Next(100);
            }
            for (int n = 0; n < size; n++)
            {
                int index = 0;
                for (int i = 1; i < Cells; i++) if (priority[i] < priority[index]) index = i;
                Sand[index] = n < reinforced ? 2 : 1;
                priority[index] = int.MaxValue;
            }
        }
    }
}
