# φιγούρες για το παιχνίδι: στήνονται μία φορά σε στάση ηρεμίας, απλοποιούνται, και μετά παίρνουν 8 εικόνες τρεξίματος + σημάδεμα + αναμονή + πτώση
import sys,types
_sel=sys.argv[1:];sys.argv=['heroes.py'];exec(open('heroes.py').read().split("if __name__=='__main__':")[0])
import json,base64,os
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
GUN={};AIMP={}
_rb=rbox
def rbox(l,s,m,b=.01,rot=(0,0,0),seg=3):return _rb(l,s,m,b,rot,1 if b<.03 else 2)
_cy=cyl
def cyl(*a,**k):k['n']=min(k.get('n',14),12);return _cy(*a,**k)
_pose=Fig.pose;_on=Fig.on;_shell=Fig.shell;_place=place
def pose0(f,**k):
    AIMP.update(k);f.D={b:Matrix()for b in f.R};f.A=np.repeat(np.eye(4)[None],len(f.v),0)
def on0(f,k,fn):
    b=_on(f,k,fn)
    for o in b:o['bone']=k
    return b
def shell0(f,*a,**k):o=_shell(f,*a,**k);o['bone']='*';return o
FIG=[]
def clear0(f):FIG.append(f)
def place0(fn,loc,rot):
    a=set(S.objects);fn();b=[o for o in S.objects if o not in a]
    gun=-.3<loc[0]<0 and loc[2]<1.6
    for o in b:
        if gun:o['bone']='gun'
        else:bpy.data.objects.remove(o)
    if gun:GUN['aim']=Matrix.Translation(loc)@Euler(rot).to_matrix().to_4x4()
Fig.pose=pose0;Fig.on=on0;Fig.shell=shell0;Fig.clear=clear0;place=place0
def rifleman(p,M):
    f=Fig('m');f.pose(**AIM);dress(f,M,mask='low');vest(f,p,M['web']);pads(f,p,p.k);helmet(f,p,M['shell']);patch(f,p)
    f.on('chest',lambda:(rbox((0,.23,1.24),(.29,.14,.36),M['web'],.03),rbox((0,.31,1.18),(.2,.04,.18),M['web'],.02)));place(lambda:rifle(p,'ar',p.k),(-.115,-.27,1.27),(0,0,.18));f.clear()
def patch(f,p):
    f.on('head',lambda:lathe([(.1255,.0),(.1275,.012),(.1245,.028)],p.acc,(0,-.012,1.60),(.08,0,0),28));S.objects[-1].scale=(.98,1.2,1)
    for k,s in(('L',1),('R',-1)):f.on('arm'+k,lambda:rbox((s*.262,.035,1.24),(.012,.075,.085),p.acc,.004,(0,s*-.33,0)))
def rocketeer(p,M):
    f=Fig('m');f.pose(hands={'R':((-.12,-.13,1.42),(-.9,.1,-.5),(.3,-.9,.1)),'L':((.02,-.40,1.44),(.8,-.1,-.7),(-.5,-.8,.3))},feet={'L':(.20,-.16,.09),'R':(-.18,.22,.09),'yR':-.6,'yL':.1},lean=.05,twist=-.35,head=(.0,.32));dress(f,M,mask='low');vest(f,p,M['web'],True,2);helmet(f,p,M['shell']);patch(f,p)
    def tube():cyl((0,-.05,0),.042,1.05,M['shell'],(pi/2,0,0),.004,n=20);cyl((0,-.60,0),.055,.09,p.k,(pi/2,0,0),.006,n=20);cyl((0,.49,0),.055,.09,p.k,(pi/2,0,0),.006,n=20);rbox((-.055,-.18,.055),(.05,.17,.07),p.k,.01);rbox((0,-.14,-.08),(.028,.035,.10),p.k,.008);rbox((0,.02,-.08),(.028,.035,.10),p.k,.008)
    place(tube,(-.115,-.22,1.505),(.06,0,.12));f.on('chest',lambda:[cyl((x,.21,1.28),.045,.62,M['shell'],(0,.12*q,0),.006,n=16)for q,x in((-1,-.07),(1,.07))]);f.clear()
