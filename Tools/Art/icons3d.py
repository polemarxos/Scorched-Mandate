# εικονίδια δυνάμεων, αναβαθμίσεων και εντολών: πραγματικά αντικείμενα με το φως των εικονιδίων των οχημάτων
import sys
WH=sys.argv[1:] ;sys.argv=['h'];exec(open('shot.py').read().split("out,W,H,sm,dist=")[0].replace("AA=sys.argv[:];",""))
OUT='/home/claude/sm/ico/';os.makedirs(OUT,exist_ok=True)
ST=ph('#8c9296',None,1,.32,.95);GM=ph('#3b4043',None,1,.4,.9);BR=ph('#c9983f',None,1,.25,1);CU=ph('#b0623a',None,1,.3,1);OL=ph('#5d6638','green_metal_rust',.8,.6,.1);OD=ph('#3c4327','green_metal_rust',.8,.6,.1);RE=ph('#b3261a',None,1,.4,.1);YE=ph('#d9a21f',None,1,.42,.1);WT=ph('#d9d5c8',None,1,.5,0);BK=ph('#17181a',None,1,.6,.1);GR=ph('#4f7a3a',None,1,.7,0);WO=ph('#8a6a42','wood_planks_grey',.6,.8,0);CO=ph('#8b8779','concrete_wall_005',.35,.9,0);CL=ph('#66683f','denim_fabric',2,.95,0)
def em(h,s):
    m=bpy.data.materials.new('em');m.use_nodes=True;b=P(m);b.inputs['Base Color'].default_value=(0,0,0,1);b.inputs['Emission Color'].default_value=lin(h)if len(lin(h))==4 else(*lin(h),1);b.inputs['Emission Strength'].default_value=s;return m
FI=em('#ff5a08',1.6);FH=em('#ffc850',1.8);BL=em('#2f8dff',1.5);GN=em('#35e040',.8);RL=em('#f01608',.95);GD=em('#f09a14',.7)
glass=bpy.data.materials.new('gl');glass.use_nodes=True;_b=P(glass);_b.inputs['Base Color'].default_value=(.35,.7,1,1);_b.inputs['Roughness'].default_value=.05;_b.inputs['Alpha'].default_value=.22;_b.inputs['Emission Color'].default_value=(.2,.55,1,1);_b.inputs['Emission Strength'].default_value=.5
def model(n,l=(0,0,0),s=1,rot=(0,0,0)):
    a=set(S.objects);random.seed(7);TP.clear();fn,p,sc=M[n];fn(p);bpy.context.view_layer.update();e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in S.objects:
        if o not in a and o.parent is None and o!=e:o.parent=e
    e.location=l;e.scale=(sc*s,)*3;e.rotation_euler=rot
    for o in S.objects:
        if o in a or o.type not in('MESH','CURVE'):continue
        for q in o.material_slots:
            nm=q.material.name
            if nm not in PR:continue
            if nm not in cache:
                pr=PR[nm];ty=MT.get(nm,10);t=TX_.get(ty);cache[nm]=q.material if pr.get('em')else ph(cam.get(nm,pr['h']),t[0]if t else None,t[1]if t else 1,pr.get('rough',.8),pr.get('metal',0),.4,nat[3]if nm in(I.a.name,)else None,.8)
            q.material=cache[nm]
nat=PA['gr'];cam={I.a.name:nat[0],I.b.name:nat[1],I.acc.name:nat[2]};cache={}
def E(l=(0,0,0),rot=(0,0,0),s=1):
    class G:
        def __enter__(z):z.a=set(S.objects);return z
        def __exit__(z,*k):
            bpy.context.view_layer.update();e=bpy.data.objects.new('g',None);S.collection.objects.link(e)
            for o in S.objects:
                if o not in z.a and o.parent is None and o!=e:o.parent=e
            e.location=l;e.rotation_euler=rot;e.scale=(s,)*3
    return G()
