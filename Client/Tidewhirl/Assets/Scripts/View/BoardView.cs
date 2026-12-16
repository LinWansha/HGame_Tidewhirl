using System;

namespace Tidewhirl
{
    public sealed partial class Game
    {
        static readonly string[] Gems = { "gem0","gem1","gem2","gem3","gem4","gem5","gem6" };
        static readonly string[] Dark = { "n0","n1","n2","n3","n4","n5","n6","n7","n8","n9" };
        static readonly string[] Light = { "w0","w1","w2","w3","w4","w5","w6","w7","w8","w9" };
        float TopY => 33 + extra*.125f;

        // Sprite coordinates are centered in a 390-unit portrait canvas.
        void Art(string id, float x, float y, float width=0, float alpha=1, float degrees=0)
        {
            if (alpha <= 0 || width < 0) return;
            var s = Sizes[id];
            if (width == 0) width = s.w;
            float h = width*s.h/s.w;
            host.Draw(id,offsetX + (x-width/2)*scale, offsetY + (y-h/2)*scale,
                width*scale,h*scale,0xffffff00u|(uint)(255*Clamp(alpha)),degrees);
        }

        void Num(int number,float x,float y,float size=1,bool pale=false,float maxWidth=80)
        {
            int n = Math.Max(0,number), digits=1;
            for (int a=n;a>=10;a/=10) digits++;
            float stride = Math.Min(size*14,maxWidth/digits);
            float right = x + (digits-1)*stride/2;
            var alphabet = pale ? Light : Dark;
            for (int d=0;d<digits;d++)
            {
                string id = alphabet[n%10];
                Art(id,right-d*stride,y,Sizes[id].w*stride/14);
                n /= 10;
            }
        }

        void Round(string color,string icon,float x,float y,float w)
        {
            Art(color,x,y,w);
            Art(icon,x,y-2,w*.90f);
        }

        void DrawHud()
        {
            float span = Clamp(extra/148);
            Art("logo",Mid,27+span*21,176+span*51);
            Round("roundaqua","pause",38,TopY,49);
            Round("roundleaf","map",352,TopY,49);
            float tagY=62+span*34;
            Art("tag",Mid,tagY,116);
            if (game.Mode == Mode.Campaign)
            {
                Art("start",Mid-15,tagY-2,50);
                Num(game.Level,Mid+26,tagY-2,.81f,true);
            }
            else Art(game.Mode == Mode.Zen?"zenTitle":"dailyTitle",Mid,tagY-2);
            Step s=Current;
            int left=s?.MovesLeft ?? game.MovesLeft;
            int points=s?.Score ?? game.Score;
            Art("hud",Mid,hudY);
            Art("moves",60,hudY-17,62);
            if (left>=0) Num(left,60,hudY+10,1.52f,true);
            else Num(game.Moves,60,hudY+10,1.12f,true,68);
            Art("score",322,hudY-17,59);
            Num(points,322,hudY+10,1.18f,true,68);
            bool campaign=game.Mode==Mode.Campaign;
            Art(campaign?"goal":"best",Mid,hudY-35,campaign?52:45);
            if (!campaign)
            {
                Art("gem1",Mid-51,hudY+2,37);
                Num(record,Mid+16,hudY+4,1.08f,false,110);
                return;
            }
            int n=(game.SandTotal>0?1:0)+(game.TargetScore>0?1:0);
            for (int i=0;i<6;i++) if (game.Goals[i]>0) n++;
            float gap=n==3?57:76;
            float x=Mid-(n-1)*gap/2;
            for (int i=0;i<6;i++) if (game.Goals[i]>0)
            {
                Goal(Gems[i],x,(s?.Remaining ?? game.Remaining)[i]);
                x+=gap;
            }
            if (game.SandTotal>0)
            {
                Goal("sand2",x,s?.SandLeft??game.SandLeft);
                x+=gap;
            }
            if (game.TargetScore>0) Goal("trophy",x,Math.Max(0,game.TargetScore-points));
        }

        void Goal(string art, float x, int remaining)
        {
            Art(art,x,hudY-5,art=="sand2"?29:36,remaining==0?.55f:1);
            if (remaining==0) Art("tick",x,hudY+16,24);
            else Num(remaining,x,hudY+21,.84f,false,70);
        }

        string Tip()
        {
            if (noticeTime > 0) return notice;
            if (selected >= 0) return charge==Full?"convert":"swap";
            if (game.MovesLeft==1) return "last";
            if (game.Mode==Mode.Daily) return "dailyTip";
            if (game.Mode==Mode.Zen) return "zenTip";
            if (game.Moves==0 && game.Level==1) return "intro";
            if (charge==Full) return ((int)(idle/3))%2==0?"ready":"pickTip";
            for (int i=0;i<64;i++) if (game.Board[i].Special==Special.Rainbow) return "prismTip";
            if (game.SandLeft>0) return "sandTip";
            if (game.TargetScore>game.Score) return "scoreTip";
            return game.Level<2?"more":game.Moves%5==3?"swapSpecial":"four";
        }

        void DrawToolbar()
        {
            float y=boardY+202+extra*.092f;
            Art("bubble",Mid,y,298,.92f);
            var id=Tip();
            Art(id,Mid,y-2,Math.Min(Sizes[id].w,270));
            y=toolbarY;
            Round("roundsun","hint",89,y,54);
            bool ready=charge==Full;
            if (ready) Art("ring",Mid,y,67+3*Sin(clock*6),.7f);
            Art(ready?"roundleaf":"roundviolet",Mid,y,60);
            Art("mix",Mid,y-4,49,1,ready?clock*80:0);
            for (int i=0;i<Full;i++) Art(i<charge?"charge":"slot",Mid+(i-2)*9,y+15,9);
            Round("roundaqua","restart",301,y,54);
            Art("hintText",89,y+34);
            Art("mixText",Mid,y+34);
            Art("retryText",301,y+34);
        }

