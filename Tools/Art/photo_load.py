# what a crew hangs on its vehicle: bags, rolled canvas, cans, cable, spare links, and one man in the hatch
def load(e):
    bpy.context.view_layer.update();R=random.Random(K.get('seed',5));dg=bpy.context.evaluated_depsgraph_get();MW=e.matrix_world.copy();RM=MW.to_3x3();own=[o for o in S.objects if o.type=='MESH'];pts=[MW.inverted()@(o.matrix_world@Vector(c))for o in own for c in o.bound_box];x0,x1=min(p.x for p in pts),max(p.x for p in pts);y1=max(p.y for p in pts)
    dn=(RM@Vector((0,0,-1))).normalized()
    def down(x,y):
        ok,l,n,i,o,_=S.ray_cast(dg,MW@Vector((x,y,9)),dn);return((MW.inverted()@l),n)if ok else(None,None)
    def flat(x,y,w,l):
        z=[down(x+i*w/2,y+j*l/2)for i in(-1,0,1)for j in(-1,0,1)]
        if any(q[0]is None for q in z):return None
        h=[q[0].z for q in z];return max(h)if max(h)-min(h)<.07 else None
    canv=[steel(h,'cloth',.95,0,'denim_fabric',5,dust=.7)for h in(('#6d6242','#4d5136','#5b4a33')if pat else('#8f7f5c','#6f6749','#7a6446'))];strap=mat('#17150f',.9);can=steel(COL[0]if pat else'#5d6040',dust=.8);cab=steel('#38352f','steel',.5,.8,'metal_plate_02',2);G=[]
    def grp(f,l,rz=0,rx=0,ry=0):
        a=set(S.objects);f();bpy.context.view_layer.update();q=bpy.data.objects.new('g',None);S.collection.objects.link(q)
        for o in S.objects:
            if o not in a and o.parent is None and o!=q:o.parent=q
        q.location=l;q.rotation_euler=(rx,ry,rz);q.parent=e;G.append(q)
    def soft(w,l,h,m,seed):
        import bmesh;b=bmesh.new();bmesh.ops.create_cube(b,size=1);bmesh.ops.subdivide_edges(b,edges=b.edges[:],cuts=9,use_grid_fill=True);r=random.Random(seed);ph_=[r.random()*6 for _ in range(9)]
        for v in b.verts:
            c=v.co;t=Vector((c.x*2,c.y*2,c.z*2));n=(abs(t.x)**4+abs(t.y)**4+abs(t.z)**4)**.25 or 1;s=t/n;q=max(abs(t.x),abs(t.y),abs(t.z));p=s*q;fold=.035*math.sin(p.x*7+ph_[0]+p.z*3)+.03*math.sin(p.y*9+ph_[1]+p.x*4)+.02*math.sin(p.z*11+ph_[2]);p*=1+fold;v.co=Vector((p.x*w/2,p.y*l/2,p.z*h/2+h/2-(.04*h if p.z>0 else 0)*(1-abs(p.x))))
        me=bpy.data.meshes.new('bag');b.to_mesh(me);b.free();o=bpy.data.objects.new('bag',me);S.collection.objects.link(o);me.materials.append(m)
        for f in me.polygons:f.use_smooth=True
        sb=o.modifiers.new('s','SUBSURF');sb.levels=sb.render_levels=1;return o
    def bag(w=.62,l=.34,h=.27):
        m=R.choice(canv);soft(w,l,h,m,R.random());[box((q*w,0,h*.49),(.035,l*1.02,h*1.0),strap,.012)for q in(-.24,.24)];box((0,-l*.5,h*.55),(w*.42,.03,h*.45),m,.012)
    def roll(w=.95,r=.12):cyl((0,0,r),r,w,R.choice(canv),(0,pi/2,0),.02);[cyl((q*w,0,r),r*1.05,.035,strap,(0,pi/2,0),.0)for q in(-.33,0,.33)];[cyl((q*w*.501,0,r),r*.6,.004,strap,(0,pi/2,0),0)for q in(-1,1)]
    def jerry():box((0,0,.23),(.34,.165,.46),can,.03);[box((0,s*.084,.22),(.22,.01,.30),can,.004)for s in(-1,1)];[box((0,q,.49),(.18,.018,.03),can,.006)for q in(-.05,0,.05)];cyl((.12,0,.49),.03,.05,can)
    def ammo():box((0,0,.09),(.30,.15,.18),can,.01);box((0,0,.19),(.31,.16,.02),can,.004);cyl((0,0,.215),.009,.14,strap,(0,pi/2,0),0)
    def wheel():cyl((0,0,.09),.30,.17,rub,(0,0,0),.02);cyl((0,0,.10),.21,.19,army,(0,0,0),.02);cyl((0,0,.11),.07,.22,army)
    # roof of the turret and the deck behind it
    used=[];top=max((down(x/10,y/10)[0]or Vector((0,0,0))).z for x in range(-8,9,4)for y in range(-6,20,4))
    def spot(w,l,ylo,yhi,tries=60,edge=False):
        for _ in range(tries):
            x=R.uniform(x0+.35,x1-.35)*(.85 if edge else .75);y=R.uniform(ylo,yhi);z=flat(x,y,w,l)
            if z is None or any(abs(x-a)<(w+c)/2 and abs(y-b)<(l+d_)/2 for a,b,c,d_ in used):continue
            used.append((x,y,w+.04,l+.04));return x,y,z
    for f,w,l in((roll,1.0,.28),(bag,.66,.40),(jerry,.36,.20),(jerry,.36,.20),(bag,.66,.40),(ammo,.32,.18),(wheel,.62,.62),(roll,1.0,.28),(bag,.66,.40),(ammo,.32,.18)):
        q=spot(w,l,y1*.30,y1*.93)
        if q:grp(f,q,R.uniform(-.08,.08))
    # both sides of the turret, from the middle to the back
    for sd in(-1,1):
        y=.35
        while y<2.6:
            w=R.uniform(.5,.68);zt=down(sd*.45,y)[0]
            if zt is None or zt.z<top-.75:y+=.3;continue
            z=zt.z-.40;o_=MW@Vector((sd*4,y,z));ok,l_,n,_i,_o,_m=S.ray_cast(dg,o_,(RM@Vector((-sd,0,0))).normalized())
            if ok:
                p=MW.inverted()@l_
                if abs(p.x)>.5 and abs(p.x)<x1*.97 and p.z>zt.z-.6:
                    f=R.choice((lambda:bag(w,.24,.30),lambda:bag(w,.26,.34),lambda:(jerry(),box((0,0,.2),(.37,.19,.03),strap,.004))));grp(f,(p.x+sd*.12,y+w/2,z-.12),pi/2)
            y+=w+.07
    # tow cable along the edge of the hull, spare links on the slope in front
    for sd in(-1,1):
        P_=[]
        for i in range(26):
            y=-2.4+i*.2;x=sd*(x1-.75+.03*math.sin(i*.9));q=down(x,y)[0]
            if q and q.z<top-.35 and(not P_ or abs(P_[-1].z-q.z-.03)<.14 and abs(P_[-1].y-y)<.25):P_.append(Vector((x,y,q.z+.03)))
        if len(P_)>6:
            cu=bpy.data.curves.new('c','CURVE');cu.dimensions='3D';cu.bevel_depth=.02;cu.bevel_resolution=3;s=cu.splines.new('NURBS');s.points.add(len(P_)-1);s.use_endpoint_u=True;s.order_u=3
            for a,b in zip(s.points,P_):a.co=(*b,1)
            o=bpy.data.objects.new('c',cu);S.collection.objects.link(o);o.data.materials.append(cab);o.parent=e
    if K.get('links',1):
        for i in range(5):
            x=-.52+i*.26;q,n=down(x,-2.75)
            if q and n.z>.6 and q.z<top-.5:
                nl=(RM.inverted()@n).normalized();o=bpy.data.objects.new('g',None);S.collection.objects.link(o);a=set(S.objects);box((0,0,.03),(.235,.17,.055),rub,.01);[box((0,q2,.065),(.21,.035,.03),stl,.006)for q2 in(-.045,.045)];bpy.context.view_layer.update()
                for z in S.objects:
                    if z not in a and z.parent is None:z.parent=o
                o.rotation_mode='QUATERNION';o.rotation_quaternion=nl.to_track_quat('Z','Y');o.location=q;o.parent=e
    # one man looks out of the hatch
    if K.get('crew',1):
        for x,y in[(sx*a,b)for b in(.5,.7,.3,.9,1.1)for a in(.42,.55,.3)for sx in(-1,1)]:
            q=down(x,y)[0];z=q.z if q else 0
            if z and z>top-.6:K.setdefault('men',[]).append([*(MW@Vector((x,y,0))).xy,ang+.25,'hatch',z-1.28]);break
