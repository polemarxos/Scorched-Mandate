# από τις ηχογραφήσεις (CC0) στους ήχους του παιχνιδιού
import numpy as np,subprocess,os,sys,glob
from scipy.signal import butter,sosfilt
SR=44100;OUT='/home/claude/scorched-mandate/Assets/Scorched/Resources/Audio';os.makedirs(OUT,exist_ok=True);rng=np.random.default_rng(2)
def raw(f,ch=1):return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac',str(ch),'-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,'f4').copy()
def flt(a,hp=0,lp=0):
    if hp:a=sosfilt(butter(2,hp,'hp',fs=SR,output='sos'),a)
    if lp:a=sosfilt(butter(2,lp,'lp',fs=SR,output='sos'),a)
    return a
def L(i,t0=0,d=None,hp=30,lp=0,sp=1,onset=True,fo=.12,fi=.002):
    a=raw(f'raw/{i}.mp3');a=a[int(t0*SR):]
    if onset:
        m=np.abs(a).max();k=np.argmax(np.abs(a)>m*.12);a=a[max(0,k-int(.004*SR)):]
    if sp!=1:n=int(len(a)/sp);a=np.interp(np.arange(n)*sp,np.arange(len(a)),a)
    if d:a=a[:int(d*SR)]
    a=flt(a,hp,lp);n=int(fi*SR);a[:n]*=np.linspace(0,1,n);n=min(len(a),int(fo*SR));a[-n:]*=np.linspace(1,0,n)**1.5;return a/max(1e-6,np.abs(a).max())
def sub(d,f0,f1,k=5):t=np.arange(int(d*SR))/SR;f=f1+(f0-f1)*np.exp(-t*9);return np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t*k)*np.minimum(1,t*300)
def mix(*p):
    n=max(len(a)+int(o*SR)for a,g,o in p);x=np.zeros(n)
    for a,g,o in p:q=int(o*SR);x[q:q+len(a)]+=a*g
    return x
def save(k,a,rms=-16,drv=1.,q=5):
    """φέρνει τον ήχο σε ίδια ένταση (με το πιο δυνατό κομμάτι του) και κρατά τις κορυφές ήρεμες"""
    a=a/np.abs(a).max();a=np.tanh(a*drv)/np.tanh(drv);w=int(.12*SR);e=np.sqrt(np.convolve(a*a,np.ones(w)/w,'same').max());g=10**(rms/20)/e;a=a*g;p=np.abs(a).max()
    if p>.97:a=np.tanh(a/p*1.6)/np.tanh(1.6)*.97
    f=f'{OUT}/{k}.ogg';subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-c:a','libvorbis','-q:a',str(q),f],input=a.astype('f4').tobytes())
def loop(k,i,t0,d,x=.8,rms=-20,hp=30,lp=0,sp=1):
    a=L(i,t0,d+x,hp,lp,sp,False,.001,.0005);n=int(x*SR);t=np.linspace(0,1,n);b=a[n:].copy();b[-n:]=b[-n:]*np.cos(t*np.pi/2)+a[:n]*np.sin(t*np.pi/2);save(k,b,rms)
