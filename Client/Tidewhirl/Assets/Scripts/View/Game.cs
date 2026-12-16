using System;

namespace Tidewhirl
{
    // Shared by the Unity player and the standalone browser preview.
    public sealed partial class Game
    {
        enum Page { Play, Pause, Map, Rules, Powers, Info, Result, Restart, Daily, Zen, Leave }
        readonly IPort host;
        readonly int[] stars = new int[Puzzle.Levels + 1];
        readonly string privacyUrl, supportUrl;
        Puzzle game;
        Page page, previous;
        bool sound, newBest;
        int unlocked, island, requested, record;
        int pearlCell;
        float pearlTime;
        int selected = -1, hintA = -1, hintB = -1, charge, stepIndex = -1;
        float clock, idle, phaseTime, pageTime, noticeTime, runTime;
        float scale, offsetX, offsetY, height, boardY, toolbarY, hudY, extra;
        string notice;
        Step Current => stepIndex < 0 ? null : game.Steps[stepIndex];
        const int Full = 5;
        const float Mid = 195;
        static float Clamp(float n) => Math.Min(1, Math.Max(0, n));
        static float Sin(float t) => (float)Math.Sin(t);
        static float X(int i) => 41 + 44 * (i & 7);
        float Y(int i) => boardY - 154 + 44 * (i >> 3);
        int Slot(float x, float y)
        {
            int col = (int)Math.Floor((x - 19) / 44);
            int row = (int)Math.Floor((y - boardY + 176) / 44);
            return col >= 0 && col < 8 && row >= 0 && row < 8 ? row * 8 + col : -1;
        }

        public Game(IPort port, string privacy = null, string support = null)
        {
            host = port;
            privacyUrl = privacy;
            supportUrl = support;
            sound = port.Read("audio", 1) != 0;
            unlocked = Math.Min(Puzzle.Levels, Math.Max(1, host.Read("level", 1)));
            for (int i = 1; i <= Puzzle.Levels; i++)
                stars[i] = Math.Max(0, Math.Min(3, port.Read("star" + i, 0)));
            Start(unlocked);
        }

        void Start(int level, Mode mode = Mode.Campaign)
        {
            game = new Puzzle(level, mode);
            record = mode == Mode.Zen ? host.Read("zen", 0) :
                mode == Mode.Daily && host.Read("date", 0) == game.DailyKey ? host.Read("daily", 0) : 0;
            charge = 0;
            stepIndex = -1;
            newBest = false;
            pearlTime = noticeTime = runTime = 0;
            ResetInput();
            Open(Page.Play);
        }

        void ResetInput()
        {
            selected = hintA = hintB = -1;
            idle = 0;
        }
        void Open(Page p)
        {
            page = p;
            pageTime = 0;
        }
        void Say(string id)
        {
            notice = id;
            noticeTime = 2.2f;
        }
        void Audio(string id) { if (sound) host.Sound(id); }

        public void Back()
        {
            if (stepIndex >= 0) return;
            switch (page)
            {
                case Page.Play: ResetInput(); Open(Page.Pause); break;
                case Page.Map: Open(previous); break;
                case Page.Leave: Open(Page.Map); break;
                case Page.Rules: case Page.Info: case Page.Daily: case Page.Zen: Open(Page.Pause); break;
                case Page.Powers: Open(Page.Rules); break;
                case Page.Result: ShowMap(); break;
                default: Open(Page.Play); break;
            }
        }

        public void Swipe(float x, float y, float x1, float y1)
        {
            if (scale <= 0 || stepIndex >= 0) return;
            if (page != Page.Play) { Tap(x,y); return; }
            int a = Slot((x-offsetX)/scale,(y-offsetY)/scale);
            if (a < 0) { Tap(x,y); return; }
            float dx = x1-x, dy = y1-y;
            int b = a + (Math.Abs(dx) > Math.Abs(dy) ? Math.Sign(dx) : 8 * Math.Sign(dy));
            if (b >= 0 && b < 64 && Adjacent(a,b)) Exchange(a,b);
        }
        static bool Adjacent(int a, int b)
            => Math.Abs(a%8-b%8) + Math.Abs(a/8-b/8) == 1;