        void Piece(Gem gem,float x,float y,float w,float a=1,float rotation=0)
        {
            if (gem.Empty || w<.1f || a<=0) return;
            bool pearl=gem.Special==Special.Rainbow;
            Art(pearl?Gems[6]:Gems[gem.Color],x,y,w,a,rotation);
            switch (gem.Special)
            {
                case Special.Row: case Special.Column:
                    Art("stripe",x,y,w*1.08f,a,gem.Special==Special.Column?90:0); break;
                case Special.Bomb: Art("bomb",x,y,w*1.14f,a); break;
                case Special.Rainbow: Art("spark",x+w*.26f,y-w*.28f,w*.4f,a,clock*65); break;
            }
        }

        void DrawBoard()
        {
            Art("board",Mid,boardY,372);
            Step s=Current;
            int[] sand=s?.Sand ?? game.Sand;
            for (int i=0;i<64;i++) if (sand[i]>0)
                Art(sand[i]==1?"sand1":"sand2",X(i),Y(i),44);
            if (s==null)
            {
                for (int i=0;i<64;i++)
                {
                    float x=X(i), y=Y(i), w=43;
                    if (selected==i || i==hintA || i==hintB)
                    {
                        float pulse=Sin(clock*6);
                        Art("selected",x,y,48,selected==i?1:.73f+pulse*.25f);
                        w=44+pulse*2;
                        if (selected==i) y-=3;
                    }
                    if (runTime<.48f) w*=Clamp((runTime-i*.003f)*6);
                    Piece(game.Board[i],x,y,w);
                }
                if (pearlTime>0)
                {
                    float k=Clamp(pearlTime/.52f);
                    Art("ring",X(pearlCell),Y(pearlCell),46+(1-k)*56,k);
                    for (int i=0;i<8;i++)
                        Art("spark",X(pearlCell)+Sin(i*.785f+k)*39,Y(pearlCell)+Sin(i*.785f+k+1.57f)*39,13*k,k);
                }
                if (hintA>=0 && hintB>=0)
                {
                    float t=.5f+Sin(clock*6)*.065f;
                    Art("arrow",X(hintA)*(1-t)+X(hintB)*t,Y(hintA)*(1-t)+Y(hintB)*t,30,1,
                        hintB-hintA==1?0:hintB-hintA==-1?180:hintB>hintA?90:-90);
                }
                return;
            }
            float t0=Clamp(phaseTime/Duration(s));
            float ease=t0*t0*(3-2*t0);
            if (s.Phase==Phase.Clear) { Burst(s,t0); return; }
            for (int i=0;i<64;i++)
            {
                int from=s.From[i];
                float x=X(i),y=Y(i),w=43,a=1,angle=0;
                if (from!=i)
                {
                    if (s.Phase==Phase.Shuffle)
                    {
                        float k=Sin(t0*3.14159f);
                        float u=from<0?x:X(from),v=from<0?y:Y(from);
                        x=(u+(x-u)*ease)*(1-k)+Mid*k;
                        y=(v+(y-v)*ease)*(1-k)+boardY*k;
                        w*=1-k*.76f;
                        angle=360*t0;
                    }
                    else if (s.Phase==Phase.Fall)
                    {
                        float fall=t0<.81f?t0*t0/.6561f:1;
                        y=Y(from)+(y-Y(from))*fall;
                        if (t0>.81f) y-=3.5f*Sin((t0-.81f)*16.53f);
                        a=Clamp((y-boardY+176)/22);
                        y=Math.Max(boardY-154,y);
                        w*=a;
                    }
                    else
                    {
                        x=X(from)+(x-X(from))*ease;
                        y=Y(from)+(y-Y(from))*ease;
                        w+=Sin(t0*3.14159f)*(from<i?5:-5);
                    }
                }
                Piece(s.Board[i],x,y,w,a,angle);
            }
            if (s.Phase==Phase.Fall && s.Combo>=2)
            {
                string shout=s.Combo==2?"cool":s.Combo==3?"great":s.Combo==4?"amazing":"huge";
                Art(shout,Mid,boardY-10-30*t0,Sizes[shout].w*(1+Sin(t0*3.14f)*.16f),Clamp((1-t0)*5));
            }
        }

        void Burst(Step s,float t)
        {
            Gem[] before=game.Steps[stepIndex-1].Board;
            for (int i=0;i<64;i++)
            {
                float x=X(i),y=Y(i);
                if (!s.Board[i].Empty)
                {
                    float bump=before[i].Special==s.Board[i].Special?0:10*Sin(t*3.14f);
                    Piece(s.Board[i],x,y,43+bump);
                    continue;
                }
                Piece(before[i],x,y,43*(1-t*t),1-t*t,25*t);
            }
            for (int i=0;i<64;i++) if (s.Board[i].Empty)
            {
                float x=X(i), y=Y(i);
                if (before[i].Special==Special.Row) Art("beam",Mid,y,352,1-t);
                if (before[i].Special==Special.Column) Art("beam",x,boardY,352,1-t,90);
                if (before[i].Special==Special.Bomb) Art("ring",x,y,61+94*t,1-t);
                Art("ring",x,y,16+42*t,1-t);
                for (int j=0;j<4;j++)
                {
                    float dir=i*.481f+j*1.571f;
                    float d=6+27*t;
                    Art("spark",x+d*Sin(dir),y+d*Sin(dir+1.57f),13-6*t,1-t*t,90*t);
                }
            }
        }
    }
}
