# broad trees: a trunk that forks, clumps of small leaves, darker inside
import math,json,base64,numpy as np
J=json.load(open('page/nature.js'));y=lambda a:base64.b64encode(a.tobytes()).decode();sw=lambda a:np.stack([a[:,0],a[:,2],-a[:,1]],1)
def tree(name,seed,H,W,ncl,nl,size,cols):
    R=np.random.default_rng(seed);V=[];C=[];N=[];A=[];F=[];Y=[]
    def limb(p,q,r0,r1,seg=6):
        p=np.array(p,float);q=np.array(q,float);d=q-p;L=np.linalg.norm(d);d/=L;s=np.cross(d,[0,1,.1]);s/=np.linalg.norm(s);u=np.cross(d,s);b=len(V)
        for k,(c,r)in enumerate(((p,r0),((p+q)/2+R.normal(0,.05*L,3)*.6,(r0+r1)/2),(q,r1))):
            for i in range(seg):a=2*math.pi*i/seg;n=s*math.cos(a)+u*math.sin(a);V.append(c+n*r);N.append(n);C.append(np.array([.31,.26,.20])*R.uniform(.75,1.2));A.append(.8-.2*k);Y.append(7)
        for k in range(2):
            for i in range(seg):x=b+k*seg+i;z=b+k*seg+(i+1)%seg;F.extend([(x,z,z+seg),(x,z+seg,x+seg)])
    fork=np.array([R.uniform(-.1,.1),R.uniform(-.1,.1),H*.30]);limb((0,0,-.05),fork,.20,.14,8);cl=[(np.array([0,0,H*.70]),W*.40,H*.22)]
    for i in range(ncl):t=i*2*math.pi/ncl+R.uniform(-.3,.3);r=W*R.uniform(.45,.86);cl.append((np.array([r*math.cos(t),r*math.sin(t),H*R.uniform(.44,.74)]),W*R.uniform(.26,.42),H*R.uniform(.10,.16)))
    for i in range(3):t=R.uniform(0,6.28);cl.append((np.array([W*.28*math.cos(t),W*.28*math.sin(t),H*R.uniform(.76,.86)]),W*R.uniform(.24,.34),H*R.uniform(.10,.15)))
    for c,_,_ in cl:limb(fork,fork+(c-fork)*.85,.085,.03)
    vol=np.array([a*a*b for _,a,b in cl]);vol/=vol.sum();top=np.array([0,0,H*.55])
    for _ in range(nl):
        c,a,b=cl[R.choice(len(cl),p=vol)];d=R.normal(0,1,3);d/=np.linalg.norm(d);d[2]=d[2]if d[2]>-.55 else-d[2];rr=R.uniform(.55,1.05)**.5;p=c+d*np.array([a,a,b])*rr;out=p-top;out/=np.linalg.norm(out)+1e-9;n=d*.75+out*.3+R.normal(0,.32,3)+np.array([0,0,.25]);n/=np.linalg.norm(n);t=d+R.normal(0,.7,3);t-=n*t.dot(n);t/=np.linalg.norm(t)+1e-9;s=np.cross(n,t);L=size*R.uniform(.65,1.35);inn=min(((np.linalg.norm((p-q[0])/np.array([q[1],q[1],q[2]])))for q in cl if q[0]is not c),default=9);a_=(.30+.70*max(0,rr-.45)/.6)*(.55+.45*min(1,max(0,d[2]+.75)))*(1 if inn>.9 else .6);k=np.array(cols[R.integers(len(cols))])*R.uniform(.80,1.18)*(.78+.32*max(0,d[2]));nn=d*.7+out*.2+n*.25+np.array([0,0,.15]);nn/=np.linalg.norm(nn);b_=len(V);V.extend([p-t*L*.45,p+s*L*.30,p+t*L*.55-np.array([0,0,.06*L]),p-s*L*.30]);C.extend([k*.85,k,k*1.12,k]);N.extend([nn]*4);A.extend([min(1,a_)]*4);Y.extend([11]*4);F.extend([(b_,b_+1,b_+2),(b_,b_+2,b_+3)])
    V=np.array(V);s=np.abs(V).max();YY=np.zeros((len(V),4),'u1');YY[:,0]=Y;J[name]={'s':float(s)/32000,'p':{'b':{'v':[0,0,0],'P':y(np.round(sw(V)/s*32000).astype('<i2')),'N':y(np.round(sw(np.array(N))*127).astype('i1')),'C':y(np.round(np.clip(np.c_[np.array(C),A],0,1)*255).astype('u1')),'X':y(np.round(np.tile([.8,0,0,0],(len(V),1))*255).astype('u1')),'Y':y(YY),'F':y(np.array(F).ravel().astype('<u2'))}}};print(name,len(V),len(F),np.round(V.min(0),2),np.round(V.max(0),2))
tree('oak',3,5.3,2.7,9,5400,.215,[(.27,.33,.15),(.31,.37,.17),(.24,.30,.14)])
tree('oak1',8,4.6,2.4,8,4600,.20,[(.33,.37,.18),(.29,.33,.16),(.37,.38,.20)])
json.dump(J,open('page/nature.js','w'))
