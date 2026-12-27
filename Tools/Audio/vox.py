# διαλέγει, κόβει σιωπές, βάζει εφέ ασυρμάτου και γράφει τα ogg του παιχνιδιού
import numpy as np,soundfile as sf,subprocess,glob,os,sys
from scipy.signal import butter,sosfilt
OUT='/home/claude/scorched-mandate/Assets/Scorched/Resources/Audio/'
def rd(f,sr=32000):return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','1','-ar',str(sr),'-f','f32le','-'],capture_output=True).stdout,'f4').copy()
sq=rd(OUT+'squelch_1.ogg') if os.path.exists(OUT+'squelch_1.ogg') else None
def trim(x,sr=32000):
    e=np.sqrt(np.convolve(x*x,np.ones(480)/480,'same'));k=np.where(e>max(.012,e.max()*.05))[0];return x[max(0,k[0]-900):k[-1]+2600]
def go(f,o,radio):
    x=trim(rd(f));x/=np.abs(x).max()+1e-9
    if radio:
        x=sosfilt(butter(3,[330,3900],'band',fs=32000,output='sos'),x);x/=np.abs(x).max();x=np.tanh(x*2.6);n=sosfilt(butter(2,[900,5000],'band',fs=32000,output='sos'),np.random.default_rng(1).normal(size=len(x)+3200))*.05;y=n.copy();y[1200:1200+len(x)]+=x;c=np.random.default_rng(2).normal(size=1500)*np.exp(-np.arange(1500)/260)*.22;y[-1500:]+=c;x=y
    else:
        x=sosfilt(butter(2,110,'high',fs=32000,output='sos'),x);x=np.tanh(x*1.7);d=np.zeros(len(x)+4800);d[:len(x)]=x
        for t,g in((700,.16),(1500,.11),(2700,.07)):d[t:t+len(x)]+=x*g
        x=d
    r=np.sqrt((x[np.abs(x)>.02]**2).mean());x=x*(.19/r);x=np.clip(x,-.97,.97);k=min(200,len(x));x[:k]*=np.linspace(0,1,k);x[-k:]*=np.linspace(1,0,k)
    sf.write('/tmp/v.wav',x,32000);subprocess.run(['ffmpeg','-v','error','-y','-i','/tmp/v.wav','-c:a','libvorbis','-q:a','4',OUT+o+'.ogg'],check=True);return len(x)/32000
for f in glob.glob('eva/??_*.wav'):go(f,'a_'+os.path.basename(f)[:-4],0)
D=[(f,go(f,'v_'+os.path.basename(f)[:-6],1))for f in sorted(glob.glob('cb/??_??_0.wav'))]
print(len(D),[(os.path.basename(f),round(t,1))for f,t in D if t>3.2 or t<.6])
