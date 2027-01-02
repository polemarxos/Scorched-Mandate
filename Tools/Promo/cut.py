# python3 cut.py h|v el|en  : picture and sound of the promo video
import sys,os,subprocess,random,glob
import numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
V,L=sys.argv[1],sys.argv[2]; el=L=='el'; W,H=(1920,1080) if V=='h' else (1080,1920); SR=48000
A='/home/claude/scorched-mandate/Assets/Scorched/Resources/Audio/'; FT='/home/claude/scorched-mandate/Assets/Scorched/Resources/Fonts/'; S='/home/claude/film/src/'
# shot, from, length
CUT={'h':[('s01',.3,3.6),('h02',.1,3.2),('h03',.1,3.6),('h05',.2,3.8),('h06',.1,3.1),('h07',.1,3.4),('h08',.2,3.5),('h09',.1,5.8),('s10',0,3.5),('h11',.1,5.9)],
     'v':[('v01',.2,2.1),('k02',.1,2.2),('k03',.1,2.5),('k05',.2,2.7),('k06',.1,2.4),('k07',.1,2.6),('k08',.1,2.7),('k09',.1,4.0),('v10',0,2.9),('k11',.1,4.1)]}[V]
NAT={'01':'gr','02':'cn','03':'tr','05':'us','06':'ir','07':'ru','08':'il'}
END=4.6 if V=='h' else 3.6
t=0; at={}
for n,a,l in CUT: at[n[1:]]=(t,a,l); t+=l
body=t; total=body+END; drop=at['05'][0]
T=lambda e,g:e if el else g
# ---------------- words on the picture: (from, to, text, size)
cap=[(at[k][0]+(.5 if k=='01' else .12),at[k][0]+at[k][2]-.05,n) for k,n in NAT.items()]
cap+=[(at['09'][0]+.3,at['09'][0]+at['09'][2]-.1,T('Όλοι εναντίον όλων','Everyone against everyone')),
     (at['10'][0]+.45,at['10'][0]+at['10'][2]-.05,T('Ο εχθρός εκτόξευσε υπερόπλο','The enemy has launched a superweapon'))]
F=lambda f,s:ImageFont.truetype(FT+f+'.ttf',s)
def words(path,text,red=False):
    im=Image.new('RGBA',(W,H)); sh=Image.new('RGBA',(W,H)); size=84 if V=='h' else 92; f=F('Head',size); d=ImageDraw.Draw(im); lines=[text]
    if d.textlength(text,font=f)>W*.86:
        w=text.split(); k=min(range(1,len(w)),key=lambda i:abs(d.textlength(' '.join(w[:i]),font=f)-d.textlength(' '.join(w[i:]),font=f))); lines=[' '.join(w[:k]),' '.join(w[k:])]
    lh=int(size*1.12); y=(H-110-lh*len(lines)) if V=='h' else int(H*.70)
    for q in lines:
        x=110 if V=='h' else (W-d.textlength(q,font=f))/2
        ImageDraw.Draw(sh).text((x,y+3),q,font=f,fill=(0,0,0,255)); d.text((x,y),q,font=f,fill=(255,138,114,255) if red else (255,240,214,255)); y+=lh
    b=sh.filter(ImageFilter.GaussianBlur(16)); b2=sh.filter(ImageFilter.GaussianBlur(4)); o=Image.alpha_composite(Image.alpha_composite(Image.alpha_composite(b,b),b2),im); o.save(path)
def nation(path,n):
    im=Image.new('RGBA',(W,H)); f=F('Head',104 if V=='h' else 112); name=dict(gr='GREECE',cn='CHINA',tr='TURKEY',us='USA',ir='IRAN',ru='RUSSIA',il='ISRAEL')[n]; fl=Image.open(FT+'../Flags/'+n+'.png').convert('RGB'); fh=92 if V=='h' else 104; fl=fl.resize((int(fh*1.5),fh),Image.LANCZOS)
    d=ImageDraw.Draw(im); tw=d.textlength(name,font=f); w=fl.width+32+tw; x=int(110 if V=='h' else (W-w)/2); y=H-230 if V=='h' else int(H*.72)
    sh=Image.new('RGBA',(W,H)); q=ImageDraw.Draw(sh); q.rectangle((x,y,x+fl.width,y+fh),fill=(0,0,0,255)); q.text((x+fl.width+32,y+fh/2),name,font=f,fill=(0,0,0,255),anchor='lm')
    b=sh.filter(ImageFilter.GaussianBlur(18)); b2=sh.filter(ImageFilter.GaussianBlur(4)); im.paste(fl,(x,y)); d.text((x+fl.width+32,y+fh/2),name,font=f,fill=(255,240,214,255),anchor='lm'); Image.alpha_composite(Image.alpha_composite(Image.alpha_composite(b,b),b2),im).save(path)
for i,c in enumerate(cap):
    if c[2] in NAT.values(): nation(f'/tmp/cap_{V}{L}{i}.png',c[2])
    else: words(f'/tmp/cap_{V}{L}{i}.png',c[2],i==len(cap)-1)