def shell(r,L,m,tip,z=0):lathe([(0,z-L*.5),(r,z-L*.5),(r,z+L*.12),(r*.92,z+L*.24),(r*.7,z+L*.36),(r*.36,z+L*.46),(0,z+L*.5)],m,n=48);cyl((0,0,z-L*.38),r*1.06,L*.07,CU,(0,0,0),.005);lathe([(r*.74,z+L*.345),(r*.40,z+L*.452),(0,z+L*.503)],tip,n=48)
def round_(r,L):lathe([(0,0),(r*1.05,0),(r*1.05,.04*L),(r*.86,.06*L),(r,.09*L),(r,.56*L),(r*.52,.66*L),(r*.52,.72*L),(0,.72*L)],BR,n=40);lathe([(r*.47,.72*L),(r*.44,.84*L),(r*.24,.95*L),(0,L)],CU,n=40)
def msl_(r,L,m,nose,f=True,fire=0):
    lathe([(0,0),(r*.7,0),(r,.05*L),(r,.72*L)],m,n=40);lathe([(r*1.001,.72*L),(r*.86,.82*L),(r*.5,.93*L),(0,L)],nose,n=40);cyl((0,0,.62*L),r*1.02,.03*L,BK)
    if f:[box((r*1.35*cos(a),r*1.35*sin(a),.10*L),(r*1.3,.05,.17*L),GM,.01,(0,0,a))for a in(.78,2.35,3.92,5.5)]
    if fire:lathe([(r*.62,0),(r*.75,-.10*fire),(r*.35,-.6*fire),(0,-fire)],FI,n=24);lathe([(r*.36,-.01),(r*.4,-.1*fire),(0,-.6*fire)],FH,n=24)
