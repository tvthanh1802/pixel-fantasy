import wave, struct, math, random
from pathlib import Path
p=Path('assets/audio/world');rate=22050
def write(name,duration,fn):
 with wave.open(str(p/(name+'.wav')),'wb') as w:
  w.setparams((1,2,rate,0,'NONE','not compressed'))
  w.writeframes(b''.join(struct.pack('<h',max(-32767,min(32767,round(fn(i/rate)*32767)))) for i in range(round(duration*rate))))
def tone(t,f,decay=12):
 return math.sin(2*math.pi*f*t)*min(1,t/.009)*math.exp(-decay*t)
def notes(t,seq):
 return sum(tone(t-off,f,8)*amp for off,f,amp in seq if t>=off)
rng=random.Random(1101)
write('step',.13,lambda t: (rng.uniform(-1,1)*.08+tone(t,110,28)*.12)*math.exp(-t*22)*min(1,t/.007))
write('pickup',.36,lambda t:notes(t,[(0,660,.12),(.09,880,.10),(.18,1100,.065)]))
write('plant',.22,lambda t: (rng.uniform(-1,1)*.10+tone(t,190,19)*.10)*math.exp(-t*10)*min(t/.01,1))
write('water',.47,lambda t: (rng.uniform(-1,1)*.09+tone(t,410+180*math.sin(2*math.pi*t*9),3)*.045)*math.sin(math.pi*t/.47)**2)
write('harvest',.47,lambda t:notes(t,[(0,440,.1),(.10,554,.10),(.20,740,.09)]))
write('chest',.25,lambda t:notes(t,[(0,170,.15),(.07,240,.10),(.13,320,.065)]))
write('talk',.25,lambda t:notes(t,[(0,520,.08),(.08,620,.07)]))
write('rest',.7,lambda t:notes(t,[(0,330,.10),(.13,440,.09),(.26,550,.09),(.39,660,.06)]))
write('swing',.22,lambda t:rng.uniform(-1,1)*.20*math.sin(math.pi*t/.22)**2*math.exp(-t*5))
write('hit',.23,lambda t: (tone(t,150,20)*.18+rng.uniform(-1,1)*.05)*math.exp(-t*8)*min(t/.007,1))
write('restore',.9,lambda t:notes(t,[(0,392,.11),(.13,494,.11),(.26,587,.10),(.39,784,.08),(.52,988,.05)]))
# Circular noise synthesis: integer Fourier harmonics guarantee seamless loop endpoints.
def loop(name,dur,seed,amp,forest=False,water=False):
 r=random.Random(seed)
 pool=[(r.randrange(10,500 if water else 180)/dur,r.random()*2*math.pi,amp/r.uniform(12,30)) for _ in range(30)]
 def fn(t):
  noise=sum(a*math.sin(2*math.pi*f*t+phase) for f,phase,a in pool)
  if water:
   return noise*(.85+.15*math.cos(2*math.pi*3*t/dur))
  # Light periodic bird-like chirps, with silent boundaries.
  for center in ([1.2,4.0,6.5] if forest else [2.2,6.0]):
   d=t-center
   if 0<=d<.22: noise+=.022*math.sin(2*math.pi*(1300*d+700*d*d))*math.sin(math.pi*d/.22)**2
  return noise
 write(name,dur,fn)
loop('village_ambience',8,111,.17)
loop('forest_ambience',8,112,.23,forest=True)
loop('flow_ambience',4,113,.28,water=True)