if __name__=='__main__':
    for f in glob.glob(OUT+'/*.ogg'):
        if os.path.basename(f)[:2]not in('v_','a_','mu'):os.remove(f)
    # όπλα
    save('mg_1',L(160590,0,.42,80));save('mg_2',L(39071,0,.6,80));save('mg_3',L(88467,0,.36,80));save('mg_4',mix((L(855841,0,.3,70),1,0),(L(855841,0,.3,70,sp=1.04),.9,.105),(L(855841,0,.5,70,sp=.97),.9,.21)))
    for n,(t,d)in enumerate(((0,.75),(1.1,.75),(2.6,.8))):save(f'mg2_{n+1}',mix((L(239138,t,d,50,fo=.3),1,0),(sub(.12,140,60,20),.3,0)),-15)
    save('flak_1',mix((L(854186,0,.35,40),1,0),(L(854186,0,.35,40,sp=1.05),.9,.12)),-15);save('flak_2',L(377246,0,.5,45,fo=.2),-15);save('flak_3',L(854186,.25,.5,40,sp=.95),-15)
    s=sub(.7,120,38);save('shell_1',mix((L(853281,0,1.5),1,0),(s,.8,0),(L(441373,0,.4,60),.6,0)),-13,1.4);save('shell_2',mix((L(448002,0,1.8,fo=.9),1,0),(s,.6,0)),-13,1.3);save('shell_3',mix((L(182431,0,1.6),1,0),(s,.7,0),(L(163460,0,.5),.5,0)),-13,1.5);save('shell_4',mix((L(620229,0,1.4,fo=.6),1,0),(s,.6,0)),-13)
    save('rocket_1',L(854474,0,1.9,60,fo=.9),-17);save('rocket_2',L(521377,0,1.3,60,fo=.5),-17);save('rocket_3',L(840511,0,1.8,60,fo=.7),-17);save('rocket_4',L(854476,.1,1.7,60,fo=.9,sp=1.1),-17)
    # χτυπήματα και εκρήξεις
    save('hit_1',L(398283,0,1.0,fo=.6),-16);save('hit_2',L(609588,0,.7,fo=.3),-16);save('hit_3',L(155790,0,.9,fo=.5),-17);save('hit_4',L(182429,0,.9,fo=.4),-16)
    b=sub(1.2,95,28,3.2);save('boom_1',mix((L(563010,.5,3.0,fo=1.4),1,0),(b,.8,0)),-13,1.4);save('boom_2',mix((L(677935,0,2.4,fo=1.2),1,0),(b,.8,0),(L(848472,0,1.8,150,fo=1),.25,.1)),-13,1.5);save('boom_3',mix((L(384563,0,2.0,fo=.8),1,0),(b,.6,0),(L(703247,0,2.2,120,fo=1.2),.35,.1)),-13,1.3);save('boom_4',mix((L(182429,0,1.6,fo=.6),1,0),(L(523365,.7,3.0,fo=1.8),.7,0),(b,.5,0)),-13,1.3)
    B=sub(2.4,70,22,1.6);save('big_1',mix((L(741175,0,5,fo=3),1,0),(B,.8,0),(L(845932,0,4,90,fo=2),.4,.3)),-12,1.4);save('big_2',mix((L(110818,0,5,fo=3),1,0),(B,.7,0),(L(703247,0,3.5,90,fo=2),.4,.25)),-12,1.3);save('big_3',mix((L(523365,.7,5,fo=3),1,0),(B,.7,0),(L(712918,0,2.8,90,fo=1),.35,.3)),-12,1.3)
    N=np.concatenate([sub(6,48,17,.55)]);save('nuke_1',mix((L(259300,0,11,fo=6),1,0),(N,1,0),(L(438530,2.9,14,25,fo=7),.9,.4),(L(741175,0,10,25,900,.55,fo=6),.7,.15)),-11,1.5)
    save('fall_1',L(845932,0,4.5,45,fo=2),-15);save('fall_2',L(712918,0,2.8,45,fo=.8),-15);save('fall_3',L(675900,0,4.2,45,fo=1.6),-15)
    for n,(i,h)in enumerate(((345413,300),(392975,300))):save(f'ric_{n+1}',L(i,0,.7,h,fo=.3),-22)
    save('inc_1',L(241840,0,1.6,120,onset=False,fi=.05),-18);save('inc_2',L(241838,0,2.0,120,onset=False,fi=.05),-18)
    # ενέργεια
    save('laser_1',mix((L(169775,0,.6,120,fo=.3),1,0),(L(512469,0,.6,200,fo=.3),.7,0)),-18);save('laser_2',L(512469,0,.7,120,fo=.3,sp=.85),-18);save('zap_1',mix((L(108859,.2,.22,600,fo=.1),1,0),(L(413057,0,.2,800,sp=1.7,fo=.1),.5,0)),-19);save('zap_2',mix((L(108859,.7,.2,600,sp=1.2,fo=.1),1,0),(L(413057,0,.16,800,sp=2,fo=.08),.5,0)),-19)
    save('emp_1',mix((L(108859,0,1.7,200,fo=.9),.8,0),(L(155790,0,1.9,sp=.6,fo=1),1,0),(L(431316,.6,4,fo=2),.7,0)),-14);save('beam_1',L(814049,0,6.4,fo=2.5),-13)
    save('jets_1',L(805169,0,7,60,onset=False,fi=.3,fo=1.5),-15);save('jets_2',L(623015,.5,7.3,60,onset=False,fi=.5,fo=1.5),-15);save('a10_1',L(515245,0,6.2,60,onset=False,fi=.2,fo=1),-14);save('launch_1',mix((L(854476,0,5.6,35,fo=2),1,0),(sub(3,60,30,1),.5,0)),-13);save('launch_2',mix((L(854511,0,4.5,35,fo=2),1,0),(sub(3,60,30,1),.5,0)),-13)
    # βάση και κουμπιά
    for n,t in enumerate((0,1.55,2.95)):save(f'build_{n+1}',mix((L(566045,t+.6,.6,120,fo=.3),.8,0),(L(182821,0,.5,120,fo=.25),.6,.22),(L(418882,.2,.35,60),.8,0)),-19)
    save('click_1',L(467951,0,.12,200),-24);save('sel_1',L(701314,0,.1,200,fo=.05),-27);save('ord_1',L(760245,0,.09,200,fo=.03),-24);save('no_1',L(883505,0,.5,150,fo=.15),-23);save('cash_1',L(878619,0,.6,400,fo=.3),-28);save('good_1',L(833635,0,1.2,150,fo=.4),-22);save('alarm_1',L(345684,.1,2.2,200,fo=.3),-21);save('siren_1',L(438696,2.2,6.5,120,fi=.4,fo=2.2,onset=False),-20)
    save('squelch_1',L(760245,0,.13,300,fo=.03),-26);save('squelch_2',L(524205,.05,.18,300,fo=.04),-26);save('win_1',L(878608,0,4.6,fo=1),-17);save('lose_1',L(431316,.6,6,fo=2.5),-15);save('stinger_1',L(697057,0,2.9,fo=.8,onset=False),-17)
    for n,(i,t,d)in enumerate(((554443,.05,.55),(345456,.1,.8),(795690,.1,.7),(413186,0,.3),(547209,0,.3),(577032,0,.75))):save(f'die_{n+1}',L(i,t,d,120,fo=.15),-22)
    save('turret_1',L(418881,0,1.0,80,onset=False,fi=.08,fo=.2),-26)
    # συνεχόμενοι ήχοι
    loop('l_tank',329800,2,10.5,rms=-19);loop('l_truck',186935,.2,5.0,.6,-20);loop('l_heli',156678,4,16,1,-18);loop('l_drone',854466,1,11,1,-23,120);loop('l_fire',650574,0,4.2,.6,-22,60);loop('l_jet',182793,3,14,1,-22,60,sp=1.7);loop('l_site',160679,9,14,1,-23,60)
    loop('w_desert',697217,1,36,3,-27,40);loop('w_snow',117136,3,45,4,-24,40);loop('w_green',385279,5,70,4,-27,120);loop('w_battle',320788,8,50,4,-24,30,700)
    print(len(glob.glob(OUT+'/*.ogg')),sum(os.path.getsize(f)for f in glob.glob(OUT+'/*.ogg'))//1024,'KB')
