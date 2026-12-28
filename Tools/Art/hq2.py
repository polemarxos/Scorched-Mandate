import sys
AA=sys.argv[:];sys.argv=['h']
exec(open('heroes.py').read().split("if __name__=='__main__':")[0]);exec(open('mbt.py').read())
def bpal(n):
    a,b,ac,cm=PA[n];p=Pal2((a,a),(b,b),ac,True);p.a=ph('#a89f8d','concrete_wall_005',.35,.9,0,.5);p.b=ph('#5a5f47','green_metal_rust',.8,.65,.2,.3);p.c=ph('#8e877a','concrete_floor_worn_001',.18,.92,0,.5);p.s=ph('#5b5d5e','metal_plate_02',1,.5,.7,.2);p.k=ph('#26272a','rubberized_track',1.5,.85,0,.2);p.acc=ph(ac,'green_metal_rust',.8,.7,0,.2)
    p.pl=ph('#b9ad95','worn_plaster_wall',.3,.95,0,.5);p.co=ph('#7d8075','corrugated_iron',.5,.6,.4,.6);p.sb=ph('#a08c64','denim_fabric',2,.97,0,.6);p.ct=ph('#59634a','box_profile_metal_sheet',.45,.6,.25,.7);p.gl=mat('#1a2830',.12,.2);p.wd=ph('#7a603f','wood_planks_grey',.6,.9);p.net=ph('#68704c','denim_fabric',2,.95,0,.5,('#3f4630','#8a825a'),2);return p
def hesco(p,x,y,n,rz=0,h=1.05):
    with grp((x,y,.0),rz):
        for i in range(n):
            q=(i-(n-1)/2)*1.02;o=box((q,0,h/2),(1.0,1.0,h),p.sb,.1);
            z=o.modifiers.new('s','SUBSURF');z.subdivision_type='SIMPLE';z.levels=z.render_levels=3;t=bpy.data.textures.new('t','CLOUDS');t.noise_scale=.5;z=o.modifiers.new('d','DISPLACE');z.texture=t;z.strength=.10;z.texture_coords='GLOBAL'
            for k in range(6):
                for s in(-1,1):rod((q-.5+k*.2,s*.53,0),(q-.5+k*.2,s*.53,h),.008,p.s,4)
            for k in range(6):
                for s in(-1,1):rod((q-.5,s*.53,k*h/5),(q+.5,s*.53,k*h/5),.008,p.s,4)
            ell((q,0,h-.02),(.46,.46,.12),mtsoil,16)
def cont(p,l,rz,m,L=4.2):
    with grp(l,rz):
        box((0,0,.95),(L,1.75,1.75),m,.02)
        for s in(-1,1):
            for t in(-1,1):box((s*L/2,t*.87,.95),(.12,.12,1.95),p.b,.01)
            for z in(.03,1.87):box((0,s*.88,z),(L,.1,.12),p.b,.01);box((s*L/2,0,z),(.1,1.75,.12),p.b,.01)
        for y in(-.45,-.2,.2,.45):rod((L/2+.05,y,.15),(L/2+.05,y,1.75),.02,p.s,6)
def net(p,c,w,d,h,sag=.5):
    n=26;V=[];F=[]
    for j in range(n+1):
        for i in range(n+1):
            u,v=i/n*2-1,j/n*2-1;px=min(1,(abs(abs(u)-.66)**2+abs(abs(v)-.66)**2)**.5/.7);z=h-sag*px**.8-(1.35*max(0,max(abs(u),abs(v))-.75)/.25);V.append((c[0]+u*w/2+.08*random.uniform(-1,1),c[1]+v*d/2+.08*random.uniform(-1,1),c[2]+z+.05*random.uniform(-1,1)))
    F=[(j*(n+1)+i,j*(n+1)+i+1,(j+1)*(n+1)+i+1,(j+1)*(n+1)+i)for j in range(n)for i in range(n)if random.random()>.10]
    me=bpy.data.meshes.new('net');me.from_pydata(V,[],F);o=bpy.data.objects.new('net',me);S.collection.objects.link(o);o.data.materials.append(p.net)
    for _ in range(1500):
        q=random.choice(V);a=random.uniform(0,6.3);r=random.uniform(.10,.2);mesh_=[(q[0]+r*cos(a+k*2.1),q[1]+r*sin(a+k*2.1),q[2]+random.uniform(-.02,.09))for k in range(3)];leaves.append(mesh_)
    for u in(-.66,.66):
        for v in(-.66,.66):rod((c[0]+u*w/2,c[1]+v*d/2,c[2]),(c[0]+u*w/2,c[1]+v*d/2,c[2]+h),.05,p.wd,8)
