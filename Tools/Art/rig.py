# finds the wheels, the pads of the tracks and the barrels in the finished models, and says how each piece moves
import json,base64,numpy as np,sys
from rigstat import comps
from scipy.spatial import cKDTree
M=json.loads(open('page/models2.js').read()[len('window.MODELS='):-1])
VEH='itruck itruck_us atruck atruck_us dozer dozer_ru dozer_tr dozer_il apc apc_tr apc_ru mauler goliath goliath_il flaktrack flaktrack_ir flaktrack_il flaktrack_gr guntruck guntruck_tr guntruck_ir rockettruck rockettruck_us rockettruck_gr rockettruck_tr stormrack behemoth aegis aegis_us aegis_ru aegis_cn aegis_ir aegis_il longbow rampart colossus leviathan kerberos zagros sentinel siege siege_us siege_ru burrower ewar wildt'.split()+[k for k in M if k.startswith(('mauler_','radar'))]
def rig(k):
    out={};rep=[0,0,0,0]
    for q,p in M[k]['p'].items():
        P,l,n=comps(p,M[k]['s']);nv=len(P);Y=np.frombuffer(base64.b64decode(p['Y']),'u1').reshape(-1,4);T=[[0]*8];idx=np.zeros(nv,int)
        o=np.argsort(l,kind='stable');cut=np.searchsorted(l[o],np.arange(n+1));I=[o[cut[c]:cut[c+1]]for c in range(n)]
        lo=np.array([P[i].min(0)for i in I]);hi=np.array([P[i].max(0)for i in I]);ce=(lo+hi)/2;ex=hi-lo;ty=np.array([Y[i[0],0]for i in I])
        if q=='b':
            # tracks: many small equal pads side by side
            small=[c for c in range(n) if ty[c]!=8 and len(I[c])<=24 and ex[c,0]>.15 and max(ex[c,1],ex[c,2])<.45 and min(ex[c,1],ex[c,2])<.2]
            G={}
            for c in small:G.setdefault((round(ce[c,0],1),int(round(ex[c,0]*60)),int(ty[c])),[]).append(c)
            strands=[]
            for g in G.values():
                if len(g)<24:continue
                g=np.array(g);t=cKDTree(ce[g][:,1:]);d=t.query(ce[g][:,1:],2)[0][:,1];lim=np.median(d)*1.9+.01;seen=set()
                for s in range(len(g)):
                    if s in seen:continue
                    st=[s];seen.add(s);grp=[]
                    while st:
                        a=st.pop();grp.append(a)
                        for b in t.query_ball_point(ce[g[a],1:],lim):
                            if b not in seen:seen.add(b);st.append(b)
                    if len(grp)>=20:strands.append(g[grp])
            loops=[]
            for g in strands:
                c0=ce[g][:,1:];m=(c0.min(0)+c0.max(0))/2;h=(np.ptp(c0[:,0]))/2;Lz=np.ptp(c0[:,1])/2
                if h<.08 or Lz<.4 or c0[:,0].min()>.35:continue # a stack of pads somewhere else
                # order along the loop: nearest neighbour walk
                left=set(range(len(g)));cur=int(np.argmin(c0[:,0]+abs(c0[:,1]-m[1])*.01));order=[cur];left.discard(cur);dirz=1
                while left:
                    L=np.array(sorted(left));d=np.linalg.norm(c0[L]-c0[cur],axis=1)
                    if len(order)==1:d=d+np.where(c0[L][:,1]>c0[cur,1],0,9)  # first step forward along the ground
                    j=int(L[np.argmin(d)]);
                    if d.min()>.6:break
                    order.append(j);left.discard(j);cur=j
                if len(order)<len(g)*.9:print('  !',k,'loop',len(order),len(g))
                g=g[order];c0=ce[g][:,1:];N=len(g);ang=[]
                for a in range(N):t=c0[(a+1)%N]-c0[a-1];ang.append(np.arctan2(t[0],t[1]))
                pit=np.linalg.norm(np.roll(c0,-1,0)-c0,axis=1);closed=pit[-1]<np.median(pit)*2.2;avg=float(np.mean(pit[:-1]))
                for a in range(N):
                    d=c0[(a+1)%N]-c0[a];r=(ang[(a+1)%N]-ang[a]+np.pi)%(2*np.pi)-np.pi
                    if a==N-1 and not closed:d=np.zeros(2);r=0
                    T.append([3,ce[g[a],0],c0[a,0],c0[a,1],d[0],d[1],r,avg]);idx[I[g[a]]]=len(T)-1
                rep[1]+=1;loops.append((ce[g,0].mean(),c0.min(0),c0.max(0)))
            # wheels
            W=[]
            for c in range(n):
                if ex[c,1]<.16 or abs(ex[c,1]-ex[c,2])>.10*ex[c,1] or idx[I[c][0]]:continue
                R=(ex[c,1]+ex[c,2])/4;v=P[I[c]][:,1:]-ce[c,1:];r=np.hypot(v[:,0],v[:,1]);out_=r>R*.95
                a=np.unique(np.round(np.arctan2(v[out_,0],v[out_,1])/(2*np.pi)*48)%48)
                if len(a)<8 or r.max()>R*1.04 or ex[c,0]>R*2.4:continue
                low=lo[c,1]<max(.2,R*.4);tr=any(abs(ce[c,0]-x)<.6 and ce[c,2]>a0[1]-.05 and ce[c,2]<b0[1]+.05 and ce[c,1]<b0[0] for x,a0,b0 in loops)
                if low or tr:W.append((R,c))
            W.sort(reverse=True);H=[]
            for R,c in W:
                h=next((h for h in H if np.hypot(*(ce[c,1:]-h[1]))<.05 and abs(ce[c,0]-h[0])<.5),None)
                if h:h[3].append(c);h[0]=h[0]
                else:H.append([ce[c,0],ce[c,1:].copy(),R,[c]])
            H=[h for h in H if h[2]>.1]
            axles=sorted({round(h[1][1],1)for h in H if abs(h[0])>.3},reverse=True);track=bool(loops);front=[]
            if not track and axles:
                ax=[axles[0]]
                for a in axles[1:]:
                    if ax[-1]-a>.3:ax.append(a)
                front=ax[:2]if len(ax)>=4 else ax[:1]
            for h in H:
                x,c,R,cs=h;st=1 if any(abs(c[1]-f)<.2 for f in front)and abs(x)>.3 else 0;xs=[lo[a,0]for a in cs]+[hi[a,0]for a in cs];x0,x1=min(xs)-.14,max(xs)+.14
                T.append([1+st,x,c[0],c[1],R,0,0,0]);t=len(T)-1
                for a in range(n):
                    if idx[I[a][0]]or lo[a,0]<x0 or hi[a,0]>x1:continue
                    v=P[I[a]][:,1:]-c
                    rm=np.hypot(v[:,0],v[:,1]).max()
                    if rm<R*1.035 or rm<R*1.12 and max(ex[a,1],ex[a,2])<R*.4:idx[I[a]]=t
                rep[0]+=1
        # barrels
        B=[c for c in range(n)if ex[c,2]>1.0 and ex[c,0]<.45 and ex[c,1]<ex[c,2]*.7 and ex[c,0]<ex[c,2]*.2 and idx[I[c][0]]==0 and hi[c,2]>.8 and ty[c]!=8]
        if B and q!='b':
            f=max(hi[c,2]for c in B);B=[c for c in B if hi[c,2]>f-.3];cen=[]
            whole=max(P[:,2].max(),0)
            if f>whole-.5:
                for c in B:
                    i=I[c];zz=P[i][:,2];a=P[i][zz>zz.max()-.15].mean(0);b=P[i][zz<zz.min()+.15].mean(0);cen.append((a,b,max(ex[c,0]/2,.06)))
                t=None
                for c in range(n):
                    if idx[I[c][0]]:continue
                    for a,b,r in cen:
                        f_=(ce[c,2]-b[2])/(a[2]-b[2]);
                        if f_<.02 or f_>1.2:continue
                        m=b+(a-b)*f_
                        if np.hypot(ce[c,0]-m[0],ce[c,1]-m[1])<.05+r*.3 and ex[c,0]<r*4.2+.02 and lo[c,2]>b[2]-.15:
                            if t is None:T.append([4,0,0,0,0,(a[1]-b[1])/(a[2]-b[2]),0,0]);t=len(T)-1
                            idx[I[c]]=t;break
                rep[2]+=len(cen)
        if len(T)>1:out[q]=(idx.astype('<u2'),np.array(T,'<f4'))
    return out,rep