def card(path):
    im=Image.new('RGBA',(W,H)); d=ImageDraw.Draw(im); ic=Image.open('/home/claude/site/icons/scorched-mandate.png').convert('RGBA'); s=300 if V=='h' else 360; ic=ic.resize((s,s),Image.LANCZOS)
    cy=H*(.17 if V=='h' else .24); im.alpha_composite(ic,((W-s)//2,int(cy))); y=cy+s+(34 if V=='h' else 50)
    def line(t,f,c,gap):
        nonlocal y; d.text(((W-d.textlength(t,font=f))/2,y),t,font=f,fill=c); y+=f.size*1.12+gap
    line('Scorched Mandate',F('Head',170 if V=='h' else 138),(255,240,214,255),14 if V=='h' else 26); line(T('Επτά χώρες. Μόνος ή online με φίλους.','Seven countries. Alone or online with friends.'),F('Bold',50 if V=='h' else 44),(241,232,214,255),10 if V=='h' else 20); line(T('Δωρεάν για Windows','Free for Windows'),F('Bold',62),(255,210,122,255),10 if V=='h' else 20); line('polemarxos.github.io',F('Text',52),(241,232,214,255),0)
    m=T('Μουσική','Music')+': "Rynos Theme", Kevin MacLeod (incompetech.com), CC BY 4.0'; f=F('Text',26); d.text(((W-d.textlength(m,font=f))/2,H-64 if V=='h' else H*.80),m,font=f,fill=(183,169,142,255)); im.save(path)
card(f'/tmp/card_{V}{L}.png')
# ---------------- sound
def load(f,sr=SR):
    return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','2','-ar',str(sr),'-f','f32le','-'],capture_output=True).stdout,'f4').reshape(-1,2).copy()
cache={}
def clip(k):
    if k not in cache: cache[k]=[load(p) for p in sorted(glob.glob(A+k+'_[0-9].ogg')+glob.glob(A+k+'_[0-9][0-9].ogg'))]
    return cache[k]
N=int((total+.5)*SR); fx=np.zeros((N,2)); mus=np.zeros((N,2)); vo=np.zeros((N,2)); rnd=random.Random(5)
def put(b,x,t,v=1,pan=0):
    i=int(t*SR); 
    if i<0: x=x[-i:]; i=0
    n=min(len(x),N-i)
    if n>0: b[i:i+n]+=x[:n]*v*np.array([min(1,1-pan),min(1,1+pan)])
Gap=dict(mg=.05,mg2=.045,flak=.05,shell=.06,rocket=.07,boom=.05,hit=.05,big=.2,laser=.08,zap=.1)
missing=set()
for k,(t0,a,l) in at.items():
    n=[c[0] for c in CUT if c[0][1:]==k][0]; last={}; loops=[]
    for q in open(S+n+'.sound.txt'):
        p=q.split(); ft=float(p[0])
        if p[1]=='=': loops.append((ft,[float(x) for x in p[2:]])); continue
        key,v,pan=p[1],float(p[2]),float(p[3])
        if ft<a-.05 or ft>a+l-.05 or key in('click','sel','ord','good','cash') or ft-last.get(key,-9)<Gap.get(key,.05): continue
        last[key]=ft; c=clip(key)
        if not c: missing.add(key); continue
        x=rnd.choice(c); r=rnd.uniform(.93,1.07); m=int(len(x)/r); ix=np.arange(m)*r; i0=np.minimum(ix.astype(int),len(x)-2); fr=(ix-i0)[:,None]; x=x[i0]*(1-fr)+x[i0+1]*fr
        e=min(len(x),int((a+l-ft+ (9 if key in('nuke',) else .7))*SR)); x=x[:e].copy(); fo=min(len(x),int(.5*SR)); x[-fo:]*=np.linspace(1,0,fo)[:,None]
        put(fx,x,t0+ft-a,min(1,v)*(1.5 if key=='nuke' else .8),pan)
    for j,nm in enumerate(['l_tank','l_truck','l_heli','l_drone','l_jet','l_fire','l_site']):
        w=np.array([min(.75,np.sqrt(x[1][j])*.55) for x in loops]); 
        if len(w)==0 or w.max()<.03: continue
        c=load(A+nm+'.ogg'); m=int(l*SR); x=np.tile(c,(m//len(c)+1,1))[:m]; env=np.interp(np.arange(m)/SR+a,[x0[0] for x0 in loops],w); ed=int(.12*SR); env[:ed]*=np.linspace(0,1,ed); env[-ed:]*=np.linspace(1,0,ed); put(fx,x*env[:,None],t0,.9)
wind=load(A+'w_desert.ogg'); wind=np.tile(wind,(N//len(wind)+1,1))[:N]; ew=np.interp(np.arange(N)/SR,[0,1,drop-.5,drop+.5,body,total],[0,.55,.5,.15,.15,0]); fx+=wind*ew[:,None]
nukeT=at['11'][0]
for q in open(S+CUT[-1][0]+'.sound.txt'):
    p=q.split()
    if p[1]=='nuke': nukeT=at['11'][0]+float(p[0])-at['11'][1]
m=load(A+'music_war_3.ogg'); s0=int((120.0-drop)*SR); mm=m[s0:s0+N]; mm=np.pad(mm,((0,N-len(mm)),(0,0)))
cutT=at['10'][0]; em=np.interp(np.arange(N)/SR,[0,1.2,drop-.05,drop,cutT-.02,cutT+.5,nukeT,total],[0,1.5,1.7,1,1,.16,0,0]); mus+=mm*em[:,None]
en=m[int(160.0*SR):int(160.0*SR)+N]; hit=m[int(120.0*SR):int((120+END+1)*SR)].copy(); fo=int(2.4*SR); e=int((END+.1)*SR); hit=hit[:e]; hit[-fo:]*=np.linspace(1,0,fo)[:,None]; put(mus,hit,body+.05,.95)
def say(f,t,v=1): put(vo,load(A+f+'.ogg'),t,v)
say(f'a_{L}_start',at['01'][0]+.5); say(f'a_{L}_launchE',at['10'][0]+.35)
for k,n,c,d,v in [('02','cn','o2',.5,.65),('03','tr','o2',.5,.7),('05','us','a1',.5,.7),('06','ir','a1',.4,.7),('07','ru','a2',.4,.7),('08','il','a1',.4,.7)]: say(f'v_{n}_{c}',at[k][0]+d,v)
# the voice lowers the rest
p=np.abs(vo).max(1); k=int(.15*SR); cs=np.cumsum(np.pad(p,(k,k))); sm=(cs[2*k:]-cs[:-2*k])/(2*k); duck=1-.5*np.clip(sm[:N]/.04,0,1)
g=lambda x:np.sqrt((x**2).mean())+1e-9
print('loudness fx',round(float(g(fx)),3),'music',round(float(g(mus)),3),'voice',round(float(g(vo)),3),'missing',missing,'nuke at',round(nukeT,2),'drop',drop,'total',total)
mix=(fx*.55+mus*1.25)*duck[:,None]+vo*.95; mix=np.tanh(mix*1.1); mix=mix[:int(total*SR)]; w=f'/tmp/mix_{V}{L}.wav'
subprocess.run(['ffmpeg','-y','-v','error','-f','f32le','-ar',str(SR),'-ac','2','-i','-','-af','loudnorm=I=-15:TP=-1.5:LRA=14',w],input=mix.astype('f4').tobytes(),check=True)
if len(sys.argv)>3: sys.exit()
# ---------------- picture
inp=[]; fc=''; 
for i,(n,a,l) in enumerate(CUT):
    inp+=['-i',S+n+'.mp4']; fc+=f'[{i}:v]trim={a}:{a+l},setpts=PTS-STARTPTS,fps=30[c{i}];'
n,a,l=CUT[-1]; k=len(CUT); tail=a+l
fc+=f"[{k}:v]trim={tail}:{tail+1.6},setpts=(PTS-STARTPTS)*4,fps=30,trim=0:{END},gblur=sigma=14,colorchannelmixer=rr=0.42:gg=0.40:bb=0.40,setpts=PTS-STARTPTS[tl];"; inp+=['-i',S+n+'.mp4']
fc+=''.join(f'[c{i}]' for i in range(k))+f'[tl]concat=n={k+1}:v=1,fade=in:0:20,fade=out:st={total-.6}:d=0.6[v0];'; j=k+1
for i,c in enumerate(cap):
    inp+=['-loop','1','-t',str(total),'-framerate','30','-i',f'/tmp/cap_{V}{L}{i}.png']; fc+=f"[{j}:v]format=rgba,fade=in:st={c[0]:.3f}:d=0.25:alpha=1,fade=out:st={c[1]-.25:.3f}:d=0.25:alpha=1[p{i}];[v{i}][p{i}]overlay=enable='between(t,{c[0]:.3f},{c[1]:.3f})'[v{i+1}];"; j+=1
inp+=['-loop','1','-t',str(total),'-framerate','30','-i',f'/tmp/card_{V}{L}.png']; fc+=f"[{j}:v]format=rgba,fade=in:st={body+.15:.3f}:d=0.5:alpha=1[cd];[v{len(cap)}][cd]overlay=enable='gte(t,{body+.1:.3f})',trim=0:{total},format=yuv420p[out]"
o=f'/home/claude/film/out/Scorched Mandate promo {"horizontal" if V=="h" else "vertical"} {"Greek" if el else "English"}.mp4'; os.makedirs('/home/claude/film/out',exist_ok=True); tmp=f'/home/claude/film/out/tmp_{V}{L}.mp4'
subprocess.run(['ffmpeg','-y','-v','error',*inp,'-i',w,'-filter_complex',fc,'-map','[out]','-map',f'{j+1}:a','-c:v','libx264','-crf','22','-maxrate','14M','-bufsize','28M','-preset','medium','-c:a','aac','-b:a','192k','-movflags','+faststart','-t',str(total),tmp],check=True); os.rename(tmp,o); print(o,os.path.getsize(o)//1000000,'MB')
