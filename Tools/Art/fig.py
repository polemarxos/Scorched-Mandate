# ανθρώπινες φιγούρες: σώμα από το Human Base Meshes του Blender Studio (CC0), σκελετός, ρούχα σε στρώσεις, εξοπλισμός
import bmesh,numpy as np
from mathutils import Matrix,Euler,Vector,Quaternion,noise
R0={'hips':((0,.02,.90),(0,.02,1.0),None),'spine':((0,.02,1.0),(0,.03,1.18),'hips'),'chest':((0,.03,1.18),(0,.02,1.40),'spine'),'neck':((0,.02,1.40),(0,-.01,1.50),'chest'),'head':((0,-.01,1.50),(0,-.02,1.69),'neck')}
for s,k in((1,'L'),(-1,'R')):R0.update({'clav'+k:((s*.03,.0,1.39),(s*.185,.03,1.345),'chest'),'arm'+k:((s*.185,.03,1.345),(s*.285,.045,1.07),'clav'+k),'fore'+k:((s*.285,.045,1.07),(s*.385,-.005,.88),'arm'+k),'hand'+k:((s*.385,-.005,.88),(s*.42,-.045,.805),'fore'+k),'fing'+k:((s*.42,-.045,.805),(s*.435,-.07,.72),'hand'+k),'thigh'+k:((s*.10,.01,.88),(s*.135,.005,.48),'hips'),'shin'+k:((s*.135,.005,.48),(s*.165,.06,.09),'thigh'+k),'foot'+k:((s*.165,.06,.09),(s*.21,-.09,.02),'shin'+k)})
def al(a,b):return Vector(a).normalized().rotation_difference(Vector(b).normalized()).to_matrix().to_4x4()
class Fig:
    """rig σε στάση ηρεμίας· pose() δίνει θέσεις χεριών και ποδιών, μετά όλα ψήνονται"""
    def __init__(f,kind='m',bulk=1.):
        d=np.load(f'/home/claude/hum/{kind}.npz');f.v=d['v'].copy();f.f=[tuple(dict.fromkeys(map(int,q)))for q in d['f']];f.k=1.69/f.v[:,2].max();f.v*=f.k;f.kind=kind
        me=bpy.data.meshes.new('body');me.from_pydata(f.v.tolist(),[],f.f);me.update();f.body=bpy.data.objects.new('body',me);S.collection.objects.link(f.body)
        ad=bpy.data.armatures.new('a');f.arm=bpy.data.objects.new('a',ad);S.collection.objects.link(f.arm);bpy.context.view_layer.objects.active=f.arm;bpy.ops.object.mode_set(mode='EDIT')
        if kind=='f':fx=lambda p:(p[0]*(.87 if abs(p[0])>.17 and p[2]>.7 else .95),p[1]-.012,p[2]*1.0)
        else:fx=lambda p:p
        f.R={k:(Vector(fx(a)),Vector(fx(b)),p)for k,(a,b,p)in R0.items()}
        for k,(a,b,p)in f.R.items():
            e=ad.edit_bones.new(k);e.head=a;e.tail=b
            if p:e.parent=ad.edit_bones[p]
        bpy.ops.object.mode_set(mode='OBJECT');bpy.ops.object.select_all(action='DESELECT');f.body.select_set(True);f.arm.select_set(True);bpy.context.view_layer.objects.active=f.arm;bpy.ops.object.parent_set(type='ARMATURE_AUTO')
        G={g.index:g.name for g in f.body.vertex_groups};f.dom=[];f.w=[]
        for v in f.body.data.vertices:w={G[g.group]:g.weight for g in v.groups if g.weight>.01};f.w.append(w);f.dom.append(max(w,key=w.get)if w else'head')
        n=np.empty(len(f.v)*3,'f4');f.body.data.vertices.foreach_get('normal',n);f.n=n.reshape(-1,3);f.D={};f.items=[]
    def pose(f,dirs=None,hands=None,feet=None,lean=0,twist=0,head=(0,0),grip=(75,75)):
        D={};dirs=dirs or{};Tl={}
        def put(k,head_,di,roll=0):
            a,b,p=f.R[k];rest=(b-a);m=Matrix.Translation(head_)@al(rest,di)@(Matrix.Rotation(roll,4,rest.normalized())if roll else Matrix())@Matrix.Translation(-a);D[k]=m;Tl[k]=m@b
        def rigid(k,m):D[k]=m;Tl[k]=m@f.R[k][1]
        drop=Vector(dirs.get('hip')or(0,.02,-.045));H=Matrix.Translation(drop);rigid('hips',H)
        L=lambda ax,t,o:Matrix.Translation(o)@Matrix.Rotation(t,4,ax)@Matrix.Translation(-o)
        o=Tl['hips'];sp=H@L('X',lean*.5,f.R['spine'][0])@L('Z',twist*.4,f.R['spine'][0]);rigid('spine',sp);c=sp@L('X',lean*.5,f.R['chest'][0])@L('Z',twist*.6,f.R['chest'][0]);rigid('chest',c);nk=c@L('X',-lean*.45+head[0]*.4,f.R['neck'][0])@L('Z',-twist*.5+head[1]*.4,f.R['neck'][0]);rigid('neck',nk);rigid('head',nk@L('X',-lean*.45+head[0]*.6,f.R['head'][0])@L('Z',-twist*.4+head[1]*.6,f.R['head'][0]))
        for i,k in enumerate('LR'):
            s=1 if k=='L'else-1;rigid('clav'+k,c);a,b,_=f.R['arm'+k];sh=c@a;l1=(b-a).length;l2=(f.R['fore'+k][1]-f.R['fore'+k][0]).length;h=hands and hands.get(k)
            if h:
                t=Vector(h[0]);hint=Vector(h[1])if len(h)>1 else Vector((s*.6,.3,-.8));hd=Vector(h[2])if len(h)>2 else None;d=t-sh;q=min(d.length,(l1+l2)*.985);u=d.normalized();x=(l1*l1-l2*l2+q*q)/(2*q);y=math.sqrt(max(0,l1*l1-x*x));n=(hint-u*hint.dot(u)).normalized();el=sh+u*x+n*y;w=sh+u*q
                put('arm'+k,sh,el-sh);put('fore'+k,el,w-el);put('hand'+k,w,hd if hd else w-el);
            else:
                put('arm'+k,sh,c.to_3x3()@Vector((s*.2,0,-1)));put('fore'+k,Tl['arm'+k],c.to_3x3()@Vector((s*.12,-.3,-1)));put('hand'+k,Tl['fore'+k],c.to_3x3()@Vector((s*.05,-.25,-1)))
            hm=D['hand'+k];a=f.R['fing'+k][0];ax=(f.R['fing'+k][1]-a).cross(Vector((s,0,0))).normalized();ax=Vector((0,-1,0))*1.0;rigid('fing'+k,hm@Matrix.Translation(a)@Matrix.Rotation(math.radians(grip[i])*-s*-1,4,Vector((.45*s*0,-.86,.5)))@Matrix.Translation(-a))
            hp=H@f.R['thigh'+k][0];l1=(f.R['thigh'+k][1]-f.R['thigh'+k][0]).length;l2=(f.R['shin'+k][1]-f.R['shin'+k][0]).length;t=Vector((feet or{}).get(k,(s*.165,.06,.09)));d=t-hp;q=min(d.length,(l1+l2)*.999);u=d.normalized();x=(l1*l1-l2*l2+q*q)/(2*q);y=math.sqrt(max(0,l1*l1-x*x));kn=Vector((s*.18+(feet or{}).get('k'+k,0),-1,0));n=(kn-u*kn.dot(u)).normalized();j=hp+u*x+n*y;an=hp+u*q
            put('thigh'+k,hp,j-hp);put('shin'+k,j,an-j);yaw=(feet or{}).get('y'+k,0);a=f.R['foot'+k][0];rigid('foot'+k,Matrix.Translation(an)@Matrix.Rotation(yaw,4,'Z')@Matrix.Translation(-a))
        f.D=D
        A=np.zeros((len(f.v),4,4))
        N={k:np.array(m)for k,m in D.items()}
        for i,w in enumerate(f.w):
            t=sum(w.values())or 1
            for k,x in w.items():A[i]+=N[k]*(x/t)
            if not w:A[i]=N['head']
        f.A=A
    def shell(f,name,m,cond,off,folds=0,fr=(11,11,34),sub=1,thick=.012,smooth=True,seed=0):
        """κομμάτι ρούχου: οι έδρες του σώματος που περνούν το cond(κορυφή,οστό), λίγο πιο έξω, με πτυχές"""
        keep=[cond(p,d)for p,d in zip(f.v,f.dom)];F=[q for q in f.f if all(keep[i]for i in q)];u=sorted({i for q in F for i in q});ix={a:b for b,a in enumerate(u)};V=[]
        for i in u:
            p=f.v[i];o=off(p,f.dom[i])if callable(off)else off
            if folds:
                q=Vector((p[0]*fr[0]+seed,p[1]*fr[1],p[2]*fr[2]));o+=folds*(noise.noise(q)+.5*noise.noise(q*2.1)+.25*abs(noise.noise(q*.6+Vector((9,2,1)))))
            r=np.array([*(p+f.n[i]*o),1.]);V.append((f.A[i]@r)[:3])
        me=bpy.data.meshes.new(name);me.from_pydata([tuple(map(float,a))for a in V],[],[tuple(ix[i]for i in q)for q in F]);me.update();o=bpy.data.objects.new(name,me);S.collection.objects.link(o);o.data.materials.append(m)
        for q in me.polygons:q.use_smooth=True
        if thick:z=o.modifiers.new('s','SOLIDIFY');z.thickness=thick;z.offset=-1
        if sub:z=o.modifiers.new('u','SUBSURF');z.levels=z.render_levels=sub
        return o
    def on(f,k,fn):
        """ό,τι φτιάξει η fn (σε συντεταγμένες ηρεμίας) ακολουθεί το οστό k"""
        a=set(S.objects);fn();b=[o for o in S.objects if o not in a];bpy.context.view_layer.update()
        for o in b:
            if o.parent is None:o.matrix_world=f.D[k]@o.matrix_world
        return b
    def clear(f):bpy.data.objects.remove(f.body);bpy.data.objects.remove(f.arm)