BLD='ihq ipower isupply ibarracks ifactory iair iflak isilo iuplink rtunnel iammo idock'.split()
def house(k):
    out={};rep=[0,0,0]
    for q,p in M[k]['p'].items():
        P,l,n=comps(p,M[k]['s']);Y=np.frombuffer(base64.b64decode(p['Y']),'u1').reshape(-1,4);T=[[0]*8];idx=np.zeros(len(P),int);o=np.argsort(l,kind='stable');cut=np.searchsorted(l[o],np.arange(n+1));I=[o[cut[c]:cut[c+1]]for c in range(n)];lo=np.array([P[i].min(0)for i in I]);hi=np.array([P[i].max(0)for i in I]);ce=(lo+hi)/2;ex=hi-lo;ty=np.array([Y[i[0],0]for i in I])
        def give(cs,row):T.append(row);[idx.__setitem__(I[c],len(T)-1)for c in cs]
        for c in range(n):
            if ty[c]==10 and len(I[c])>=60 and ex[c,1]<.07 and .25<ex[c,0]<1.2 and abs(ex[c,0]-ex[c,2])<.03: # a fan: thin blades on a dark round hole
                b=[a for a in range(n)if a!=c and ty[a]==1 and np.hypot(ce[a,0]-ce[c,0],ce[a,2]-ce[c,2])<.04 and abs(ce[a,1]-ce[c,1])<.08 and ex[a,1]<.05 and max(ex[a,0],ex[a,2])<=ex[c,0]+.02]
                if b:give(b,[6,ce[c,0],ce[c,1],ce[c,2],0,0,0,0]);rep[0]+=1
        if k=='ihq'and q=='b':
            d=[a for a in range(n)if np.hypot(ce[a,0]+2.16,ce[a,2]+1.62)<.22 and 3.7<ce[a,1]<4.3 and len(I[a])in(247,16,10)];assert len(d)==3,d;give(d,[5,-2.24,3.7,-1.77,0,0,0,0]);rep[1]+=1
        if k=='ifactory'and q=='b':
            d=[a for a in range(n)if abs(ce[a,0]-.215)<.08 and abs(ce[a,2]-2.38)<.05 and ex[a,0]<.4 and ce[a,1]>.9];assert len(d)==4,d;give(d,[7,0,0,0,0,0,0,0]);rep[2]+=1
        if len(T)>1:out[q]=(idx.astype('<u2'),np.array(T,'<f4'))
    return out,rep
if __name__=='__main__':
    import pickle;R={}
    for k in dict.fromkeys(VEH):
        if k not in M:print('no',k);continue
        o,rep=rig(k);R[k]=o;print(k,'wheels',rep[0],'tracks',rep[1],'barrels',rep[2],{q:int((a[0]>0).sum())for q,a in o.items()},'steer',sum(1 for a in o.values()for t in a[1]if t[0]==2))
    for k in BLD:
        o,rep=house(k);print(k,'fans, dish, crane',rep)
        if o:R[k]=o
    pickle.dump(R,open('page/rig.pkl','wb'))
