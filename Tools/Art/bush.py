# low bushes: branches from one root, small leaves that thicken towards the outside
import math,json,base64,numpy as np
J=json.load(open('page/nature.js'));y=lambda a:base64.b64encode(a.tobytes()).decode();sw=lambda a:np.stack([a[:,0],a[:,2],-a[:,1]],1)
def bush(name,seed,W,H,nb,nl,size,asp,cols,twig,open_=0.):
    R=np.random.default_rng(seed);V=[];C=[];N=[];A=[];F=[];Y=[]
    lob=[(R.uniform(0,6.28),R.uniform(.15,.55),R.uniform(.55,1.0))for _ in range(5)]
    def quad(p,q,w,c,n,a,t):b=len(V);V.extend(p);C.extend(c);N.extend([n]*len(p));A.extend(a);Y.extend([t]*len(p));F.extend([(b,b+1,b+2),(b,b+2,b+3)])
    for i in range(nb):
        t=R.uniform(0,6.28);l=lob[R.integers(5)];el=R.uniform(.25,1.45);rad=W*(.75+.35*math.cos(t-l[0])*l[2])*R.uniform(.75,1.05);tip=np.array([math.cos(t)*math.cos(el)*rad,math.sin(t)*math.cos(el)*rad,H*math.sin(el)*R.uniform(.8,1.08)]);ctrl=tip*np.array([.35,.35,.62]);prev=np.zeros(3)
        for k in range(1,5):
            e=k/4;p=2*(1-e)*e*ctrl+e*e*tip;d=p-prev;s=np.cross(d,[0,0,1.]);s/=np.linalg.norm(s)+1e-9;w=.022*(1.1-e);c=np.array(twig)*R.uniform(.8,1.2);quad([prev-s*w,prev+s*w,p+s*w*.7,p-s*w*.7],0,0,[c]*4,np.array([0,0,1.]),[.3+.5*e]*4,7);prev=p
        for k in range(nl//nb):
            e=R.uniform(.30+open_,1.0)**.8;p=2*(1-e)*e*ctrl+e*e*tip+R.normal(0,.030+.028*e,3)*W;p[2]=max(.03,p[2]);o=p/np.array([W,W,H]);ol=min(1.1,np.linalg.norm(o));out=p-np.array([0,0,H*.25]);out/=np.linalg.norm(out)+1e-9;n=out*.7+R.normal(0,.45,3)+np.array([0,0,.35]);n/=np.linalg.norm(n);d=out+R.normal(0,.6,3);d-=n*d.dot(n);d/=np.linalg.norm(d)+1e-9;s=np.cross(n,d);L=size*R.uniform(.6,1.35);c=np.array(cols[R.choice(len(cols),p=[.5,.32,.18][:len(cols)] if len(cols)==3 else None)])*R.uniform(.78,1.2)*(.72+.4*min(1,ol));a=min(1,.28+.72*ol**1.6*(.7+.3*max(0,out[2]+.4)));nn=out*.6+n*.4+np.array([0,0,.2]);nn/=np.linalg.norm(nn)
            quad([p-d*L*.45,p+s*L*asp*.5,p+d*L*.55,p-s*L*asp*.5],0,0,[c*.85,c,c*1.15,c],nn,[a]*4,11)
    V=np.array(V);s=np.abs(V).max();YY=np.zeros((len(V),4),'u1');YY[:,0]=Y;J[name]={'s':float(s)/32000,'p':{'b':{'v':[0,0,0],'P':y(np.round(sw(V)/s*32000).astype('<i2')),'N':y(np.round(sw(np.array(N))*127).astype('i1')),'C':y(np.round(np.clip(np.c_[np.array(C),A],0,1)*255).astype('u1')),'X':y(np.round(np.tile([.8,0,0,0],(len(V),1))*255).astype('u1')),'Y':y(YY),'F':y(np.array(F).ravel().astype('<u2'))}}};print(name,len(V),len(F),np.round(V.max(0),2))
bush('bush0',1,.95,1.05,34,1150,.135,.50,[(.36,.43,.25),(.30,.38,.21),(.44,.47,.28)],(.36,.29,.21))
bush('bush1',2,1.10,.80,38,1100,.115,.46,[(.43,.47,.33),(.37,.42,.29),(.50,.50,.35)],(.42,.35,.27))
bush('bush2',3,.85,.62,44,820,.095,.34,[(.55,.52,.34),(.49,.47,.30),(.62,.55,.36)],(.50,.42,.31),.15)
json.dump(J,open('page/nature.js','w'))
