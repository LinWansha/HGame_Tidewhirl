"""Original short UI chimes and marimba tones, synthesized without samples."""
import math,struct,wave,pathlib
rate=24000
root=pathlib.Path(__file__).resolve().parents[1]/'Client/Tidewhirl/Assets/Resources/Audio'
root.mkdir(parents=True,exist_ok=True)
def cue(name,notes,length=.28,slide=0.0,gap=.064):
    samples=[0.] * int((length+gap*len(notes))*rate)
    for i,freq in enumerate(notes):
        for n in range(int(rate*length)):
            t=n/rate
            phase=2*math.pi*freq*(t+slide*t*t)
            env=(1-math.exp(-500*t))*math.exp(-6*t/length)*(1-t/length)
            samples[int(i*gap*rate)+n]+=env*(math.sin(phase)+.23*math.sin(phase*2.01)+.08*math.sin(phase*3.99))
    with wave.open(str(root/(name+'.wav')),'wb') as output:
        output.setparams((1,2,rate,0,'NONE','not compressed'))
        output.writeframes(b''.join(struct.pack('<h',int(v*9800)) for v in samples))
cue('tap',[720],.09,2)
cue('swap',[440,650],.1,1.7,.032)
cue('no',[290,220],.15,-1)
for i,f in enumerate([523,659,784,988,1175]): cue('pop'+str(i+1),[f,f*1.5],.26,.11,.04)
cue('mix',[392,494,587,784,988,1175],.22,.2,.057)
cue('win',[523,659,784,1046,988,1175,1568],.51,.006,.085)
cue('loss',[493,415,370,329],.47,-.02,.10)