def ell(l,r,m,seg=20,rot=(0,0,0)):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=1,location=l,segments=seg,ring_count=seg//2,rotation=rot);o=bpy.context.object;o.scale=r;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return fin(o,m,0,True)
def rbox(l,s,m,b=.01,rot=(0,0,0),seg=3):
    o=_box(l,s,m,0,rot);z=o.modifiers.new('b','BEVEL');z.width=b;z.segments=seg;z.limit_method='ANGLE'
    for q in o.data.polygons:q.use_smooth=True
    o.modifiers.new('w','WEIGHTED_NORMAL');return o
TOR={'spine','chest','clavL','clavR','neck'};ARMS={'armL','armR','foreL','foreR'};LEG={'hips','thighL','thighR','shinL','shinR'}
def boot_(s,m,sole):
    """μπότα: φτέρνα, ράχη και μύτη ενωμένα σε ένα δέρμα, λεπτή σόλα, κορδόνια"""
    a=s*.24;q=Matrix.Translation((s*.180,.0,0))@Matrix.Rotation(a,4,'Z');at=lambda x,y,z:tuple(q@Vector((x,y,z)));V=[];F=[]
    # τομές από τη φτέρνα στη μύτη: (y, μισό πλάτος, ύψος)
    P_=[(.092,.018,.060),(.082,.034,.105),(.055,.041,.150),(.020,.042,.158),(-.015,.042,.128),(-.050,.044,.100),(-.085,.048,.080),(-.115,.047,.066),(-.140,.038,.052),(-.155,.018,.036)];n=20
    for y,w,h in P_:
        for i in range(n):t=2*pi*i/n;c,z=cos(t),sin(t);V.append(at(w*abs(c)**.8*(1 if c>0 else-1),y,.022+(h-.022)*max(0,z)**.8+min(0,z)*.004))
    for j in range(len(P_)-1):
        for i in range(n):F.append((j*n+i,j*n+(i+1)%n,j*n+n+(i+1)%n,j*n+n+i))
    F+=[tuple(range(n))[::-1],tuple((len(P_)-1)*n+i for i in range(n))];me=bpy.data.meshes.new('boot');me.from_pydata(V,[],F);me.update();o=bpy.data.objects.new('boot',me);S.collection.objects.link(o);o.data.materials.append(m)
    for f_ in me.polygons:f_.use_smooth=True
    z=o.modifiers.new('u','SUBSURF');z.levels=z.render_levels=2
    V=[];n=24
    for z in(0,.024):
        for i in range(n):t=2*pi*i/n;y=.126*sin(t)-.031;w=.047*(1-.22*smoothst((y+.06)/.12))if y>-.12 else .044;V.append(at(w*cos(t)*(1.02 if z==0 else 1),y,z))
    me=bpy.data.meshes.new('sole');me.from_pydata(V,[],[(i,(i+1)%n,n+(i+1)%n,n+i)for i in range(n)]+[tuple(range(n))[::-1],tuple(range(n,2*n))]);o=bpy.data.objects.new('sole',me);S.collection.objects.link(o);o.data.materials.append(sole)
