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
H2=dict(worker=(worker,'gr',3200),conscript=(rifleman,'gr',4200),irocket=(rocketeer,'gr',4200),commando=(commando2,'gr',4400),nightjar=(nightjar,'us',6500),lotus=(lotus,'cn',6500),bear=(bear,'ru',7000),kara=(kara,'tr',6500),hermes=(hermes,'gr',7000),shade=(shade,'ir',6500),raven=(raven,'il',7000))
GLOBAL_SCALE=1.05
def frames(key):
    a=AIMP;F=[];rif=key in('conscript','commando','nightjar','kara','raven');low=dict(LOW);gl=Matrix.Translation((-.15,-.27,1.05))@Euler((-.32,0,.72)).to_matrix().to_4x4();gun=GUN['aim']
    def feet(ph):
        r={}
        for k,s,q in(('L',1,0),('R',-1,pi)):c=ph+q;r[k]=(s*.115,-.36*cos(c)+.03,.10+.24*max(0,sin(c)));r['y'+k]=s*.08
        return r
    for i in range(8):
        ph=i*pi/4;hp=dict(low['hands'])if rif else dict(a['hands']);b=.022*cos(2*ph);h={k:((v[0][0],v[0][1]-.07,v[0][2]-.05+b),)+tuple(v[1:])for k,v in hp.items()};g=gl if rif else gun
        F.append((dict(hands=h,feet=feet(ph+pi),lean=.24,twist=.10*sin(ph)+(0 if rif else a.get('twist',0)*.6),head=(-.05,0),dirs={'hip':(0,.02,-.07+b)}),Matrix.Translation((0,-.07,-.05+b))@g))
    ag=Matrix.Translation((-.115,-.27,1.27))@Matrix.Rotation(.18,4,'Z');F.append((dict(AIM),ag)if key in('commando','raven','kara')else(dict(a),gun));F.append((dict(low),gl)if rif else(dict(a),gun))
    F.append((dict(hands={'R':((-.52,.02,1.12),(-.6,.5,-.3)),'L':((.48,-.10,1.22),(.6,.5,-.3))},feet={'L':(.24,-.20,.14),'R':(-.20,.06,.10),'yR':-.7,'yL':.6},lean=-.10,twist=.3,head=(.3,.5),dirs={'hip':(0,.02,-.08)}),Matrix.Translation((-.55,-.05,.95))@Euler((1.45,.3,.5)).to_matrix().to_4x4()))
    return F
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
        if n>=48:z=t.modifiers.new('d','DECIMATE');z.ratio=min(1,max(ratio*(1.5 if body else 3 if kb=='head' else .9),24/n));z.use_collapse_triangulate=True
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
    for ps,g in frames(key):
        _pose(f,**ps);D=dict(f.D);D['gun']=g;A=np.array([np.array(D[b])for b in names]);T=np.einsum('vb,bij->vij',Wt,A);P=np.einsum('vij,vj->vi',T,H1)[:,:3];n=np.einsum('vij,vj->vi',T[:,:3,:3],N);n/=np.linalg.norm(n,axis=1)[:,None]+1e-9;out.append((P,n))
    P,n=out[8];bvh=BVHTree.FromPolygons([tuple(v)for v in P],[tuple(map(int,t))for t in F]);ao=[]
    dirs=[Vector((math.sqrt(1-((i+.5)/24)**2)*cos(i*2.39996),math.sqrt(1-((i+.5)/24)**2)*sin(i*2.39996),(i+.5)/24))for i in range(24)]
    for v,q in zip(P,n):
        r=Vector(q).to_track_quat('Z','Y');co=Vector(v)+Vector(q)*.012;h=sum(1 for d in dirs if bvh.ray_cast(co,r@d,.6)[0]is not None);ao.append(1-h/24*.9)
    sc=GLOBAL_SCALE*(1.14 if key not in('conscript','irocket','commando')else 1);sz=max(np.abs(P).max()for P,_ in out);b6=lambda a:base64.b64encode(a.tobytes()).decode();rec={'s':sz*sc/32000,'p':{}}
    CC=np.round(np.c_[np.array(C),ao]*255).astype('u1');XX=np.round(np.array(X)*255).astype('u1');YY=np.array(Y,'u1')
    for i,(P,n)in enumerate(out):
        P=np.stack([P[:,0],P[:,2],-P[:,1]],1)*32000/sz;n=np.stack([n[:,0],n[:,2],-n[:,1]],1);rec['p']['f%x'%i]={'v':[0,0,0],'P':b6(np.round(P).astype('<i2')),'N':b6(np.round(n*127).astype('i1')),'C':b6(CC),'X':b6(XX),'Y':b6(YY),'F':b6(F.reshape(-1).astype('<u2'))}
    print(key,len(V),'v',len(F),'t',flush=True);return rec,out,F,C
if __name__=='__main__':
    R={};fn='page/people.js'
    if os.path.exists(fn):R=json.load(open(fn))
    for k in(_sel or H2):r=bake(k);R[k]=r[0];np.savez(f'/tmp/bk_{k}.npz',P=np.array([q[0]for q in r[1]]),F=r[2],C=np.array(r[3]))
    json.dump(R,open(fn,'w'))