leaves=[]
def hq2(p):
    global mtsoil;mtsoil=ph('#9b8258','sandy_gravel_02',.8,.98,0,.8)
    pad(p,12.4,10.6,.16)
    # κύριο κτίριο: μπετό, δύο όροφοι, εσοχές
    box((-1.1,1.0,1.7),(6.6,5.0,3.1),p.a,.05);box((-2.0,1.5,4.2),(4.4,3.6,2.1),p.pl,.05);parapet((-1.1,1.0,3.25),6.7,5.1,.45,.18,p.a);parapet((-2.0,1.5,5.25),4.5,3.7,.32,.15,p.a)
    for z in(.35,3.12):box((-1.1,1.0,z),(6.75,5.15,.16),p.a,.02)
    for i in range(6):box((-4.2+i*1.25,-1.56,1.75),(.26,.24,2.9),p.a,.03)
    for i in(0,1,3,4):
        x=-3.57+i*1.25;box((x,-1.50,2.1),(.86,.08,.8),p.gl,0);box((x,-1.58,2.55),(1.0,.3,.08),p.a,.01);box((x,-1.58,1.66),(1.0,.22,.07),p.a,.01);[rod((x+q,-1.56,1.7),(x+q,-1.56,2.5),.013,p.s,4)for q in(-.3,-.1,.1,.3)]
    door(p,(-1.07,-1.5,.25),1.0,1.9,p.b);box((-1.07,-2.1,2.55),(1.7,1.3,.12),p.a,.02);[rod((-1.07+s*.72,-2.6,.2),(-1.07+s*.72,-2.6,2.5),.05,p.s,8)for s in(-1,1)];[box((-1.07,-1.95-i*.28,.23-i*.07),(1.5,.3,.14),p.a,.02)for i in range(3)]
    for i in range(3):x=-3.4+i*1.4;box((x,-.31,4.35),(.95,.06,.75),p.gl,0);box((x,-.36,4.8),(1.1,.26,.07),p.a,.01);[box((x,-.35,4.05+k*.12),(.95,.05,.03),p.s,0,(.4,0,0))for k in range(5)]
    box((-1.1,-1.70,3.36),(5.6,.05,.30),p.acc,.01)
    pipe([(2.25,-1.3,.2),(2.25,-1.3,2.9),(2.05,-1.3,3.1)],.06,p.s);pipe([(-4.45,.0,.2),(-4.45,.0,3.0)],.06,p.s);[rod((-4.42,1.2+i*.12,.6),(-4.42,1.2+i*.12,5.0),.02,p.k,5)for i in range(3)]
    # στέγη
    acu(p,(1.2,2.6,3.28));acu(p,(1.2,1.3,3.28),1.57);[box((-.3+i*.0,.2,3.4),(1.4,.5,.3),p.s,.03)for i in(0,)];lathe([(0,0),(.35,.05),(.7,.22),(.95,.5),(.93,.52),(.68,.27),(.33,.1),(0,.06)],p.wh,(-3.3,2.6,5.65),(.9,0,.6),30);rod((-3.3,2.6,5.25),(-3.3,2.6,5.8),.09,p.s,8);rod((-3.3,2.6,5.7),(-3.05,2.15,6.35),.02,p.s,5)
    mast(p,(-.8,2.4,5.25),3.6,.7);rail(p,[(.3,.0),(.3,3.2)],5.25,.55) if 0 else None;ladder(p,(.36,1.6,3.3),(.36,1.6,5.5));cyl((-2.6,.6,5.5),.28,.5,p.s,n=20);[ants(p,[(q,3.1,5.4,2.4)])for q in(-3.9,-.2)]
    bags(p,[(-4.1,.0),(-4.1,-.1)],1);[box((0,0,0),(.01,.01,.01),p.s,0)]
    # ελικοδρόμιο
    box((4.2,2.6,.32),(3.7,3.7,.34),p.c,.04);lathe([(1.38,0),(1.5,.012),(1.62,0)],p.wh,(4.2,2.6,.495),n=48);[box((4.2+q,2.6,.50),(.17,1.2,.015),p.wh,0)for q in(-.38,.38)];box((4.2,2.6,.50),(.65,.17,.015),p.wh,0);[cyl((4.2+a*1.7,2.6+b*1.7,.52),.06,.08,p.ye,n=10)for a in(-1,1)for b in(-1,1)]
    # προστασία και εξοπλισμός
    hesco(p,-4.7,-4.6,3);hesco(p,2.0,-4.6,4);hesco(p,-5.75,-2.2,3,pi/2);hesco(p,5.6,-3.2,3,pi/2)
    cont(p,(3.7,-1.5,.16),0.05,p.ct,3.8);cont(p,(-5.2,3.6,.16),pi/2,ph('#7a5a3c','box_profile_metal_sheet',.45,.6,.25,.7),3.4)
    bags(p,[(-2.9,-3.0),(-2.2,-3.5),(-.1,-3.5),(.6,-3.0)],3,False,.8)
    box((.9,-2.35,.55),(1.3,.75,.8),p.b,.04);[box((.9-.55+i*.12,-2.74,.6),(.05,.02,.5),p.k,0)for i in range(9)];cyl((1.35,-2.2,1.1),.06,.4,p.k,n=10)
    [drum(p,(x,y,.16),p.b if i%2 else p.rs)for i,(x,y)in enumerate(((-4.6,-1.2),(-4.6,-1.9),(-4.0,-1.75)))];crate(p,(-3.4,-2.3,.16),(.9,.6,.5),.3);crate(p,(-3.3,-2.3,.67),(.6,.45,.35),.8);[cyl((5.1,-.05,.28+i*.2),.38,.2,p.k,n=22)for i in range(3)]
    cable(p,[(.9,-2.0,.3),(.4,-1.9,.2),(.1,-1.6,.3),(.2,-1.55,1.2)],.03)
    net(p,(3.7,-1.55,.16),5.2,3.8,3.1)
    rod((-5.6,-3.6,0),(-5.6,-3.6,6.2),.07,p.s,10);box((-4.55,-3.6,5.45),(2.05,.03,1.3),p.acc,0)
