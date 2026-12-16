using System;

namespace Tidewhirl
{
    public sealed partial class Game
    {
        static readonly string[] Names={"isle0","isle1","isle2","isle3","isle4","isle5"};
        static readonly string[] Islands={"island0","island1","island2","island3","island4","island5"};
        static readonly string[] Guide={"lineA","lineB","lineC","lineD","lineE","lineF"};
        static readonly string[] Powers={"rule1","rule2","rule3","rule4","rule5","rule6"};

        void ShowMap()
        {
            island=((game.Mode==Mode.Campaign?game.Level:unlocked)-1)/20;
            previous=page;
            Open(Page.Map);
        }

        void Button(string text,float cy,string tint="buttonleaf",float x=Mid,float width=226)
        {
            Art(tint,x,cy,width);
            Art(text,x,cy-2,Math.Min(Sizes[text].w,width-18));
        }
        void Label(string id,float y) => Art(id,Mid,y,Math.Min(296,Sizes[id].w));

        void DrawMenu()
        {
            float y=height/2;
            Art("card",Mid,y);
            if (page!=Page.Result)
                Round("roundpink","close",344,y-207,43);
            switch (page)
            {
                case Page.Pause:
                    Art("paused",Mid,y-194);
                    Button("resume",y-133);
                    Button("daily",y-75,"buttonsun");
                    Button("zen",y-17,"buttonviolet");
                    Button("isles",y+41,"buttonaqua");
                    Button("rules",y+99,"buttonaqua");
                    Button(sound?"on":"off",y+167,"buttondark",126,147);
                    Button("information",y+167,"buttondark",270,112);
                    break;
                case Page.Info:
                    Art("logo",Mid,y-151,230);
                    Label("version",y-96);
                    Label("offlineA",y-47); Label("offlineB",y-22); Label("offlineC",y+3);
                    Label("credit",y+40);
                    if (!string.IsNullOrEmpty(privacyUrl)) Button("privacy",y+104,"buttonaqua");
                    else Label("demo",y+98);
                    if (!string.IsNullOrEmpty(supportUrl)) Button("support",y+163);
                    else Button("okay",y+160);
                    break;
                case Page.Rules:
                case Page.Powers:
                    bool power=page==Page.Powers;
                    Art(power?"power":"how",Mid,y-188);
                    for (int i=0;i<3;i++) Piece(new Gem(power?i:0,
                        !power?Special.Normal:i==0?Special.Row:i==1?Special.Bomb:Special.Rainbow),
                        136+i*59,y-119,50);
                    var lines=power?Powers:Guide;
                    for (int i=0;i<lines.Length;i++) Label(lines[i],y-49+i*29);
                    Button(power?"okay":"powerButton",y+164);
                    break;
                case Page.Map:
                    DrawMap(y); break;
                case Page.Result:
                    DrawResult(y); break;
                case Page.Zen: case Page.Daily:
                    bool daily=page==Page.Daily;
                    Art(daily?"dailyAsk":"zenAsk",Mid,y-182);
                    Art(daily?"gem1":"gem6",Mid,y-94,85,1,Sin(clock*2)*8);
                    Label(daily?"dailyA":"zenA",y-21);
                    Label(daily?"dailyB":"zenB",y+10);
                    if (daily) Label("dailyC",y+41);
                    Button("go",y+103);
                    Button("stay",y+163,"buttonaqua");
                    break;
                case Page.Leave: case Page.Restart:
                    Art(page==Page.Restart?"really":"resetWarn",Mid,y-172);
                    Round("roundaqua","restart",Mid,y-83,81);
                    Label("resetA",y-5); Label("resetB",y+24);
                    Button("stay",y+93);
                    Button(page==Page.Restart?"yes":"go",y+155,"buttonpink");
                    break;
            }
        }

        void DrawMap(float y)
        {
            Art(Names[island],Mid,y-196);
            Round("roundaqua","left",65,y-127,43);
            Round("roundaqua","right",325,y-127,43);
            bool locked=unlocked<=island*20;
            Art(Islands[island],Mid,y-128,239,locked?.35f:1);
            if (locked) Art("lock",Mid,y-127,41);
            for (int i=0;i<20;i++)
            {
                int level=island*20+i+1;
                float x=75+i%5*60, cy=y-59+i/5*58;
                Art(level<=unlocked?"tiny":"shade",x,cy,55);
                if (level>unlocked) Art("lock",x,cy-2,29,.8f);
                else
                {
                    Num(level,x,cy-6,.82f);
                    for (int k=0;k<3;k++) Art(stars[level]>k?"gem1":"stub",x+(k-1)*11,cy+10,11);
                }
            }
            int total=0;
            foreach (int n in stars) total+=n;
            Art("gem1",Mid-26,y+171,33);
            Num(total,Mid+17,y+172,.98f);
        }

