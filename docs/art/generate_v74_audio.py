"""Original PixelFantasy synthesis, no soundfonts or external samples."""
import numpy as np
import wave, subprocess, pathlib
R=22050
root=pathlib.Path(__file__).resolve().parents[2]/'assets/audio'
def write(path,x):
    x=np.asarray(x); x=np.clip(x,-.95,.95)
    tmp=path.with_suffix('.wav')
    with wave.open(str(tmp),'wb') as w:
        w.setparams((1,2,R,0,'NONE','not compressed'));w.writeframes((x*32767).astype('<i2').tobytes())
    if path.suffix=='.ogg':
        subprocess.run(['ffmpeg','-loglevel','error','-y','-i',str(tmp),'-c:a','libvorbis','-q:a','4',str(path)],check=True);tmp.unlink()
def tone(t,m):return np.sin(2*np.pi*440*2**((m-69)/12)*t)
def foley(id,seed,freq,decay,noise):
    t=np.arange(int(R*.42))/R;r=np.random.default_rng(seed); n=r.uniform(-1,1,len(t));n=np.convolve(n,[.2,.6,.2],mode='same')
    x=(noise*n+(1-noise)*(tone(t,freq)+.3*tone(t,freq+19)))*np.exp(-t*decay)*np.minimum(1,t*300)
    write(root/'world'/f'v74_{id}.wav',x*.65)
for args in [('axe',1,39,17,.65),('stone',2,63,24,.47),('copper',3,79,12,.23),('aether',4,91,7,.12)]:foley(*args)
t=np.arange(R*8)/R
rng=np.random.default_rng(75); n=rng.normal(0,1,len(t)); low=np.mean([np.roll(n,i) for i in range(32)],axis=0);high=np.mean([np.roll(n,i) for i in range(4)],axis=0)
river=(low*.22+high*.045)*(1+.22*np.sin(2*np.pi*t/2))+.008*np.sin(2*np.pi*110*t)
write(root/'world'/'v74_river_restored.ogg',river)
tracks='menu village farm forest mine cottage mistwood frostlands island ancient evening rain combat festival restore forest_night island_night caravan'.split()
for i,name in enumerate(tracks):
    beat=.42 if name=='combat' else .62 if name in ('rain','evening','forest_night','island_night') else .52
    n=int(R*beat); length=n*64; song=np.zeros(length); key=[48,50,53,55,45,52][i%6]
    minor=name in ('forest','mine','mistwood','ancient','combat','forest_night')
    def note(start,dur,m,vol,kind):
        t=np.arange(dur)/R; env=np.minimum(1,t/.035)*np.minimum(1,(dur-np.arange(dur))/(R*.13))
        if kind=='pluck': env*=np.exp(-t*2.7);sig=tone(t,m)+.32*tone(t,m+12)+.12*tone(t,m+19)
        else: sig=tone(t,m)+.12*tone(t,m+12);env*=np.minimum(1,t/.16)
        np.add.at(song,(start+np.arange(dur))%length,vol*env*sig)
    chords=[0,5,0,7,9 if not minor else 8,5,7,0]
    motifs=[[0,4,7,9,7,4,2,4],[7,9,12,7,4,2,4,0],[0,2,5,7,5,3,2,0]]
    for bar in range(16):
        c=chords[bar%8]; start=bar*4*n
        for interval,v in [(0,.065),(3 if minor else 4,.028),(7,.035)]:note(start,4*n,key+c+interval,v,'pad')
        for k in range(4):
            if (k+bar+i)%5==0:continue
            p=motifs[(i+bar//4)%3][(bar+k)%8]
            if minor and p==4:p=3
            note(start+k*n,int(n*1.7),key+12+p,.13,'pluck')
            if k%2==0:note(start+k*n,n,key+c+12+(7 if k==2 else 0),.055,'pluck')
    write(root/'music'/f'{name}.ogg',song)