def compile_leaves(p):
    V=[q for t in leaves for q in t];me=bpy.data.meshes.new('l');me.from_pydata(V,[],[(i*3,i*3+1,i*3+2)for i in range(len(leaves))]);o=bpy.data.objects.new('l',me);S.collection.objects.link(o);o.data.materials.append(p.net);return o
if __name__=='__main__':
    A=AA;out,W,H,sm=A[1],int(A[2]),int(A[3]),int(A[4]);n='gr'
    a=set(S.objects);random.seed(7);a1,b1,ac,cm=PA[n];q=Pal2((a1,a1),(b1,b1),ac,True);tx='green_metal_rust';q.a=ph(a1,tx,.7,.7,.1,.3);q.b=ph(b1,tx,.7,.7,.1,.3);q.acc=ph(ac,tx,.7,.7);q.c=ph('#b3a890','concrete_floor_worn_001',.2,.9);hq(q);greeb(q,G['ihq'],6);bpy.context.view_layer.update()
    e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in S.objects:
        if o not in a and o.parent is None and o!=e:o.parent=e
    e.location=(-7.6,0,0)
    a=set(S.objects);p=bpal(n);hq2(p);compile_leaves(p);bpy.context.view_layer.update();e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in S.objects:
        if o not in a and o.parent is None and o!=e:o.parent=e
    e.location=(7.4,0,0)
    g=ph('#a58a63','coast_sand_01',.13,.95,0,.9);bpy.ops.mesh.primitive_plane_add(size=300);bpy.context.object.data.materials.append(g)
    w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load('/home/claude/tex/sky.hdr');w.node_tree.links.new(t.outputs[0],N['Background'].inputs[0]);N['Background'].inputs[1].default_value=.6;sun(3.6,(1,.9,.76),(.75,.55,-.8),.02)
    c=bpy.data.cameras.new('c');c.lens=70;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);t=Vector((0,0,1.6));o.location=t+Vector((0,-.80,.62)).normalized()*56;o.rotation_euler=(t-o.location).to_track_quat('-Z','Y').to_euler();S.camera=o
    S.render.engine='CYCLES';S.cycles.samples=sm;S.cycles.use_denoising=True;S.cycles.max_bounces=4;S.render.resolution_x=W;S.render.resolution_y=H;S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.render.filepath=out;bpy.ops.render.render(write_still=True)