        string ResultTitle()
        {
            if (game.Mode==Mode.Daily) return "endDay";
            if (!game.Won) return "lost";
            if (game.Level==Puzzle.Levels && Array.IndexOf(stars,0,1)==-1) return "done";
            return game.Level%20==0?"victory":"winner";
        }

        void DrawResult(float y)
        {
            bool daily=game.Mode==Mode.Daily;
            Art(ResultTitle(),Mid,y-183);
            for (int i=0;i<3;i++)
            {
                float t=Clamp((pageTime-.13f*i)*5);
                float w=i==1?90:70;
                float x=Mid+(i-1)*84,sy=y-(i==1?104:85);
                Art("stub",x,sy,w*.87f);
                if (i<game.Stars && t>0)
                    Art("gem1",x,sy,w*(t+.3f*Sin(t*3.14f)),1,(i-1)*11);
            }
            if (game.Won)
                for (int i=0;i<18;i++)
                {
                    float t=(clock*.48f+i*.73f)%1;
                    Art("spark",40+(i*47)%300,y-187+174*t,10+6*Sin(t*3.14f),Sin(t*3.14f),90*t);
                }
            Art("scoreSmall",144,y-12); Num(game.Score,245,y-12,.98f,false,95);
            Art(daily?"record":"chain",144,y+24);
            Num(daily?record:game.BestCombo,245,y+24,.98f,false,95);
            if (newBest) Art("gold",Mid,y+60);
            else if (!daily && game.Won && game.Level%20==0 && game.Level<Puzzle.Levels)
            {
                Art("bubble",Mid,y+60,238);
                Art("earned",Mid,y+58);
            }
            string play=daily?"again":!game.Won?"try":game.Level==Puzzle.Levels?"again":"next";
            Button(play,y+111);
            Button("isles",y+170,"buttonaqua");
        }

        void MenuInput(float x,float y)
        {
            if (pageTime<.12f) return;
            if (page!=Page.Result && x>=319 && x<=370 && Math.Abs(y+207)<26)
            { Audio("tap"); Back(); return; }
            if (x<40 || x>350) return;
            bool Hit(float center) => Math.Abs(x-Mid)<114 && Math.Abs(y-center)<26;
            Audio("tap");
            switch (page)
            {
                case Page.Pause:
                    if (Hit(-133)) Open(Page.Play);
                    else if (Hit(-75)) Open(Page.Daily);
                    else if (Hit(-17)) Open(Page.Zen);
                    else if (Hit(41)) ShowMap();
                    else if (Hit(99)) Open(Page.Rules);
                    else if (Math.Abs(y-167)<24)
                    {
                        if (x>=51 && x<202)
                        {
                            sound=!sound; host.Save("audio",sound?1:0);
                            if (sound) Audio("tap");
                        }
                        else if (x>210 && x<330) Open(Page.Info);
                    }
                    break;
                case Page.Info:
                    if (Hit(104) && !string.IsNullOrEmpty(privacyUrl)) host.Link(privacyUrl);
                    if (Hit(163))
                    {
                        if (!string.IsNullOrEmpty(supportUrl)) host.Link(supportUrl);
                        else Back();
                    }
                    break;
                case Page.Map:
                    if (Math.Abs(y+127)<27 && (x<90||x>300))
                    {
                        island=(island+(x<90?5:1))%6;
                        return;
                    }
                    int col=(int)Math.Floor((x-45)/60), row=(int)Math.Floor((y+88)/58);
                    if (col<0 || col>=5 || row<0 || row>=4) return;
                    requested=island*20+row*5+col+1;
                    if (requested>unlocked) { Audio("no"); return; }
                    if (game.Moves>0 && !game.Finished) Open(Page.Leave);
                    else Start(requested);
                    break;
                case Page.Powers: if (Hit(164)) Open(Page.Play); break;
                case Page.Rules: if (Hit(164)) Open(Page.Powers); break;
                case Page.Daily: case Page.Zen:
                    if (Hit(103)) Start(1,page==Page.Zen?Mode.Zen:Mode.Daily);
                    else if (Hit(163)) Open(Page.Play);
                    break;
                case Page.Leave: case Page.Restart:
                    if (Hit(93)) Open(Page.Play);
                    else if (Hit(155))
                    {
                        if (page==Page.Leave) Start(requested);
                        else Start(game.Level,game.Mode);
                    }
                    break;
                case Page.Result:
                    if (pageTime<.35f) break;
                    if (Hit(111))
                    {
                        bool next=game.Mode==Mode.Campaign && game.Won && game.Level<Puzzle.Levels;
                        Start(next?game.Level+1:game.Level,game.Mode);
                    }
                    else if (Hit(170)) ShowMap();
                    break;
            }
        }
    }
}