def smoothst(x):x=min(1,max(0,x));return x*x*(3-2*x)
def dress(f,M,coat=False,sleeves=True,boot=.30,mask='full',loose=1.,tuck=False):
    skin=f.shell('skin',M['skin'],lambda p,d:d in('head','neck')or(not M.get('glove')and d[:4]in('hand','fing')),0,0,sub=1,thick=0)
    f.shell('trousers',M['pants'],lambda p,d:(d in LEG or d=='spine'and p[2]<1.06)and p[2]>.19,lambda p,d:.016+.026*loose*(1-abs(p[2]-.5)*.9)+(.014 if p[2]<boot+.09 else 0),.024*loose,(9,9,17))
    f.shell('shaft',M['boot'],lambda p,d:.085<p[2]<boot and(d[:4]in('foot','shin')),lambda p,d:.013,.003,sub=1)
    for k,s in(('L',1),('R',-1)):f.on('foot'+k,lambda s=s:boot_(s,M['boot'],M['sole']))
    f.shell('jacket',M['coat'],lambda p,d:(d in TOR and p[2]<1.455)or(sleeves and(d in ARMS or d[:4]=='hand'and p[2]>.875*f.k))or(d in('hips','thighL','thighR')and p[2]>(.86 if not tuck else .97)),lambda p,d:.016+.020*loose+(.012 if p[2]<.95 and d in LEG else 0),.022*loose,(10,10,20),seed=3)
    if M.get('glove'):f.shell('gloves',M['glove'],lambda p,d:d[:4]in('hand','fing')or(d[:4]=='fore'and p[2]<.92*f.k),.004,.0,sub=1,thick=.004)
    if mask=='full':f.shell('mask',M['mask'],lambda p,d:(d in('head','neck'))and not(1.545<p[2]<1.595 and p[1]<-.06),lambda p,d:.006 if p[2]>1.53 else .009,.003,(30,30,50),thick=.004)
    elif mask=='low':f.shell('mask',M['mask'],lambda p,d:d in('head','neck')and p[2]<1.555 and not(p[1]>.02 and p[2]>1.53),.008,.006,(20,20,60),thick=.004)