def commando2(p,M):
    f=Fig('m');f.pose(**LOW);dress(f,M,mask='full',loose=.8);vest(f,p,M['web']);pads(f,p,p.k);goggles(f,p,p.lens);patch(f,p)
    f.on('head',lambda:(lathe([(.118,-.01),(.126,.02),(.12,.055),(.08,.085),(0,.095)],M['shell'],(0,-.01,1.61),(.08,0,0),28),[rbox((s*.116,.01,1.555),(.035,.07,.085),p.k,.015)for s in(-1,1)]));S.objects[-1]
    place(lambda:(rifle(p,'smg',p.k),cyl((0,-.62,.062),.022,.2,p.k,(pi/2,0,0),.004,n=16)),(-.15,-.27,1.05),(-.32,0,.72));f.clear()
def worker(p,M):
    f=Fig('m');f.pose(hands={'R':((-.24,-.36,1.02),(-.6,.5,-.6),(.1,-.95,0)),'L':((.24,-.36,1.02),(.6,.5,-.6),(-.1,-.95,0))},feet={'L':(.13,-.05,.09),'R':(-.13,.05,.09),'yR':-.15,'yL':.15},lean=-.03,twist=0,head=(.0,.0));dress(f,M,mask='low')
    vm=mat('#d0651a',.8);wm=mat('#d9d6c8',.6);hm=mat('#d9a520',.45)
    f.on('chest',lambda:(rbox((0,-.115,1.24),(.33,.045,.42),vm,.02),rbox((0,.125,1.24),(.33,.045,.42),vm,.02),rbox((0,-.142,1.20),(.33,.008,.045),wm,.003),rbox((0,.152,1.20),(.33,.008,.045),wm,.003)))
    f.on('head',lambda:(lathe([(.15,-.012),(.132,.0),(.128,.05),(.09,.10),(0,.125)],hm,(0,-.01,1.615),(.05,0,0),24),rbox((0,-.145,1.605),(.18,.08,.012),hm,.004)))
    place(lambda:(rbox((0,0,0),(.46,.34,.30),M['wood'],.012),[rbox((q,0,0),(.035,.355,.315),p.b,.004)for q in(-.17,.17)]),(-.001,-.40,1.10),(0,0,0));f.clear()
H2=dict(worker=(worker,'gr',6000),conscript=(rifleman,'gr',4200),irocket=(rocketeer,'gr',4200),commando=(commando2,'gr',4400),nightjar=(nightjar,'us',6500),lotus=(lotus,'cn',6500),bear=(bear,'ru',7000),kara=(kara,'tr',6500),hermes=(hermes,'gr',7000),shade=(shade,'ir',6500),raven=(raven,'il',7000))
GLOBAL_SCALE=1.05

# the pose of a skeleton without moving the thousands of points of the body, and with feet that can point down
_src=open('fig.py').read();_src=_src[_src.index("    def pose("):_src.index("    def shell(")]
_src=_src[:_src.index("        A=np.zeros")];_src=_src.replace("Matrix.Rotation(yaw,4,'Z')@Matrix.Translation(-a)","Matrix.Rotation(yaw,4,'Z')@Matrix.Rotation((feet or{}).get('p'+k,0),4,'X')@Matrix.Translation(-a)")
assert "'p'+k" in _src
_ns=dict(globals());exec("class T_:\n"+_src,_ns);fast=_ns['T_'].pose
def mix(a,b,t):
    if isinstance(a,dict):return{k:mix(a[k],b.get(k,a[k]),t)if k in a else mix(b[k],b[k],1)for k in list(a)+[q for q in b if q not in a]}
    if isinstance(a,(tuple,list)):return tuple(mix(x,y,t)for x,y in zip(a,b))
    return a+(b-a)*t
