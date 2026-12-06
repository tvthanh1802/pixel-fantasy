"""Original one-shot sound design. No recordings, soundfonts or third-party samples."""
import math, random, wave, struct, pathlib
RATE=22050

def generate(root):
    root.mkdir(parents=True, exist_ok=True)
    for name, seed, duration in [('wand',74,.48),('blade',75,.30),('bow',76,.34),('staff',77,.55),('fishing',78,.42)]:
        rng=random.Random(seed); previous=0.; samples=[]
        for i in range(round(RATE*duration)):
            t=i/RATE; noise=rng.uniform(-1,1); previous=.87*previous+.13*noise
            attack=min(1,t/.009); end=min(1,(duration-t)/.055)
            if name=='wand':
                x=.16*math.sin(2*math.pi*(360*t+330*t*t))*math.exp(-5*t)+.30*previous*math.exp(-8*t)
            elif name=='blade':
                x=.45*(noise-previous)*math.exp(-((t-.065)/.045)**2)+.09*math.sin(2*math.pi*740*t)*math.exp(-18*t)
            elif name=='bow':
                x=.38*math.sin(2*math.pi*(210*t-120*t*t))*math.exp(-22*t)+.10*noise*math.exp(-12*t)
            elif name=='staff':
                x=(.22*math.sin(2*math.pi*(190*t+450*t*t))+.10*math.sin(2*math.pi*760*t))*math.exp(-7*t)
            else:
                x=.42*previous*math.exp(-10*t)+.17*math.sin(2*math.pi*(170*t-80*t*t))*math.exp(-16*t)
            samples.append(struct.pack('<h', round(max(-.95,min(.95,x*attack*end))*32767)))
        with wave.open(str(root/f'v74_{name}.wav'),'wb') as w:
            w.setparams((1,2,RATE,0,'NONE','not compressed')); w.writeframes(b''.join(samples))

if __name__=='__main__':
    generate(pathlib.Path(__file__).resolve().parents[2]/'assets/audio/world')
