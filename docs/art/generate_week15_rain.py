import math, random, wave, struct, subprocess
from pathlib import Path
rate, seconds = 22050, 6
rng = random.Random(1501)
n = rate * seconds
white = [rng.uniform(-1, 1) for _ in range(n)]
# Circular FIR filtering, so the texture loops across the boundary.
samples = []
for i in range(n):
    low = sum(white[(i-j) % n] for j in range(16)) / 16
    mid = (white[i] + white[(i-1)%n] + white[(i-2)%n]) / 3
    value = (0.25*low + 0.13*mid) * (0.90 + 0.10*math.cos(2*math.pi*i/n))
    samples.append(round(value*32767))
p=Path('assets/audio/world')
temp=p/'rain_ambience_tmp.wav'
with wave.open(str(temp),'wb') as w:
    w.setparams((1,2,rate,0,'NONE','not compressed'))
    w.writeframes(struct.pack('<'+'h'*n,*samples))
subprocess.run(['ffmpeg','-y','-loglevel','error','-i',str(temp),'-c:a','libvorbis','-q:a','3',str(p/'rain_ambience.ogg')],check=True)
temp.unlink()