def helmet(f,p,m,nvg=False,cover=True):
    def b():
        lathe([(.118,-.05),(.122,-.01),(.124,.03),(.114,.075),(.085,.112),(.045,.128),(0,.132)],m,(0,-.012,1.60),(.08,0,0),36);S.objects[-1].scale=(.98,1.2,1)
        for s in(-1,1):rbox((s*.118,.0,1.605),(.016,.13,.03),p.k,.004);rbox((s*.116,.01,1.555),(.035,.07,.085),p.k,.015);rod((s*.112,-.05,1.56),(s*.06,-.08,1.475),.006,p.k,6);rod((s*.112,.05,1.555),(s*.06,-.075,1.472),.006,p.k,6)
        rbox((0,-.155,1.645),(.045,.02,.05),p.k,.004);rbox((0,.115,1.63),(.07,.03,.04),p.b,.008)
        if nvg:
            rbox((0,-.185,1.66),(.03,.05,.03),p.k,.005)
            for s in(-1,1):cyl((s*.034,-.21,1.655),.02,.085,p.k,(pi/2-.15,0,0),.004,n=20);cyl((s*.034,-.253,1.649),.0165,.006,p.lens,(pi/2-.15,0,0),0,n=20)
    f.on('head',b)
def goggles(f,p,m=None):
    f.on('head',lambda:(rbox((0,-.135,1.572),(.15,.05,.055),p.k,.02),rbox((0,-.158,1.573),(.132,.012,.042),m or p.lens,.012),[rbox((s*.092,-.05,1.572),(.012,.16,.026),p.k,.004)for s in(-1,1)]))