def mixm(a,b,t):l,q,s=a.decompose();l2,q2,s2=b.decompose();return Matrix.LocRotScale(l.lerp(l2,t),q.slerp(q2,t),None)
ez=lambda t:t*t*(3-2*t)
def mv(h,M):R=M.to_3x3();return{k:(tuple(M@Vector(v[0])),)+tuple(tuple(R@Vector(q))for q in v[1:])for k,v in h.items()}
def full(p):
    q=dict(hands=p['hands'],feet=dict(p.get('feet')or{'L':(.165,.0,.09),'R':(-.165,.06,.09)}),lean=p.get('lean',0),twist=p.get('twist',0),head=tuple(p.get('head',(0,0))),dirs=dict(p.get('dirs')or{'hip':(0,.02,-.045)}))
    for k in('yL','yR','pL','pR','kL','kR'):q['feet'].setdefault(k,0)
    q['hands']={k:(tuple(v[0]),tuple(v[1]),tuple(v[2]))for k,v in q['hands'].items()}
    return q
CL=dict(run=(0,17),walk=(17,17),idle=(34,33),fire=(67,9),kfire=(76,9),load=(85,25),die=(110,14),die2=(124,14),die3=(138,14),hang=(152,17),jump=(169,1))
def clips(key):
    """(pose, place of the weapon, the whole body) for every frame. The order is CL, the game knows the same numbers"""
    a=full(AIMP);rif=key in('conscript','commando','nightjar','kara','raven');low=full(LOW);gl=Matrix.Translation((-.15,-.27,1.05))@Euler((-.32,0,.72)).to_matrix().to_4x4();gun=GUN['aim'];I4=Matrix();F=[]
    T=lambda x,y,z:Matrix.Translation((x,y,z))
    ag=T(-.115,-.27,1.27)@Matrix.Rotation(.18,4,'Z');aim,am=(full(AIM),ag)if key in('commando','raven','kara')else(a,gun);rest,rm=(low,gl)if rif else(a,gun);work=key=='worker'
    def leg(s,stance,front,back,lift,z0=.09):
        s%=1
        if s<stance:
            u=s/stance;y=front+(back-front)*u;p=.0 if u<.6 else(u-.6)/.4;return y,z0+.075*p*p,.75*p*p-.22*max(0,1-u*5)
        u=(s-stance)/(1-stance);e=ez(u);return back+(front-back)*e,z0+.075*(1-u)+lift*sin(pi*min(1,u*1.05))**1.2,.75*(1-u)**1.5+.55*sin(pi*u)*(1-u)-.22*u
    def go(n,stance,front,back,lift,drop,lean,sway,bob):
        for i in range(n):
            t=i/(n-1);ph=2*pi*t;b=bob*cos(2*ph+.6);ft={}
            for k,s,q in(('L',1,0),('R',-1,.5)):y,z,p=leg(t+q,stance,front,back,lift);ft[k]=(s*(.115 if not work else .13),y,z);ft['p'+k]=p;ft['y'+k]=s*.08;ft['k'+k]=0
            sw=T(.012*sin(ph)*sway,-.07 if not work else 0,drop+.02+b+.012*cos(2*ph+2))@Matrix.Rotation(.10*sin(ph)*sway,4,'Z')@Matrix.Rotation(.04*cos(2*ph)*sway,4,'X')
            h=mv(rest['hands'],sw);F.append((dict(hands=h,feet=ft,lean=lean,twist=.13*sin(ph)*sway+(0 if rif or work else rest['twist']*.6),head=(-.06,.05*sin(ph)),dirs={'hip':(.014*sin(ph),.02,drop+b)}),sw@rm,I4))
    go(17,.38,-.34,.38,.27,-.085,.26,1,.026);go(17,.60,-.27,.30,.11,-.05,.03 if work else .08,.35 if work else .7,.010)
    for i in range(33): # waiting: breathes, shifts its weight, looks around
        t=i/32;ph=2*pi*t;br=sin(ph*2);sh=sin(ph);look=0 if work else .55*(ez(min(1,max(0,(t-.12)/.1)))-ez(min(1,max(0,(t-.36)/.1))))-.6*(ez(min(1,max(0,(t-.55)/.12)))-ez(min(1,max(0,(t-.84)/.1))))
        m=T(.010*sh,0,.007*br)@Matrix.Rotation(.02*sh,4,'Z');p=mix(rest,rest,0);p['hands']=mv(rest['hands'],m);p['lean']=rest['lean']-.012*br;p['twist']=rest['twist']+.05*look;p['head']=(rest['head'][0]+.03*sin(ph*2+1),rest['head'][1]+look);d=rest['dirs']['hip'];p['dirs']={'hip':(d[0]+.018*sh,d[1],d[2]-.004*abs(sh))};F.append((p,m@rm,I4))
    tube=key in('irocket','shade','bear')
    def shot(base,bm):
        for i in range(9):
            q=(0,1,.72,.46,.27,.14,.06,.02,0)[i]*(1.7 if tube else 1);pv=Vector(base['hands']['R'][0])+Vector((0,.2,.05));m=Matrix.Translation(pv)@Matrix.Rotation(-.055*q,4,'X')@Matrix.Translation(-pv)@T(0,.032*q,.006*q);p=mix(base,base,0);p['hands']=mv(base['hands'],m);p['lean']=base['lean']-.05*q;d=base['dirs']['hip'];p['dirs']={'hip':(d[0],d[1]+.012*q,d[2]-.008*q)};F.append((p,m@bm,I4))
    shot(aim,am)
    kn=mix(aim,aim,0);dz=T(0,-.02,-.385);kn['hands']=mv(aim['hands'],dz);kn['dirs']={'hip':(0,.03,-.045-.385)};kn['feet']={'L':(.17,-.28,.09),'R':(-.15,.44,.14),'yL':.1,'yR':-.15,'pL':0,'pR':1.05,'kL':0,'kR':0};shot(kn,dz@am)
    for i in range(25): # a new rocket: the left hand goes to the back and then to the tube
        t=i/24;b=aim if tube or not rif else low;gm=am if b is aim else gl;w=ez(min(1,t/.16))-ez(max(0,(t-.84)/.16));pv=Vector(b['hands']['R'][0]);m=Matrix.Translation(pv)@Matrix.Rotation(.30*w,4,'X')@Matrix.Translation(-pv)@T(0,-.02*w,-.05*w);p=mix(b,b,0);h=mv(b['hands'],m)
        hold=h['L'];bk=((.24,.10,1.30),(.9,.5,-.2),(-.3,.8,.3));fr=tuple((m@gm).to_3x3()@Vector((0,-1,0)));e=(m@gm)@Vector((.03,-.62 if tube else -.14,-.02 if tube else -.12));tb=(tuple(e),(.8,-.1,-.7),(-.5,-.8,.3));tb2=(tuple(e-Vector(fr)*(.22 if tube else 0)+Vector((0,0,0 if tube else .04))),(.8,-.1,-.7),(-.5,-.8,.3));ks=[(0,hold),(.14,hold),(.34,bk),(.42,bk),(.64,tb),(.76,tb2),(.92,hold),(1,hold)]
        for(q0,x),(q1,y)in zip(ks,ks[1:]):
            if q0<=t<=q1:h['L']=mix(x,y,ez((t-q0)/(q1-q0)))
        p['hands']=h;p['head']=(b['head'][0]+.25*w,b['head'][1]*(1-w)+.25*w);F.append((p,m@gm,I4))
    # three ways to fall
    sp=lambda x,y,z,s:((x,y,z),(s*.6,.6,-.2),(s*.8,-.3,.2))
    back=full(dict(hands={'R':((-.62,.02,1.30),(-.4,.8,-.3),(-.8,.1,.4)),'L':((.55,.0,1.62),(.4,.8,-.3),(.5,.1,.8))},feet={'L':(.27,-.06,.12),'R':(-.18,.16,.30),'yR':-.7,'yL':.6,'pL':.5,'pR':.4,'kL':.35,'kR':-.5},lean=-.12,twist=.12,head=(-.15,.5),dirs={'hip':(0,.02,-.05)}))
    fwd=full(dict(hands={'R':((-.42,-.14,1.68),(-.8,.1,-.2),(.1,-.2,.9)),'L':((.40,-.16,1.10),(.8,.2,-.1),(.3,-.3,-.7))},feet={'L':(.22,.05,.12),'R':(-.20,-.04,.28),'yR':-.9,'yL':.7,'pL':1.1,'pR':1.0,'kL':.4,'kR':-.6},lean=.02,twist=-.15,head=(-.2,.8),dirs={'hip':(0,.02,-.05)}))
    side=full(dict(hands={'R':((-.20,-.26,1.12),(-.8,.5,-.4),(.6,-.6,-.2)),'L':((.60,-.10,1.50),(.5,.7,-.4),(.8,-.1,.5))},feet={'L':(.20,-.42,.42),'R':(-.17,.05,.14),'yR':-.6,'yL':.5,'pL':.4,'pR':.5,'kL':.7,'kR':-.2},lean=.06,twist=-.35,head=(.1,-.7),dirs={'hip':(0,.02,-.05)}))
    buck=mix(aim,aim,0);buck['dirs']={'hip':(0,.05,-.30)};buck['lean']=.30;buck['head']=(.35,.1);buck['hands']=mv(aim['hands'],T(0,-.02,-.34))
    def fall(end,ang,rz,lift,mid,gx,gy,gr,pivot):
        end_g=Matrix.Translation((gx,gy,.05))@Euler(gr).to_matrix().to_4x4()
        for i in range(14):
            t=i/13;w=ez(min(1,t/.75));k=mix(mix(aim,buck,mid*sin(pi*min(1,t/.8))),end,w);f=min(1,t/.78);q=f**2.1;bn=0 if f<1 else .035*sin(pi*(t-.78)/.22);A=ang*(q-bn);z=lift*min(1,q*1.2);sg=1 if ang>0 else-1
            R=Matrix.Translation((0,pivot,z))@Matrix.Rotation(rz*q,4,'Z')@Matrix.Rotation(A,4,'X')@Matrix.Translation((0,-pivot,0));g0=am;gt=min(1,t/.6);g=mixm(g0,end_g,gt);g.translation.z=g0.translation.z+(end_g.translation.z-g0.translation.z)*gt**2;F.append((k,g,R))
    fall(back,-1.50,.25,.20,.5,-.75,.35,(0,1.5,.9),.12);fall(fwd,1.50,-.3,.13,1,-.65,-.75,(0,1.5,2.2),-.10);fall(side,-1.50,1.25,.20,.9,.55,-.55,(0,1.5,-.8),.08)
    for i in range(17): # under the parachute
        ph=2*pi*i/16;s=sin(ph);F.append((dict(hands={'R':((-.20,-.03,1.80),(-.9,.2,-.3),(.15,0,1)),'L':((.20,-.03,1.80),(.9,.2,-.3),(-.15,0,1))},feet={'L':(.13,-.10+.05*s,.17),'R':(-.12,.10+.06*sin(ph+1),.20),'yL':.1,'yR':-.1,'pL':.55,'pR':.6,'kL':0,'kR':0},lean=.05+.02*s,twist=.03*s,head=(.25,.15*s),dirs={'hip':(0,.02,-.03)}),T(-.04,-.20,1.10)@Euler((-1.15,0,.35)).to_matrix().to_4x4(),I4))
    j=mix(aim,aim,0);j['feet']={'L':(.15,-.18,.42),'R':(-.15,.26,.34),'yL':.1,'yR':-.1,'pL':.35,'pR':.9,'kL':0,'kR':0};j['lean']=.2;F.append((j,am,I4))
    if work:F=[(p,g,r)for p,g,r in F]
    assert len(F)==170,len(F);return F