        public void Tap(float x, float y)
        {
            if (scale <= 0 || stepIndex >= 0) return;
            x = (x-offsetX)/scale;
            y = (y-offsetY)/scale;
            if (page != Page.Play) { MenuInput(x, y-height/2); return; }
            if (Math.Abs(y - TopY) <= 30 && (x < 70 || x > 320))
            {
                ResetInput();
                Audio("tap");
                if (x < 70) Open(Page.Pause); else ShowMap();
                return;
            }
            if (Math.Abs(y-toolbarY) < 49 && x >= 36 && x <= 354)
            {
                int target = selected;
                ResetInput();
                Audio("tap");
                if (x < 142) { game.Hint(out hintA,out hintB); Say("guide"); }
                else if (x < 248)
                {
                    if (charge < Full) Say("lockedTip");
                    else if (target < 0)
                    {
                        charge = 0; game.Mix(); Animate(); Say("boosted");
                    }
                    else if (game.CreatePearl(target))
                    {
                        charge = 0;
                        pearlCell = target;
                        pearlTime = .52f;
                        Say("prismTip");
                        Audio("mix");
                    }
                    else Say("needNormal");
                }
                else Open(Page.Restart);
                return;
            }
            int s = Slot(x,y);
            if (s >= 0 && selected >= 0 && Adjacent(selected,s)) { Exchange(selected,s); return; }
            selected = selected == s ? -1 : s;
            hintA = hintB = -1;
            idle = noticeTime = 0;
            if (selected >= 0) Audio("tap");
        }
        void Exchange(int a, int b)
        {
            ResetInput();
            noticeTime = 0;
            bool valid = game.Move(a,b);
            if (!valid) Say("rejected");
            if (game.Steps.Count == 0) return;
            Animate();
            // Save completed turns before playing the last frame, even if the app backgrounds.
            if (!valid) return;
            if (game.Mode == Mode.Zen && game.Score > record)
            {
                record = game.Score;
                host.Save("zen",record);
            }
            if (!game.Won) return;
            if (game.Mode == Mode.Daily)
            {
                newBest = game.Score > record;
                record = Math.Max(game.Score, record);
                host.Save("date",game.DailyKey);
                host.Save("daily",record);
            }
            else if (game.Mode == Mode.Campaign)
            {
                stars[game.Level] = Math.Max(stars[game.Level], game.Stars);
                host.Save("star"+game.Level,stars[game.Level]);
                unlocked = Math.Min(Puzzle.Levels,Math.Max(unlocked,game.Level+1));
                host.Save("level",unlocked);
            }
        }

        void Animate()
        {
            stepIndex = 0;
            phaseTime = 0;
            BeginStep();
        }

        static readonly string[] Notes = { "pop1","pop2","pop3","pop4","pop5" };
        void BeginStep()
        {
            Step s = Current;
            switch (s.Phase)
            {
                case Phase.Swap: Audio("swap"); break;
                case Phase.Reject: Audio("no"); break;
                case Phase.Clear:
                    bool power = false;
                    var before = game.Steps[stepIndex-1].Board;
                    for (int i = 0; i < 64; i++)
                        if (s.Board[i].Special != before[i].Special || (s.Board[i].Empty && before[i].Special != Special.Normal))
                            power = true;
                    if (s.Combo > 1 || power)
                    {
                        int old = charge;
                        charge = Math.Min(Full, charge+1);
                        if (old < Full && charge == Full) Say("ready");
                    }
                    Audio(Notes[Math.Min(s.Combo,5)-1]);
                    break;
                case Phase.Shuffle:
                    Audio("mix");
                    if (stepIndex > 0) Say("stuck");
                    break;
            }
        }
        static float Duration(Step s)
        {
            switch (s.Phase)
            {
                case Phase.Fall: return .235f;
                case Phase.Shuffle: return .52f;
                case Phase.Clear: return .20f;
                default: return .135f;
            }
        }
        void Advance(float dt)
        {
            clock += dt;
            pageTime += dt;
            if (page != Page.Play) return;
            runTime += dt;
            noticeTime -= dt;
            pearlTime -= dt;
            if (stepIndex < 0)
            {
                idle += dt;
                if (idle > (game.Level == 1 && game.Moves == 0 ? 3.5f : 9f)
                    && selected < 0 && hintA < 0) game.Hint(out hintA,out hintB);
                return;
            }
            phaseTime += dt;
            while (stepIndex >= 0 && phaseTime >= Duration(Current))
            {
                phaseTime -= Duration(Current);
                if (++stepIndex < game.Steps.Count) BeginStep();
                else
                {
                    stepIndex = -1;
                    if (game.Finished)
                    {
                        Audio(game.Won ? "win" : "loss");
                        Open(Page.Result);
                    }
                }
            }
        }

        public void Frame(float dt, float width, float screenHeight)
        {
            if (width <= 0 || screenHeight <= 0) return;
            scale = Math.Min(width / 390f, screenHeight / 655f);
            height = Math.Min(910, screenHeight / scale);
            extra = height-655;
            offsetX = (width-390*scale)/2;
            offsetY = (screenHeight-height*scale)/2;
            boardY = 361 + extra*.55f;
            hudY = boardY - 235;
            toolbarY = boardY + 245 + extra*.26f;
            Advance(Math.Min(.1f,Math.Max(0,dt)));
            host.Draw("bay",0,0,width,screenHeight,0xffffffff,0);
            DrawHud();
            DrawBoard();
            DrawToolbar();
            if (page != Page.Play)
            {
                host.Draw("",0,0,width,screenHeight,0x021440a3,0);
                DrawMenu();
            }
        }
    }
}