def tor(R,r,m,l=(0,0,0),rot=(pi/2,0,0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=R,minor_radius=r,location=l,rotation=rot,major_segments=80,minor_segments=16);o=bpy.context.object;o.data.materials.append(m);bpy.ops.object.shade_smooth();return o
def txt(t,s,m,l=(0,0,0),rot=(pi/2,0,0),d=.12):
    c=bpy.data.curves.new('t','FONT');c.body=t;c.size=s;c.extrude=d;c.bevel_depth=.015;c.align_x='CENTER';c.align_y='CENTER';o=bpy.data.objects.new('t',c);S.collection.objects.link(o);o.location=l;o.rotation_euler=rot;c.materials.append(m)
def slab(pts,d,m,bev=.05,y=0):
    """πολύγωνο στο επίπεδο xz με πάχος d"""
    o=prism([(a,b)for a,b in pts],-d/2,d/2,m,bev);o.rotation_euler=(pi/2,0,0);o.location=(0,y,0);return o
def bolt(m,s=1,x=0,z=0,y=0):
    o=slab([(.25*s+x,1.35*s+z),(-.75*s+x,-.15*s+z),(-.05*s+x,-.15*s+z),(-.35*s+x,-1.35*s+z),(.75*s+x,.3*s+z),(.08*s+x,.3*s+z),(.55*s+x,1.35*s+z)],.28*s,m,.03,y)
def ret(m,R=1.25,z=0,y=0):
    tor(R,.10,m,(0,y,z));[box((R*1.0*cos(a),y,z+R*1.0*sin(a)),(.95*R*.62,.16,.16),m,.03,(0,-a,0))for a in(0,pi/2,pi,1.5*pi)]
def wrench(m,L=2.9):
    box((0,0,0),(.34,.16,L*.72),m,.05)
    for s in(-1,1):
        z=s*L*.42;cyl((0,0,z),.46,.2,m,(pi/2,0,0),.03);o=box((0,0,z+s*.27),(.34,.5,.5),m,0)
        o.hide_render=True;c=[q for q in S.objects if q.type=='MESH'][-2];b=c.modifiers.new('b','BOOLEAN');b.object=o;b.operation='DIFFERENCE'
def bomb(r=.42,L=1.7,m=None):
    m=m or OL;lathe([(0,-L*.5),(r*.45,-L*.48),(r*.85,-L*.30),(r,-L*.05),(r*.95,L*.14),(r*.66,L*.36),(0,L*.5)],m,n=48);lathe([(r*.965,-L*.12),(r*1.012,-L*.05),(r*1.0,.0)],YE,n=48);[box((cos(a)*r*.62,sin(a)*r*.62,L*.42),(r*.85,.04,L*.26),OD,.01,(0,0,a))for a in(0,pi/2,pi,1.5*pi)];tor(r*.92,.045,OD,(0,0,L*.52),(0,0,0))
def fire(l,r):boom(l,r,7);[setattr(o.data,'energy',o.data.energy*.22)for o in S.objects if o.type=='LIGHT'and o.data.type=='POINT']
def cash_(x,z,y=0,rz=0):
    with E((x,y,z),(0,0,rz)):box((0,0,0),(1.25,.62,.30),GR,.02);box((0,0,.0),(.34,.64,.32),WT,.01);[box((0,0,-.12+i*.06),(1.27,.63,.008),WT,0)for i in range(5)]
def coin(x,y,z,rot=(0,0,0),n=1):
    for i in range(n):cyl((x,y,z+i*.13),.44,.11,BR,rot,.02);tor(.36,.03,BR,(x,y,z+i*.13+.055),(0,0,0))
def sand(h='#7a6748'):
    m=ph(h,'coast_sand_01',.4,.95,0);cyl((0,0,-1.55),2.3,.2,m,bev=.08)
def chute():
    m=[];n=16
    for i in range(n):
        a0,a1=i*2*pi/n,(i+1)*2*pi/n;R=[(1.65*sin(t),1.35*cos(t))for t in[k*1.5/7 for k in range(8)]];v=[(r*cos(a),r*sin(a),z+.35)for a in(a0,a1)for r,z in R];mesh(v,[(k,k+1,k+9,k+8)for k in range(7)],OL if i%2 else CL,0)
    [rod((1.62*cos(a),1.62*sin(a),.44),(.25*cos(a),.25*sin(a),-1.0),.018,WT,5)for a in[k*2*pi/12 for k in range(12)]]
IC={
'attack':lambda:(ret(ST,1.25),tor(.42,.06,RL),cyl((0,0,0),.13,.2,RL,(pi/2,0,0))),
'stop':lambda:(slab([(1.45*cos(pi/8+k*pi/4),1.45*sin(pi/8+k*pi/4))for k in range(8)],.22,WT),slab([(1.27*cos(pi/8+k*pi/4),1.27*sin(pi/8+k*pi/4))for k in range(8)],.30,RE),box((0,-.18,0),(1.5,.1,.36),WT,.02)),
'evac':lambda:(box((-.75,.2,0),(1.5,.25,2.7),GM,.05),box((-.75,.06,0),(1.05,.2,2.25),BK,.02),box((-1.62,-.35,0),(.12,1.0,2.3),OL,.04,(0,0,.35)),slab([(-.55,.24),(.55,.24),(.55,.68),(1.55,0),(.55,-.68),(.55,-.24),(-.55,-.24)],.26,GD,.03,-.5)),
'cash':lambda:([cash_(-.55+(i%2)*1.32-.1,-1.0+(i//2)*.33,.1)for i in range(6)],cash_(.0,.02,.05,.25),coin(.95,-.7,-1.1,n=4),coin(-.6,-.85,-1.1,n=2),coin(.15,-.95,-1.1,n=1),txt('$',1.6,BR,(0,-.1,1.0))),
'sell':lambda:(coin(-.75,.1,-1.15,n=9),coin(.25,.25,-1.15,n=13),coin(.15,-.7,-1.15,n=4),slab([(-.22+1.05,1.15),(.22+1.05,1.15),(.22+1.05,-.2),(.62+1.05,-.2),(1.05,-1.0),(-.62+1.05,-.2),(-.22+1.05,-.2)],.26,RE,.03,-.4)),
'fix':lambda:[wr(.75,ST),screw(-.75)],
'repair':lambda:(gear(1.25,OL),wr(.75,ST,-.35)),
'arty':lambda:([tilt(lambda:shell(.27,1.35,OL,YE),(x,0,z),(0,.45,0),(3.14))for x,z in((-.75,1.0),(.25,.75),(1.1,1.35))],fire((-.05,.2,-.95),.72)),
'strike':lambda:(model('jet_us',(-.15,.1,.35),.66,(1.05,-.35,.55)),tilt(lambda:bomb(.24,1.0),(.95,-.6,-.95),(0,-.55,0),3.14)),
'carpet':lambda:([tilt(lambda:bomb(.27,1.12),(-1.15+i*.78,-.1*i,.95-i*.62),(0,-.35,0),3.14)for i in range(4)],fire((-1.0,.3,-1.1),.42),fire((.1,.35,-1.2),.36)),
'storm':lambda:[tilt(lambda:msl_(.16,1.5,OL,RE,True,.75),(x,y,z),(0,.62,0),0)for x,y,z in((-1.35,.3,-.35),(-.6,0,-.95),(-.45,.5,.15),(.3,0,-.6))],
'drop':lambda:(chute(),[o.__setattr__('scale',(.9,)*3)for o in[]],box((0,0,-1.25),(.72,.72,.55),WO,.03),[box((s*.2,0,-1.25),(.06,.75,.58),OD,0)for s in(-1,1)]),
'scan':lambda:(cyl((0,.12,0),1.5,.25,GM,(pi/2,0,0),.05),cyl((0,-.02,0),1.32,.06,BK,(pi/2,0,0)),[tor(r,.022,GN,(0,-.08,0))for r in(.42,.84,1.26)],box((0,-.08,0),(2.5,.02,.025),GN,0),box((0,-.08,0),(.025,.02,2.5),GN,0),mesh([(0,-.10,0),(.35,-.10,1.2),(.9,-.10,.88),(1.2,-.10,.35)],[(0,1,2),(0,2,3)],GN,0),[cyl((x,-.12,z),.09,.04,RL,(pi/2,0,0))for x,z in((-.55,.35),(.3,-.7),(-.75,-.45))]),
'guns':lambda:model('hornet',(0,0,-.25),.55,(.55,0,-.75)),
'boost':lambda:[slab([(-1.2,-.55),(0,.45),(1.2,-.55),(1.2,-.05),(0,.98),(-1.2,-.05)],.3,BR if k else BR,.05).__setattr__('location',(0,0,-1.0+k*.78))for k in range(3)],
'mines':lambda:(sand(),[mine(x,y,s)for x,y,s in((-.75,.45,.75),(.85,.5,.7),(.05,-.75,1.0))]),
'heavy':lambda:(tilt(lambda:bomb(.62,2.4),(.15,0,.35),(0,.45,0),3.14),fire((-.75,.4,-1.0),.5)),
'raid':lambda:[tilt(lambda:delta(),(x,y,z),(1.0,0,.6),0)for x,y,z in((-.75,.3,.75),(.85,.2,.35),(-.1,-.5,-.75))],
'jam':lambda:(lathe([(.55,-1.5),(.42,-1.35),(.12,-1.2),(.09,.2)],GM,n=30),[tor(.62-.13*k,.035,ST,(0,0,-.55+k*.32),(0,0,0))for k in range(4)],ball((0,0,.62),.26,BL),[arc(a)for a in(-1.0,.3,1.6,2.9,4.1)]),
'fort':lambda:shield(ST,OL),
'plating':lambda:([tilt(lambda:(box((0,0,0),(2.1,.22,1.9),OL if k else GM,.06),[cyl((x,-.13,z),.09,.08,ST,(pi/2,0,0),.02,n=6)for x in(-.85,0,.85)for z in(-.78,.78)]),(.32-k*.34,.35-k*.42,.28-k*.28),(0,0,-.35),0)for k in range(3)],),
'line':lambda:[fire((-1.15+i*1.1,.45-.4*i,-.75+.1*i),.50+.10*i)for i in range(3)],
'hole':lambda:(sand(),cyl((0,0,-1.35),1.05,.35,CO,bev=.06),cyl((0,0,-1.17),.82,.04,BK),tilt(lambda:cyl((0,0,0),.9,.12,OD,bev=.03),(0,.95,-.45),(1.25,0,0),0),[box((s*.26,-.1,-.75),(.07,.07,1.3),YE,.01,(.12,0,0))for s in(-1,1)],[box((0,-.1+.02*i,-1.05+i*.25),(.5,.06,.06),YE,.01)for i in range(4)],arrow(GD)),
'ball':lambda:(tilt(lambda:msl_(.34,2.7,WT,RE,True,1.0),(-.45,0,-1.1),(0,.35,0),0),[ball((-.95+random.uniform(-.75,.6),.4,-1.45+random.uniform(-.1,.2)),random.uniform(.22,.42),CO)for _ in range(12)]),
'prec':lambda:(ret(RL,1.2,0,.25),tilt(lambda:msl_(.2,2.2,ST,BK),(-.95,-.3,-.95),(0,.78,0),0)),
'dome':lambda:(sand(),half(1.6,glass),tor(1.6,.05,BL,(0,0,-1.42),(0,0,0)),model('ihq',(0,0,-1.45),.24,(0,0,-.5))),
'loads':lambda:[crate_(x,y,z)for x,y,z in((-.62,.2,-.85),(.62,.2,-.85),(0,.1,.35))],
'overload':lambda:(cyl((0,0,-.95),.95,.5,GM,bev=.06),cyl((0,0,.95),.95,.5,GM,bev=.06),cyl((0,0,0),.72,1.5,glass),bolt(BL,.52,0,0,-.05),[rod((.86*cos(a),.86*sin(a),-.8),(.86*cos(a),.86*sin(a),.8),.06,ST,8)for a in(.5,1.6,2.6,3.7,4.7,5.8)]),
'rounds':lambda:[tilt(lambda:round_(.3,2.5),(x,y,-1.3+.0*x),(0,(x)*.10,0),0)for x,y in((-.8,.1),(0,-.15),(.8,.1))],
'shells':lambda:(tilt(lambda:shell(.42,2.4,GM,BK),(-.35,0,0),(0,.30,0),0),tilt(lambda:shell(.42,2.4,OL,YE),(.6,-.45,-.1),(0,.30,0),0)),
'vest':lambda:vest(),
'cruise':lambda:(tilt(lambda:cruise_(),(.05,0,.15),(0,1.05,0),0),fire((-1.35,.3,-.75),.28)),
'isk':lambda:([tilt(lambda:msl_(.27,2.3,OL,BK,True,.9),(-.75+k*.95,.15*k,-1.0+.25*k),(0,.28,0),0)for k in(0,1)],[ball((-1.1+random.uniform(-.4,1.6),.4,-1.5+random.uniform(-.1,.15)),random.uniform(.18,.34),CO)for _ in range(10)]),
'hyps':lambda:(tilt(lambda:(glider(),),(.1,-.1,.0),(0,-2.35,0),0),),
'mop':lambda:(tilt(lambda:(lathe([(0,-1.5),(.12,-1.45),(.30,-1.0),(.36,-.6),(.36,1.05),(.28,1.3),(0,1.35)],GM,n=44),lathe([(.365,-.35),(.372,-.3),(.365,-.25)],YE,n=44),[box((cos(a)*.42,sin(a)*.42,1.1),(.55,.05,.42),OD,.01,(0,0,a))for a in(.78,2.35,3.92,5.5)]),(.25,-.2,.35),(0,.35,0),0),sand(),[box((-.75+i*.5,.3,-1.25-.05*(i%2)),(.44,.6,.3),CO,.03,(.1*i,.2*i,0))for i in range(4)]),
'cyber':lambda:(box((0,.1,0),(1.75,.22,1.75),BK,.05),box((0,-.05,0),(1.15,.12,1.15),GM,.04),[box((s*1.02,.1,-.7+i*.28),(.34,.08,.10),BR,.01)for s in(-1,1)for i in range(6)],[box((-.7+i*.28,.1,s*1.02),(.10,.08,.34),BR,.01)for s in(-1,1)for i in range(6)],bolt(RL,.42,0,0,-.2)),
'pace':lambda:(tor(1.55,.07,GN,(0,0,-.35),(0,0,0)),[model('mauler',(x,y,-.35),.42,(0,0,.5))for x,y in((-.62,-.6),(.8,-.4),(.1,.75))]),
'guard':lambda:(tor(1.5,.07,BL,(0,0,-1.25),(0,0,0)),tor(1.05,.04,BL,(0,0,-1.25),(0,0,0)),shield2(),),
'radar':lambda:dish(),
'rauto':lambda:(dish(.86,(.0,.2,.1)),[tilt(lambda:gear2(.62),(.95,-.9,-.85),(0,0,0),0)]),
'warheads':lambda:[tilt(lambda:msl_(.27,2.5,WT if k!=1 else ST,RE),(-.85+k*.85,.15 if k!=1 else -.3,-1.25+(.15 if k==1 else 0)),(0,0,0),.4)for k in range(3)],
}
def tilt(f,l,rot,rx):
    with E(l,rot):
        if rx:
            with E((0,0,0),(rx,0,0)):f()
        else:f()
def wr(a,m,y=-.1):
    with E((0,y,0),(0,a,0)):wrench(m)
def screw(a):
    with E((0,.15,0),(0,a,0)):cyl((0,0,-.85),.27,1.1,YE,bev=.08);[box((.25*cos(t),.25*sin(t),-.85),(.06,.06,.9),BK,.01,(0,0,t))for t in(0,1.05,2.1,3.14,4.2,5.2)];cyl((0,0,.45),.09,1.6,ST);box((0,0,1.32),(.24,.07,.25),ST,.01)
def cruise_():
    lathe([(0,-1.5),(.16,-1.5),(.21,-1.35),(.21,1.0),(.17,1.3),(.08,1.5),(0,1.53)],WT,n=36);lathe([(.212,.85),(.212,.95)],RE,n=36);[box((s*.72,0,.05),(1.05,.05,.34),GM,.02,(0,s*-.28,0))for s in(-1,1)];[box((.30*cos(a),.30*sin(a),-1.3),(.5,.04,.26),GM,.01,(0,0,a))for a in(.78,2.35,3.92,5.5)];cyl((0,.24,-.8),.10,.6,GM)
def glider():
    mesh([(0,0,1.7),(-.95,.12,-1.1),(.95,.12,-1.1),(0,-.42,-1.1),(0,.20,-1.1),(0,-.10,1.1)],[(0,5,1),(0,2,5),(5,3,1),(5,2,3),(1,3,4),(3,2,4),(0,1,4),(0,4,2)],GM,.03);[box((s*.72,-.12,-.85),(.05,.5,.5),BK,.02,(0,0,s*.3))for s in(-1,1)]
    lathe([(0,2.05),(.25,1.95),(.45,1.65),(.52,1.35),(.44,1.38),(.22,1.66),(0,1.78)],FI,n=30);lathe([(.24,-1.1),(.32,-1.3),(.16,-1.9),(0,-2.3)],FI,(0,0,0),n=20)
def shield2():
    with E((0,0,.12),(0,0,0),.80):shield(ST,OL)
def gear2(R):cyl((0,0,0),R*.82,.30,BR,(pi/2,0,0),.03);[box((R*.95*cos(a),0,R*.95*sin(a)),(.26,.28,.24),BR,.03,(0,-a,0))for a in[k*pi/4 for k in range(8)]];cyl((0,-.17,0),R*.36,.06,BK,(pi/2,0,0))
def dish(s=1,l=(0,0,0)):
    with E(l,(0,0,0),s):
        lathe([(.75,-1.5),(.62,-1.35),(.22,-1.2),(.16,-.45)],GM,n=30)
        with E((0,.1,-.05),(-.55,0,.55)):
            lathe([(0,.0),(.4,.05),(.85,.22),(1.2,.50),(1.17,.54),(.82,.28),(.38,.12),(0,.08)],WT,(0,0,0),(pi/2,0,0),40);[rod((1.05*cos(a),-.45,1.05*sin(a)),(0,-1.0,0),.03,GM,6)for a in(.5,2.6,4.7)];cyl((0,-1.0,0),.14,.2,RE,(pi/2,0,0),.03)
            [tor(r,.035,GN,(0,-1.0-.28*k,0),(pi/2,0,0))for k,r in((1,.28),(2,.48),(3,.70))]
def gear(R,m):cyl((0,.25,0),R*.82,.35,m,(pi/2,0,0),.03);[box((R*.92*cos(a),.25,R*.92*sin(a)),(.45,.35,.36),m,.04,(0,-a,0))for a in[k*pi/5 for k in range(10)]];cyl((0,.05,0),R*.34,.1,BK,(pi/2,0,0))
def mine(x,y,s):
    with E((x,y,-1.4),(0,0,x),s):cyl((0,0,0),.72,.26,OD,bev=.07);cyl((0,0,.16),.5,.14,OL,bev=.05);cyl((0,0,.27),.17,.12,RE,bev=.03);[cyl((.6*cos(a),.6*sin(a),.14),.05,.05,ST)for a in[k*pi/4 for k in range(8)]]
def delta():
    mesh([(0,-1.15,0),(-1.15,.75,0),(1.15,.75,0),(0,-.95,.14),(-.2,.7,.16),(.2,.7,.16),(0,-.9,-.12)],[(0,1,4,3),(0,3,5,2),(3,4,5),(1,2,5,4),(0,6,1),(0,2,6),(1,6,2)],GM,.02);cyl((0,-.15,.02),.17,1.7,OD,(pi/2,0,0),.05);[box((s*1.1,.68,.15),(.05,.42,.42),GM,.01)for s in(-1,1)];cyl((0,.95,.04),.42,.02,BK,(pi/2,0,0));cyl((0,-1.05,.02),.12,.16,RE,(pi/2,0,0),.03)
def ball(l,r,m):bpy.ops.mesh.primitive_uv_sphere_add(radius=r,location=l,segments=32,ring_count=16);o=bpy.context.object;o.data.materials.append(m);bpy.ops.object.shade_smooth()
def arc(a):
    random.seed(int(a*10)+3);q=(0,0,.62)
    for i in range(1,6):n=(cos(a)*i*.27+random.uniform(-.12,.12),-.1*i+random.uniform(-.05,.05),.62+sin(a)*i*.22+random.uniform(-.13,.13));rod(q,n,.045-.005*i,BL,6);q=n
def shield(a,b):
    def sh(k):return[(0,1.5*k),(.5*k,1.28*k),(1.2*k,1.12*k),(1.2*k,.05*k),(.95*k,-.65*k),(.5*k,-1.15*k),(0,-1.5*k),(-.5*k,-1.15*k),(-.95*k,-.65*k),(-1.2*k,.05*k),(-1.2*k,1.12*k),(-.5*k,1.28*k)]
    slab(sh(1),.3,a,.07);slab(sh(.80),.36,b,.05);slab([(sin(k*pi/5)*(.62 if k%2==0 else .26),cos(k*pi/5)*(.62 if k%2==0 else .26)+.1)for k in range(10)],.46,BR,.02)
def arrow(m):slab([(-.17,.0),(-.17,.75),(-.48,.75),(0,1.4),(.48,.75),(.17,.75),(.17,.0)],.2,m,.02,-.75)
def half(r,m):
    lathe([(r*cos(t),r*sin(t)-1.45)for t in[k*pi/2/16 for k in range(17)]],m,n=64)
def crate_(x,y,z):
    with E((x,y,z),(0,0,-.35+x*.1)):box((0,0,0),(1.05,1.05,1.05),WO,.02);[box((a*.5,b*.5,0),(.14,.14,1.1),OD,.02)for a in(-1,1)for b in(-1,1)];[box((0,b*.5,a*.48),(1.1,.13,.14),OD,.02)for a in(-1,1)for b in(-1,1)];box((0,-.54,0),(.42,.02,.42),YE,0,(0,pi/4,0))
def vest():
    slab([(-.85,-1.3),(-.95,.25),(-.62,.6),(-.62,1.3),(-.32,1.3),(-.25,.85),(.25,.85),(.32,1.3),(.62,1.3),(.62,.6),(.95,.25),(.85,-1.3)],.55,OL,.12);[box((x,-.36,z),(.44,.22,.55),CL,.05)for x in(-.5,0,.5)for z in(-.85,)];[box((0,-.31,z),(1.5,.04,.07),OD,.01)for z in(-.42,-.2,.02,.24)];box((.4,-.36,.42),(.42,.08,.3),OD,.02);box((-.45,-.34,.42),(.5,.05,.2),BK,.01)
S.render.engine='CYCLES';S.cycles.samples=40;S.cycles.use_denoising=True;S.cycles.max_bounces=4;S.render.resolution_x=S.render.resolution_y=192;S.render.film_transparent=True;S.render.image_settings.color_mode='RGBA';S.view_settings.view_transform='Standard';S.view_settings.look='None';S.view_settings.exposure=-.55
w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load('/home/claude/tex/sky.hdr');w.node_tree.links.new(t.outputs[0],N['Background'].inputs[0]);N['Background'].inputs[1].default_value=.75
def clear():
    for o in list(S.objects):bpy.data.objects.remove(o,do_unlink=True)
for k in(WH or IC):
    clear();random.seed(5)
    try:IC[k]()
    except Exception as e:
        import traceback;print('FAIL',k,repr(e),traceback.format_exc().splitlines()[-3]);continue
    sun(4.2,(1,.92,.8),(.75,.35,-.6),.05);sun(1.6,(.55,.75,1),(-.7,-.4,.5),.1)
    c=bpy.data.cameras.new('c');c.type='ORTHO';c.ortho_scale={'drop':3.9,'mines':3.0,'line':3.9,'raid':3.9,'evac':3.9,'hyps':4.7,'arty':3.9}.get(k,3.6);o=bpy.data.objects.new('c',c);S.collection.objects.link(o);d=Vector((.12,-1,.38)).normalized();o.location=d*20+Vector((0,0,{'dome':-.62,'mines':-.85,'hole':-.25}.get(k,0)));o.rotation_euler=(-d).to_track_quat('-Z','Y').to_euler();S.camera=o
    S.render.filepath=OUT+k+'.png';bpy.ops.render.render(write_still=True);print('ok',k,flush=True)
