# a date palm: a trunk with the stubs of old leaves, arching fronds with narrow leaflets, dry ones hanging below
import math,json,base64,numpy as np
R=np.random.default_rng(7);H=6.0;V=[];C=[];F=[];N=[];A=[];TV=[];TC=[];TF=[];TA=[]
def cen(z):e=z/H;return np.array([.75*e*e,.12*math.sin(e*2.4),z])
rings=26;seg=9
for j in range(rings):
    z=H*j/(rings-1);c=cen(z);r=(.27-.10*(j/(rings-1))**.6)*(1.13 if j%2 else .92)*(1.35 if j==0 else 1)
    for q in range(seg):t=q*2*math.pi/seg+j*.35;TV.append(c+np.array([r*math.cos(t),r*math.sin(t),0]));k=R.uniform(.8,1.15)*(1.15 if j%2 else .72);TC.append(np.array([.47,.39,.30])*k);TA.append(1 if j%2 else .55)
    if j:
        for q in range(seg):a,b=(j-1)*seg+q,(j-1)*seg+(q+1)%seg;TF+=[(a,b,b+seg),(a,b+seg,a+seg)]
top=cen(H)
def frond(t,el,L,droop,col,n,dry=False):
    d=np.array([math.cos(t),math.sin(t),0]);s=np.array([-d[1],d[0],0]);P=[];e=el;p=top+np.array([0,0,-.05])+d*.10;st=L/n
    for i in range(n+1):P.append((p.copy(),e));p=p+(d*math.cos(e)+np.array([0,0,math.sin(e)]))*st;e-=droop/n*(1+.8*i/n)
    for i in range(1,n+1):
        p,e=P[i];f=i/n;fw=d*math.cos(e)+np.array([0,0,math.sin(e)]);up=np.array([0,0,1])*math.cos(e)-d*math.sin(e);ll=.78*math.sin(math.pi*min(1,.16+.84*f)**.8)**.7*(.55+.45*(1-f))+.12
        q=P[i-1][0];w=.030*(1-.75*f);b=len(V);cc=np.array([.42,.40,.22])*.9;V.extend([q-s*w,q+s*w,p+s*w,p-s*w]);C.extend([cc]*4);N.extend([up]*4);A.extend([.6]*4);F.extend([(b,b+1,b+2),(b,b+2,b+3)])
        for sg in(-1,1):
            a=R.uniform(.62,.85)*(1-.45*f);dr=(s*sg*math.sin(a)+fw*math.cos(a));dr=dr+up*(.30-.2*f)-np.array([0,0,.10+(.5 if dry else 0)]);dr/=np.linalg.norm(dr);l=ll*R.uniform(.85,1.15);w=.034*R.uniform(.8,1.2)*(1.15 if n<16 else 1);pr=np.cross(dr,up);pr/=np.linalg.norm(pr)+1e-9
            nn=np.cross(pr,dr);nn=nn if nn[2]>0 else-nn;nn=nn*.6+np.array([0,0,.5])+d*.25;nn/=np.linalg.norm(nn);b=len(V);m=p+dr*l*.55;tip=p+dr*l-np.array([0,0,.16*l]);k=col*R.uniform(.78,1.2);V.extend([p-pr*w*.5,p+pr*w*.5,m+pr*w,m-pr*w,tip]);C.extend([k*.75,k*.75,k,k,k*1.18]);N.extend([nn]*5);sh=min(1,.35+.65*f+(.0 if el<.2 else .1));A.extend([sh*.8,sh*.8,sh,sh,sh]);F.extend([(b,b+1,b+2),(b,b+2,b+3),(b+3,b+2,b+4)])
g=np.array([.33,.42,.24])
for i in range(9):frond(i*2*math.pi/9+R.uniform(-.2,.2),R.uniform(1.0,1.3),R.uniform(1.9,2.3),1.35,g*R.uniform(.95,1.15),18)
for i in range(11):frond(i*2*math.pi/11+.3+R.uniform(-.2,.2),R.uniform(.45,.75),R.uniform(2.3,2.8),1.35,g*R.uniform(.85,1.05),20)
for i in range(9):frond(i*2*math.pi/9+.1+R.uniform(-.25,.25),R.uniform(-.1,.15),R.uniform(2.1,2.6),1.2,g*np.array([1.1,.95,.85])*R.uniform(.75,.95),18)
for i in range(8):frond(i*2*math.pi/8+R.uniform(-.3,.3),R.uniform(-1.0,-.65),R.uniform(1.2,1.6),.55,np.array([.50,.40,.24])*R.uniform(.75,1.0),12,True)
TV=np.array(TV);TF=np.array(TF);n=np.zeros_like(TV);q=np.cross(TV[TF[:,1]]-TV[TF[:,0]],TV[TF[:,2]]-TV[TF[:,0]]);[np.add.at(n,TF[:,i],q)for i in range(3)];n/=np.linalg.norm(n,axis=1)[:,None]+1e-9
v=np.concatenate([TV,V]);c=np.concatenate([TC,C]);nn=np.concatenate([n,N]);a=np.concatenate([TA,A]);f=np.concatenate([TF,np.array(F)+len(TV)]);ty=np.r_[np.full(len(TV),7),np.full(len(V),11)];s=np.abs(v).max();y=lambda a:base64.b64encode(a.tobytes()).decode();sw=lambda a:np.stack([a[:,0],a[:,2],-a[:,1]],1);X=np.tile([.85,0,0,0],(len(v),1));Y=np.zeros((len(v),4),'u1');Y[:,0]=ty
o={'s':float(s)/32000,'p':{'b':{'v':[0,0,0],'P':y(np.round(sw(v)/s*32000).astype('<i2')),'N':y(np.round(sw(nn)*127).astype('i1')),'C':y(np.round(np.clip(np.c_[c,a],0,1)*255).astype('u1')),'X':y(np.round(X*255).astype('u1')),'Y':y(Y),'F':y(f.ravel().astype('<u2'))}}}
J=json.load(open('page/nature.js'));J['palm']=o;json.dump(J,open('page/nature.js','w'));print(len(v),len(f))