def vest(f,p,m,pouches=True,mag=3):
    def b():
        rbox((0,-.155,1.205),(.29,.05,.31),m,.03);rbox((0,.135,1.215),(.29,.05,.33),m,.03)
        for s in(-1,1):rbox((s*.10,-.02,1.405),(.055,.27,.028),m,.012,(.0,s*.22,0));rbox((s*.185,-.01,1.13),(.03,.25,.13),m,.012)
        if pouches:
            for i in range(mag):rbox(((i-(mag-1)/2)*.083,-.198,1.115),(.072,.045,.135),m,.012);rbox(((i-(mag-1)/2)*.083,-.215,1.17),(.066,.02,.045),p.b,.006)
            rbox((-.09,-.19,1.27),(.08,.03,.07),p.b,.008);rbox((.09,-.19,1.275),(.055,.035,.10),p.k,.008);rod((.11,-.19,1.31),(.13,-.17,1.52),.004,p.k,5)
            for j in range(3):_box((0,-.1815,1.24+j*.034),(.26,.003,.012),p.b,0)
    f.on('chest',b)
    def belt():
        lathe([(.0,0)],p.k) if 0 else None
        for i in range(14):a=i*2*pi/14;rbox((.175*cos(a),-.01+.135*sin(a),.985),(.085,.02,.05),p.k,.005,(0,0,a+pi/2))
        for a,s_ in((.5,.07),(2.6,.07),(3.6,.09),(5.8,.08)):rbox((.195*cos(a),-.01+.155*sin(a),.955),(s_,.045,.11),m,.012,(0,0,a+pi/2))
    f.on('hips',belt)
def pads(f,p,m):
    for k,s in(('L',1),('R',-1)):f.on('shin'+k,lambda:(ell((s*.137,-.055,.475),(.052,.032,.07),m,16),rbox((s*.137,.0,.50),(.11,.11,.02),p.k,.006)))
def rifle(p,kind='ar',m=None):
    """κάννη προς -Y, λαβή στο (0,0,0)"""
    k=p.k;a=m or p.b;L={'ar':.36,'sniper':.60,'smg':.16,'lmg':.45}[kind]
    rbox((0,-.10,.055),(.038,.27,.06),k,.006);rbox((0,.02,-.03),(.03,.045,.10),k,.01,(.28,0,0));rod((0,.03,.06),(0,.23,.05),.014,k,12);rbox((0,.25,.025),(.034,.10,.115),a,.012);rbox((0,.18,.085),(.03,.12,.02),a,.006)
    rbox((0,-.23-L*.33,.06),(.044,L*.75,.052),a,.008);cyl((0,-.24-L*.72,.062),.0105,L*.95,p.s,(pi/2,0,0),0,n=16);[_box((0,-.12-i*.024,.092),(.022,.012,.01),k,0)for i in range(int(8+L*26))]
    if kind=='lmg':rbox((0,-.12,-.05),(.09,.14,.12),a,.012);[rod((s*.01,-.5,.04),(s*.07,-.62,-.12),.007,k,8)for s in(-1,1)]
    else:rbox((0,-.125,-.045),(.024,.062,.16),k,.006,(-.16,0,0))
    if kind=='sniper':
        cyl((0,-.95,.062),.022,.24,k,(pi/2,0,0),.004,n=20);cyl((0,-.13,.135),.02,.26,k,(pi/2,0,0),.003,n=20);cyl((0,-.28,.135),.03,.07,k,(pi/2,0,0),.004,n=20);cyl((0,-.316,.135),.026,.004,p.lens,(pi/2,0,0),0,n=20);cyl((0,.015,.135),.025,.05,k,(pi/2,0,0),.004,n=20);[rbox((0,y,.108),(.026,.02,.03),k,.004)for y in(-.18,-.06)];[rod((s*.012,-.62,.04),(s*.018,-.40,.02),.006,k,8)for s in(-1,1)]
    else:cyl((0,-.29-L*1.2,.062),.0165,.07 if kind!='smg' else .16,k,(pi/2,0,0),.002,n=16);rbox((0,-.09,.122),(.036,.075,.045),k,.008);cyl((0,-.129,.127),.013,.004,p.lens,(pi/2,0,0),0,n=16);rbox((.03,-.22-L*.4,.072),(.022,.07,.028),k,.005)
    if kind=='ar':cyl((0,-.36,.0),.013,.085,k,(0,0,0),.004,n=14)
def place(fn,loc,rot):
    a=set(S.objects);fn();b=[o for o in S.objects if o not in a];bpy.context.view_layer.update();M=Matrix.Translation(loc)@Euler(rot).to_matrix().to_4x4()
    for o in b:
        if o.parent is None:o.matrix_world=M@o.matrix_world
    return M