def bake(key):
    fn,nat,target=H2[key]
    for o in list(S.objects):bpy.data.objects.remove(o)
    FIG.clear();GUN.clear();AIMP.clear();random.seed(4);a,b,ac,cm=PA[nat];p=pal(a,b,ac,cm);mt=lambda h,ro=.85,me=0:mat(h,ro,me)
    M=dict(skin=mt('#a97b58',.55),coat=p.a,pants=p.a if nat not in('cn','il')else p.b,boot=mt('#2b241d',.7),sole=mt('#17181a',.8),glove=mt('#26272a',.8),mask=mt({'ir':'#2e2a26'}.get(nat,'#25282b'),.95),web=p.b,shell=mt('#555b45',.6,.2),net=mt('#4d5148',.95),wood=mt('#6e4526',.6))
    fn(p,M);f=FIG[0]
    # υλικό -> (ρόλος, είδος επιφάνειας, χρώμα)
    R={p.a.name:(.25,5),p.b.name:(.5,5),p.acc.name:(.75,5),M['shell'].name:(.5,0),p.k.name:(0,10),p.s.name:(0,1),p.lens.name:(0,8),p.g.name:(0,10)}
    if key=='lotus':R[p.a.name]=(0,5)
    if key=='shade':R[M['net'].name]=(.75,5)
    if key=='nightjar':R[M['net'].name]=(.5,5)
    bpy.context.view_layer.update();obs=[o for o in S.objects if o.type in('MESH','CURVE')and o not in(f.body,f.arm)and'bone'in o]
    dg=bpy.context.evaluated_depsgraph_get();E=[]
    for o in obs:me=bpy.data.meshes.new_from_object(o.evaluated_get(dg));me.transform(o.matrix_world);E.append((o,me,sum(len(q.vertices)-2 for q in me.polygons)))
    small=sum(n for _,_,n in E if n<48);big=sum(n for _,_,n in E if n>=48);ratio=min(1,max(.02,(target-small)/big))
    kd=KDTree(len(f.v));[kd.insert(v,i)for i,v in enumerate(f.v)];kd.balance();names=list(f.R)+['gun'];bi={b:i for i,b in enumerate(names)}
    V=[];N=[];Wt=[];C=[];X=[];Y=[];F=[]
    for o,me,n in E:
        t=bpy.data.objects.new('t',me);S.collection.objects.link(t);bpy.context.view_layer.objects.active=t;kb=o['bone'];body=kb=='*'
        if n>=48:z=t.modifiers.new('d','DECIMATE');z.ratio=min(1,max(ratio*(1.5 if body else 3 if kb=='head' else .9),(700 if kb=='head'else 24)/n));z.use_collapse_triangulate=True
        bpy.context.view_layer.update();m2=bpy.data.meshes.new_from_object(t.evaluated_get(bpy.context.evaluated_depsgraph_get()));bm=bmesh.new();bm.from_mesh(m2);bmesh.ops.triangulate(bm,faces=bm.faces)
        for e in bm.edges:e.smooth=len(e.link_faces)!=2 or body or e.calc_face_angle(0)<.75
        for q in bm.faces:q.smooth=True
        bm.to_mesh(m2);bm.free();m2.calc_loop_triangles();cn=m2.corner_normals;mn=o.data.materials[0].name;pr=PR.get(mn,{});ro,ty=R.get(mn,(0,5));col=[max(0,min(1,c))**(1/2.2)for c in lin(pr.get('h','#444444'))[:3]];idx={}
        for tr in m2.loop_triangles:
            for vi,li in zip(tr.vertices,tr.loops):
                nn=cn[li].vector;k=(vi,round(nn.x,1),round(nn.y,1),round(nn.z,1))
                if k not in idx:
                    co=m2.vertices[vi].co;idx[k]=len(V);V.append(co[:]);N.append(nn[:]);w=np.zeros(len(names))
                    if body:
                        for q,j,d in kd.find_n(co,3):
                            for b_,x in f.w[j].items():w[bi[b_]]+=x/(d+.004)
                        w/=max(1e-9,w.sum())
                    else:w[bi[kb]]=1
                    Wt.append(w);C.append(col);X.append((pr.get('rough',.7),pr.get('metal',0),1 if pr.get('em')else 0,ro));Y.append((ty,0,0,0))
                F.append(idx[k])
        bpy.data.objects.remove(t)
    V=np.array(V);N=np.array(N);Wt=np.array(Wt);F=np.array(F).reshape(-1,3);out=[];H1=np.c_[V,np.ones(len(V))]
    fr=clips(key);BM=[]
    for ps,g,root in fr:
        fast(f,**ps);D={k:root@m for k,m in f.D.items()};D['gun']=root@g if root==Matrix()else g;BM.append([np.array(D[b])for b in names])
    BM=np.array(BM);top=np.argsort(-Wt,axis=1)[:,:4];tw=np.take_along_axis(Wt,top,1);tw/=tw.sum(1)[:,None]
    def at(i):
        A=BM[i];Tm=np.einsum('vk,vkij->vij',tw,A[top]);P=np.einsum('vij,vj->vi',Tm,H1)[:,:3];n=np.einsum('vij,vj->vi',Tm[:,:3,:3],N);n/=np.linalg.norm(n,axis=1)[:,None]+1e-9;return P,n
    out=[at(i)for i in range(len(fr))]
    P,n=out[75];bvh=BVHTree.FromPolygons([tuple(v)for v in P],[tuple(map(int,t))for t in F]);ao=[]
    dirs=[Vector((math.sqrt(1-((i+.5)/24)**2)*cos(i*2.39996),math.sqrt(1-((i+.5)/24)**2)*sin(i*2.39996),(i+.5)/24))for i in range(24)]
    for v,q in zip(P,n):
        r=Vector(q).to_track_quat('Z','Y');co=Vector(v)+Vector(q)*.012;h=sum(1 for d in dirs if bvh.ray_cast(co,r@d,.6)[0]is not None);ao.append(1-h/24*.9)
    sc=GLOBAL_SCALE*(1.14 if key not in('conscript','irocket','commando')else 1);sz=max(np.abs(P).max()for P,_ in out);b6=lambda a:base64.b64encode(a.tobytes()).decode();rec={'s':sz*sc/32000,'p':{}}
    sz=float(np.abs(V).max());rec={'s':sz*sc/32000,'p':{}}
    CC=np.round(np.c_[np.array(C),ao]*255).astype('u1');XX=np.round(np.array(X)*255).astype('u1');YY=np.array(Y,'u1')
    P=np.stack([V[:,0],V[:,2],-V[:,1]],1)*32000/sz;n=np.stack([N[:,0],N[:,2],-N[:,1]],1);n/=np.linalg.norm(n,axis=1)[:,None]+1e-9
    W8=np.round(tw*255).astype(int);W8[:,0]+=255-W8.sum(1)
    # the bones in the axes of the game: x, up, and Unity's z which is Blender's y
    K=np.array([[1,0,0,0],[0,0,1,0],[0,1,0,0],[0,0,0,1.]]);G=np.einsum('ij,fbjk,kl->fbil',K,BM,K);G[...,:3,3]*=sc
    rec['p']['k']={'v':[0,0,0],'P':b6(np.round(P).astype('<i2')),'N':b6(np.round(n*127).astype('i1')),'C':b6(CC),'X':b6(XX),'Y':b6(YY),'F':b6(F.reshape(-1).astype('<u2')),'I':b6(top.astype('u1')),'W':b6(W8.astype('u1')),'B':b6(G[...,:3,:].astype('<f2')),'nb':len(names),'nf':len(fr)}
    print(key,len(V),'v',len(F),'t',flush=True);return rec,out,F,C
if __name__=='__main__':
    R={};fn='page/people2.js'
    if os.path.exists(fn):R=json.load(open(fn))
    for k in(_sel or H2):r=bake(k);R[k]=r[0];np.savez(f'/tmp/bn_{k}.npz',P=np.array([q[0]for q in r[1]]).astype('f4'),F=r[2],C=np.array(r[3]))
    json.dump(R,open(fn,'w'))
