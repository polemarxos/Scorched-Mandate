import sys
A=sys.argv[:];sys.argv=['x']
s=open('export2.py').read();s=s[:s.index("out={};only")];exec(s);exec(open('fig.py').read())
TX='/home/claude/tex/t/'
def ph(tint,tex=None,sc=5,rough=.85,metal=0,bump=.35,c2=None,cs=9,spl=0):
    """υλικό με φωτογραφία υφάσματος/μετάλλου σε κουτί, και παραλλαγή από θόρυβο"""
    m=bpy.data.materials.new('p');m.use_nodes=True;N=m.node_tree.nodes;L=m.node_tree.links;b=P(m);tc=N.new('ShaderNodeTexCoord');mp=N.new('ShaderNodeMapping');mp.inputs['Scale'].default_value=(sc,)*3;g=N.new('ShaderNodeNewGeometry');L.new(g.outputs['Position'],mp.inputs[0]);base=N.new('ShaderNodeRGB');base.outputs[0].default_value=lin(tint);col=base.outputs[0]
    if c2:
        for i,h in enumerate(c2):
            n=N.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=cs*(1+.3*i);n.inputs['Detail'].default_value=3;q=N.new('ShaderNodeMapping');q.inputs['Location'].default_value=(i*7.3,i*3.1,2);q.inputs['Scale'].default_value=(1,1,1.8);L.new(g.outputs['Position'],q.inputs[0]);L.new(q.outputs[0],n.inputs['Vector']);r=N.new('ShaderNodeValToRGB');r.color_ramp.elements[0].position=.53;r.color_ramp.elements[1].position=.55;L.new(n.outputs[0],r.inputs[0]);x=N.new('ShaderNodeMixRGB');x.inputs[2].default_value=lin(h);L.new(r.outputs[0],x.inputs[0]);L.new(col,x.inputs[1]);col=x.outputs[0]
    if tex:
        t=N.new('ShaderNodeTexImage');t.image=bpy.data.images.load(TX+tex+'_c.jpg',check_existing=True);t.projection='BOX';t.projection_blend=.3;L.new(mp.outputs[0],t.inputs[0]);bw=N.new('ShaderNodeRGBToBW');L.new(t.outputs[0],bw.inputs[0]);a=np.empty(t.image.size[0]*t.image.size[1]*4,'f4');t.image.pixels.foreach_get(a);mean=float((a.reshape(-1,4)[:,:3]**2.2).mean());mu=N.new('ShaderNodeMath');mu.operation='MULTIPLY';mu.inputs[1].default_value=1/mean;L.new(bw.outputs[0],mu.inputs[0]);x=N.new('ShaderNodeMixRGB');x.blend_type='MULTIPLY';x.inputs[0].default_value=.8;L.new(col,x.inputs[1]);L.new(mu.outputs[0],x.inputs[2]);col=x.outputs[0];u=N.new('ShaderNodeBump');u.inputs['Strength'].default_value=bump;u.inputs['Distance'].default_value=.002;L.new(bw.outputs[0],u.inputs['Height']);L.new(u.outputs[0],b.inputs['Normal'])
    # σκόνη χαμηλά
    sp=N.new('ShaderNodeSeparateXYZ');L.new(g.outputs['Position'],sp.inputs[0]);mr=N.new('ShaderNodeMapRange');mr.inputs[1].default_value=.0;mr.inputs[2].default_value=.45;mr.inputs[3].default_value=.13;mr.inputs[4].default_value=.03;L.new(sp.outputs[2],mr.inputs[0]);x=N.new('ShaderNodeMixRGB');x.inputs[2].default_value=lin('#a08a66');L.new(mr.outputs[0],x.inputs[0]);L.new(col,x.inputs[1]);L.new(x.outputs[0],b.inputs['Base Color'])
    b.inputs['Roughness'].default_value=rough;b.inputs['Metallic'].default_value=metal
    if spl:b.inputs['Sheen Weight'].default_value=spl
    PR[m.name]=dict(h=tint,rough=rough,metal=metal);return m
def skin(h):
    m=ph(h,None,5,.48);b=P(m);b.inputs['Subsurface Weight'].default_value=.18;b.inputs['Subsurface Radius'].default_value=(.012,.004,.002);return m
class HP:pass
def pal(a,b,acc,camo):
    p=HP();cl='denim_fabric';p.a=ph(a,cl,7,.9,0,.3,camo,8,.15);p.b=ph(b,cl,8,.88,0,.35);p.k=ph('#1b1c1e','rubberized_track',9,.55,0,.2);p.s=ph('#5c6064','metal_plate_02',4,.35,.9,.1);p.acc=ph(acc,cl,8,.8);p.lens=mat('#10202c',.05,.3);p.g=mat('#ff8a1f',.2,0,.9);p.arm=ph(b,'green_metal_rust',4,.5,.35,.25);p.wh=ph('#c9c8c0','green_metal_rust',4,.5,.2,.2);return p
PA={'us':('#7d8186','#4d5358','#2f6fd0',('#5f666c','#a3a7a8','#3b4147')),'cn':('#3a3f42','#4a4438','#8e1f22',('#24282a','#3d4246')),'ru':('#4d5a42','#2c3428','#9c2a20',('#333d2c','#6b6a48','#22281f')),'tr':('#5b6468','#363d41','#a8252c',('#3c4549','#828b8c','#252b2f')),'gr':('#6f754f','#3f4431','#2a62a8',('#4c5139','#8f8a62','#2d3226')),'ir':('#a58a60','#66553a','#2f7d42',('#7f6b49','#c6a873','#544630')),'il':('#7d7a63','#4d503f','#3a82b8',('#5f6256','#a9a58c','#3d4035'))}
def cloth(name,m,pts,quads,sub=2,th=.006):
    me=bpy.data.meshes.new(name);me.from_pydata(pts,[],quads);me.update();o=bpy.data.objects.new(name,me);S.collection.objects.link(o);o.data.materials.append(m)
    for q in me.polygons:q.use_smooth=True
    z=o.modifiers.new('s','SOLIDIFY');z.thickness=th;z=o.modifiers.new('u','SUBSURF');z.levels=z.render_levels=sub;return o
def cape(f,m,z0=1.44,z1=.62,w0=.17,w1=.36,back=.17,n=11,rows=12,seed=1,bone='chest',span=pi*1.05):
    def b():
        V=[];Q=[]
        for j in range(rows):
            t=j/(rows-1);z=z0+(z1-z0)*t
            for i in range(n):
                a=pi/2+(i/(n-1)-.5)*span;r=w0+(w1-w0)*t**.8;fo=.022*t*math.sin(i*2.3+seed)+.03*t*noise.noise(Vector((i*.6,t*3,seed)));V.append(((r+fo)*cos(a),.02+(back*(.6+.5*t)+fo)*sin(a)/ .9*1.0,z+.02*noise.noise(Vector((i*.9,t*2,seed+4)))))
        for j in range(rows-1):
            for i in range(n-1):q=j*n+i;Q.append((q,q+1,q+n+1,q+n))
        cloth('cape',m,V,Q)
    f.on(bone,b)
def hood(f,m,up=0,top=1.665):
    f.shell('hood',m,lambda p,d:d in('head','neck')and not(p[1]<-.045 and 1.47<p[2]<top),lambda p,d:.028+up,.012,(14,14,20),thick=.008)
def scarf(f,m,z=1.44,r=.105,n=3):
    def b():
        for k in range(n):
            c=bpy.data.curves.new('sc','CURVE');c.dimensions='3D';c.bevel_depth=.024;c.bevel_resolution=5;c.resolution_u=6;sp=c.splines.new('NURBS');N=22;sp.points.add(N-1);sp.use_cyclic_u=True;sp.order_u=4
            for i in range(N):a=i*2*pi/N;q=r+.010*math.sin(i*1.9+k*2.3)-.007*k;sp.points[i].co=(q*1.05*cos(a),-.02+q*sin(a),z+k*.030+.012*math.sin(i*1.3+k*2.1),1);sp.points[i].radius=1+.35*math.sin(i*2.7+k)
            c.materials.append(m);o=bpy.data.objects.new('sc',c);S.collection.objects.link(o)
    f.on('neck',b)
AIM=dict(hands={'R':((-.13,-.24,1.23),(-.7,.35,-.75),(.25,-.95,.0)),'L':((.03,-.50,1.265),(.75,.1,-.8),(-.3,-.9,.2))},feet={'L':(.19,-.13,.09),'R':(-.17,.25,.09),'yR':-.55,'yL':.12},lean=.10,twist=-.25,head=(.02,.15))
LOW=dict(hands={'R':((-.17,-.22,1.03),(-.8,.45,-.4),(.4,-.85,-.25)),'L':((.13,-.36,.93),(.8,.2,-.5),(-.6,-.75,-.1))},feet={'L':(.20,-.03,.09),'R':(-.20,.10,.09),'yR':-.45,'yL':.3},lean=.04,twist=-.1,head=(.0,.28))
def nightjar(p,M):
    f=Fig('m');f.pose(**AIM);dress(f,M,mask='full');vest(f,p,M['web']);pads(f,p,p.k);helmet(f,p,M['shell'],True) if 0 else None;hood(f,M['net'],.012);cape(f,M['net'],1.45,.50,.19,.33,.19);goggles(f,p)
    R=np.random.default_rng(3)
    def rag():
        for i in range(210):
            a=pi/2+R.uniform(-1.6,1.6);z=R.uniform(.62,1.44);t=(1.45-z)/.95;r=.19+.14*t**.8+.02;x,y=r*cos(a),.02+(.19*(.6+.5*t))*sin(a)/.9+.012*sin(a);L=R.uniform(.05,.13);w=R.uniform(.008,.018);b=R.uniform(-.5,.5);mesh([(x-w,y,z),(x+w,y,z),(x+w*.6+b*L*.5,y+.02,z-L),(x-w*.4+b*L*.5,y+.02,z-L)],[(0,1,2,3)],(M['net'],M['coat'],M['web'])[i%3],0)
        for i in range(60):a=R.uniform(-.4,pi+.4);x,y=.118*cos(a),-.0+.13*sin(a);z=R.uniform(1.56,1.70);L=R.uniform(.03,.08);mesh([(x-.008,y,z),(x+.008,y,z),(x+.01*cos(a),y+.02*sin(a),z-L)],[(0,1,2)],(M['net'],M['coat'])[i%2],0)
    f.on('chest',rag);place(lambda:rifle(p,'sniper',M['shell']),(-.115,-.27,1.27),(.0,0,.18));f.clear()
def lotus(p,M):
    f=Fig('f');f.pose(hands={'R':((-.20,-.40,1.20),(-.7,.3,-.8),(.1,-1,.05)),'L':((.21,-.19,1.02),(.9,.35,-.4),(-.5,-.85,.05))},feet={'L':(.17,-.10,.09),'R':(-.17,.14,.09),'yR':-.6,'yL':.15,},lean=.03,twist=.25,head=(-.02,-.15));dress(f,M,mask='low',loose=.45,boot=.40);cape(f,M['coat'],1.05,.40,.165,.30,.17,n=13,rows=10,bone='hips',span=pi*1.45);cape(f,p.acc,1.04,.41,.150,.285,.155,n=13,rows=10,bone='hips',span=pi*1.42);hood(f,M['coat'],.006,1.605);scarf(f,p.acc,1.395,.092,2);pads(f,p,p.k);vest(f,p,M['web'],True,2);f.on('thighR',lambda:(rbox((-.215,.0,.74),(.035,.09,.17),p.k,.012),rbox((-.225,-.01,.83),(.03,.04,.09),p.k,.01),[rbox((-.14,.005,z),(.20,.19,.018),p.k,.006)for z in(.71,.78)]))
    f.on('chest',lambda:(rbox((0,.15,1.2),(.24,.09,.32),M['shell'],.03),[cyl((s*.07,.2,1.27),.03,.012,p.g,(pi/2,0,0),0,n=20)for s in(-1,1)],rod((.1,.16,1.35),(.13,.18,1.75),.004,p.k)))
    f.on('head',lambda:(rbox((0,-.142,1.572),(.14,.02,.035),M['shell'],.012),_box((0,-.153,1.572),(.125,.004,.012),p.g,0)))
    f.on('foreL',lambda:(rbox((.345,-.02,.965),(.075,.09,.15),M['shell'],.012,(0,.45,0)),_box((.392,-.03,.955),(.006,.07,.11),p.g,0,(0,.45,0))));place(lambda:rifle(p,'smg',M['shell']),(-.19,-.46,1.235),(.02,0,.05));place(lambda:[rbox((0,0,0),(.13,.13,.035),M['shell'],.015)]+[rod((0,0,.01),(.12*cos(a),.12*sin(a),.015),.008,p.k)for a in(.78,2.36,3.93,5.5)]+[cyl((.12*cos(a),.12*sin(a),.03),.062,.004,p.lens,n=28)for a in(.78,2.36,3.93,5.5)]+[cyl((0,-.07,-.005),.016,.02,p.g,(pi/2,0,0),0,n=16)],(.33,-.30,1.36),(.12,.05,.3));f.clear()
def bear(p,M):
    f=Fig('m');n=f.v.copy();f.pose(hands={'R':((-.30,-.24,.95),(-.9,.5,-.2),(.15,-1,0)),'L':((.10,-.50,1.03),(.9,.0,-.5),(-.7,-.7,-.1))},feet={'L':(.27,-.10,.09),'R':(-.27,.16,.09),'yR':-.6,'yL':.35},lean=.06,twist=-.2,head=(.04,.2));dress(f,M,mask='full',loose=1.5);A=M['shell'];helmet(f,p,A)
    f.on('head',lambda:(rbox((0,-.15,1.565),(.19,.03,.15),A,.02,(.1,0,0)),_box((0,-.168,1.578),(.13,.004,.018),p.g,0),[cyl((s*.05,-.16,1.505),.022,.04,p.k,(pi/2,0,0),.004,n=18)for s in(-1,1)]))
    f.on('chest',lambda:(rbox((0,-.16,1.22),(.42,.10,.36),A,.045,(.06,0,0)),rbox((0,-.215,1.12),(.30,.05,.13),A,.02),rbox((0,.21,1.25),(.44,.24,.46),A,.05),[cyl((s*.13,.30,1.52),.045,.18,p.s,n=20)for s in(-1,1)],[rbox((s*.27,.02,1.40),(.20,.26,.13),A,.05,(0,s*.35,0))for s in(-1,1)],rbox((.28,.02,1.475),(.11,.13,.012),p.acc,.004,(0,.35,0)),[rod((s*.2,.2,1.05),(s*.21,.05,.95),.028,p.s,10)for s in(-1,1)]))
    f.on('hips',lambda:([rbox((s*.13,-.13,.86),(.15,.04,.20),A,.02,(-.1,0,0))for s in(-1,1)],rbox((0,-.14,.95),(.40,.05,.08),p.k,.02)))
    for k,s in(('L',1),('R',-1)):
        f.on('thigh'+k,lambda:(rbox((s*.14,-.085,.68),(.15,.05,.24),A,.025),rod((s*.225,.02,.86),(s*.235,.02,.50),.022,p.s,10)));f.on('shin'+k,lambda:(rbox((s*.15,-.045,.30),(.14,.06,.32),A,.025),ell((s*.137,-.07,.48),(.07,.045,.08),A,18),rod((s*.24,.02,.49),(s*.255,.06,.14),.02,p.s,10)));f.on('foot'+k,lambda:rbox((s*.196,-.055,.095),(.105,.15,.035),A,.016,(.42,0,s*.24)));f.on('fore'+k,lambda:rbox((s*.355,.02,.97),(.10,.11,.17),A,.025,(0,-s*.42*-1,0)));f.on('arm'+k,lambda:rod((s*.27,.09,1.33),(s*.345,.11,1.08),.018,p.s,10))
    def gat():
        for i in range(6):a=i*pi/3;cyl((.042*cos(a),-.50,.06+.042*sin(a)),.013,.72,p.s,(pi/2,0,0),0,n=12)
        [cyl((0,y,.06),.062,.03,p.k,(pi/2,0,0),.004,n=26)for y in(-.24,-.55,-.83)];cyl((0,-.05,.06),.075,.32,A,(pi/2,0,0),.012,n=26);rbox((0,.13,.06),(.12,.14,.13),p.k,.02);rod((0,-.03,.12),(0,-.03,.2),.013,p.k);rod((0,-.16,.12),(0,-.16,.2),.013,p.k);rod((0,-.18,.2),(0,-.01,.2),.016,p.k,10);rbox((0,.04,-.05),(.035,.05,.12),p.k,.01)
    place(gat,(-.27,-.33,.97),(-.03,0,.12))
    q=[Vector((-.30,-.24,1.02)),Vector((-.42,-.05,.98)),Vector((-.42,.15,1.02)),Vector((-.30,.27,1.12))]
    for i in range(26):
        t=i/25*3;k=min(2,int(t));c=q[k].lerp(q[k+1],t-k);_box(c,(.05,.018,.055),p.s if i%2 else p.acc,0,(0,0,t*.5))
    f.clear()
def kara(p,M):
    f=Fig('m');f.pose(hands={'R':((-.16,-.24,1.08),(-.8,.4,-.5),(.4,-.9,-.05)),'L':((.27,-.32,1.42),(.9,.1,-.6),(.1,-.4,.95))},feet={'L':(.20,-.08,.09),'R':(-.19,.14,.09),'yR':-.5,'yL':.2},lean=.03,twist=-.1,head=(-.10,-.22),grip=(20,75));dress(f,M,mask='low');vest(f,p,M['web']);pads(f,p,p.k);helmet(f,p,M['shell']);goggles(f,p,p.lens)
    def dr(l,r):
        place(lambda:(rbox((0,0,0),(.07,.10,.028),M['shell'],.01),[(rod((0,0,.008),(a*.095,b*.095,.012),.007,p.k),cyl((a*.095,b*.095,.026),.055,.003,p.lens,n=24),cyl((a*.095,b*.095,.012),.013,.025,p.k,n=12))for a in(-1,1)for b in(-1,1)],cyl((0,-.055,-.004),.013,.018,p.g,(pi/2,0,0),0,n=14)),l,r)
    dr((.30,-.36,1.60),(.05,0,.2));dr((.62,-.15,1.86),(-.1,.1,.8));dr((-.52,.1,1.90),(.1,-.1,-.4));dr((-.72,-.25,1.55),(.1,.05,.1))
    f.on('chest',lambda:(rbox((0,.24,1.24),(.34,.17,.44),M['shell'],.03),[[rbox((-.085+i*.17,.335,1.10+j*.14),(.14,.03,.115),p.k,.01)for i in(0,1)]for j in range(3)],rod((-.14,.25,1.44),(-.17,.27,1.95),.005,p.k),rbox((0,.24,1.475),(.12,.06,.02),p.acc,.006)));place(lambda:rifle(p,'ar',M['shell']),(-.145,-.28,1.115),(-.1,0,.55));f.clear()
def hermes(p,M):
    f=Fig('m');f.pose(hands={'R':((-.20,-.33,1.10),(-.8,.4,-.5),(.2,-1,.05)),'L':((.10,-.52,1.13),(.8,.0,-.7),(-.5,-.85,.1))},feet={'L':(.16,-.36,.13),'R':(-.17,.38,.30),'yR':-.15,'yL':.05},lean=.24,twist=-.2,head=(.05,.12),**{'dirs':{'hip':(0,.02,-.075)}});dress(f,M,mask='full',loose=.7);A=M['shell'];vest(f,p,M['web']);helmet(f,p,A);goggles(f,p,mat('#b98a2a',.06,.7))
    for s in(-1,1):f.on('head',lambda:[mesh([(s*.128,-.02+i*.012,1.60+i*.022),(s*.132,.10+i*.03,1.635+i*.034),(s*.135,.20+i*.02-i*i*.004,1.67+i*.045),(s*.130,.06+i*.02,1.625+i*.034)],[(0,1,2,3)],p.wh,.0)and S.objects[-1].modifiers.new('s','SOLIDIFY').__setattr__('thickness',.006)for i in range(3)])
    f.on('chest',lambda:(rbox((0,.215,1.24),(.27,.14,.38),A,.03),[(cyl((s*.15,.25,1.20),.062,.34,A,(.12,0,0),.012,n=24),cyl((s*.15,.232,1.005),.052,.07,p.s,(.12,0,0),0,.066,n=24),cyl((s*.15,.228,.985),.040,.02,p.g,(.12,0,0),0,n=20),lathe([(.0625,0),(.066,.02),(.0625,.04)],p.acc,(s*.15,.262,1.29),(.12,0,0),24))for s in(-1,1)],rbox((0,.29,1.30),(.10,.02,.10),p.acc,.008)))
    for k,s in(('L',1),('R',-1)):f.on('shin'+k,lambda:(rbox((s*.155,.075,.27),(.095,.07,.24),A,.02),cyl((s*.155,.12,.16),.026,.08,p.s,(.4,0,0),0,.034,n=20),rod((s*.21,.0,.47),(s*.225,.05,.12),.014,p.s,10),rbox((s*.15,-.05,.30),(.09,.035,.24),A,.018)))
    place(lambda:rifle(p,'ar',A),(-.185,-.38,1.14),(.03,0,.32));f.on('hips',lambda:[rbox((s*.2,.05,.83),(.05,.13,.17),M['web'],.015)for s in(-1,1)]);f.clear()
def shade(p,M):
    f=Fig('m');f.pose(hands={'R':((-.12,-.13,1.42),(-.9,.1,-.5),(.3,-.9,.1)),'L':((.02,-.40,1.44),(.8,-.1,-.7),(-.5,-.8,.3))},feet={'L':(.20,-.16,.09),'R':(-.18,.22,.09),'yR':-.6,'yL':.1},lean=.05,twist=-.35,head=(.0,.32));dress(f,M,mask='full',loose=1.4);hood(f,M['net'],.004);scarf(f,M['net'],1.40,.125,4);cape(f,M['net'],1.42,.86,.18,.25,.17,rows=8);goggles(f,p,mat('#2a2015',.08,.3));vest(f,p,M['web'],True,4);pads(f,p,p.k)
    def rpg():cyl((0,-.05,0),.026,.95,p.b,(pi/2,0,0),0,n=22);cyl((0,.10,0),.034,.26,M['wood'],(pi/2,0,0),.006,n=22);cyl((0,.47,0),.026,.13,p.s,(pi/2,0,0),0,.052,n=22);rbox((0,-.14,-.07),(.028,.035,.10),M['wood'],.008);rbox((0,.02,-.07),(.028,.035,.10),M['wood'],.008);lathe([(.0,.0),(.02,.0),(.047,.12),(.047,.17),(.02,.33),(0,.35)],M['shell'],(0,-.52,0),(pi/2,0,0),24);rbox((-.045,-.16,.05),(.03,.14,.04),p.k,.006);cyl((0,-.60,0),.049,.02,p.acc,(pi/2,0,0),0,n=24)
    place(rpg,(-.115,-.22,1.505),(.06,0,.12));f.on('chest',lambda:[(cyl((x,.21,1.28),.036,.46,M['shell'],(0,.12*q,0),.006,n=20),lathe([(.036,0),(.047,.05),(.02,.2),(0,.21)],M['shell'],(x+.03*q,.21,1.50),n=20))for q,x in((-1,-.09),(0,0),(1,.09))]);f.clear()
def raven(p,M):
    f=Fig('m');f.pose(**LOW);dress(f,M,mask='full',loose=.5);A=M['shell'];vest(f,p,A,False);helmet(f,p,A);gl=mat('#1f95ff',.2,0,1.2)
    f.on('head',lambda:(rbox((0,-.140,1.565),(.175,.055,.13),A,.035),rbox((0,-.171,1.578),(.145,.006,.032),p.lens,.01),_box((0,-.175,1.562),(.11,.003,.004),gl,0)))
    f.on('chest',lambda:(rbox((0,-.18,1.24),(.24,.03,.20),A,.02),_box((0,-.198,1.27),(.05,.004,.05),gl,0,(0,.785,0)),rbox((0,.20,1.25),(.30,.13,.40),A,.035),[_box((s*.07,.268,1.25),(.02,.004,.24),gl,0)for s in(-1,1)],[rbox((s*.225,.02,1.385),(.14,.20,.09),A,.035,(0,s*.4,0))for s in(-1,1)],rod((-.12,.2,1.42),(-.15,.22,1.80),.004,p.k)))
    for k,s in(('L',1),('R',-1)):f.on('shin'+k,lambda:(rbox((s*.148,-.04,.30),(.10,.05,.28),A,.022),ell((s*.137,-.06,.48),(.055,.035,.068),A,18),rod((s*.205,.01,.48),(s*.22,.05,.12),.012,p.s,8)));f.on('thigh'+k,lambda:(rbox((s*.13,-.085,.70),(.11,.03,.19),A,.018),rod((s*.20,.015,.86),(s*.205,.01,.49),.012,p.s,8)))
    f.on('foreL',lambda:(rbox((.35,-.0,.975),(.10,.12,.20),A,.025,(0,.47,0)),_box((.404,-.01,.965),(.004,.08,.13),gl,0,(0,.47,0))))
    def las():
        rbox((0,-.12,.055),(.055,.34,.085),A,.014);rbox((0,.02,-.03),(.03,.045,.10),p.k,.01,(.28,0,0));rbox((0,.17,.04),(.045,.22,.10),A,.018);[rbox((s*.022,-.47,.06),(.018,.42,.065),A,.007)for s in(-1,1)];_box((0,-.46,.06),(.016,.40,.03),gl,0);[rbox((0,-.32-i*.10,.06),(.066,.018,.082),p.k,.005)for i in range(4)];rbox((0,-.10,.125),(.034,.11,.045),p.k,.008);cyl((0,-.158,.128),.014,.004,p.lens,(pi/2,0,0),0,n=16);cyl((0,-.69,.06),.024,.03,p.k,(pi/2,0,0),.004,n=18);cyl((0,-.706,.06),.014,.004,gl,(pi/2,0,0),0,n=16)
    place(las,(-.15,-.27,1.05),(-.32,0,.72));f.clear()
H={'us':nightjar,'cn':lotus,'ru':bear,'tr':kara,'gr':hermes,'ir':shade,'il':raven}
if __name__=='__main__':
    n,out,W,HH,smp=A[1],A[2],int(A[3]),int(A[4]),int(A[5]);random.seed(4);a,b,ac,cm=PA[n];p=pal(a,b,ac,cm)
    M=dict(skin=skin({'us':'#b98a6a','cn':'#c79a78','ru':'#c99c80','tr':'#a97b58','gr':'#b08260','ir':'#96694a','il':'#a87a58'}[n]),coat=p.a,pants=ph('#2c2f31','denim_fabric',8,.88,0,.35)if n=='cn'else p.a if n!='il'else p.b,sole=ph('#17181a',None,9,.8),boot=ph('#2b241d','denim_fabric',9,.6,0,.25),glove=ph('#26272a','denim_fabric',10,.7),mask=ph({'ir':'#2e2a26','gr':'#23262a'}.get(n,'#25282b'),'denim_fabric',11,.95),web=p.b,shell=ph({'us':'#5a6066','cn':'#33383b','ru':'#38422f','tr':'#5d666b','gr':'#4d5239','ir':'#6d5a3c','il':'#5b5d50'}[n],'green_metal_rust',3.2,.5,.3,.3),net=ph({'us':'#4d5148','ir':'#57606a'}.get(n,a),'denim_fabric',6,.95,0,.6,cm if n=='us'else('#8d9396',)if n=='ir'else None,14),wood=ph('#6e4526','wood_planks_grey',3,.55))
    H[n](p,M)
    g=ph('#a58a63','coast_sand_01',.55,.95,0,.8);bpy.ops.mesh.primitive_plane_add(size=60);bpy.context.object.data.materials.append(g)
    for m in(g,):
        N=m.node_tree
    for i in range(70):x,y=random.uniform(-3,3),random.uniform(-2,5);puff((x,y,0),random.uniform(.01,.05),ph('#8a7452','rock_face_03',2,.95)if i==0 else bpy.context.object.data.materials[0]if 0 else g,sub=2)
    w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;t=w.node_tree.nodes.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load('/home/claude/tex/sky.hdr');mp=w.node_tree.nodes.new('ShaderNodeMapping');tc=w.node_tree.nodes.new('ShaderNodeTexCoord');mp.inputs['Rotation'].default_value=(0,0,2.2);w.node_tree.links.new(tc.outputs['Generated'],mp.inputs[0]);w.node_tree.links.new(mp.outputs[0],t.inputs[0]);w.node_tree.links.new(t.outputs[0],w.node_tree.nodes['Background'].inputs[0]);w.node_tree.nodes['Background'].inputs[1].default_value=.55
    sun(3.6,(1,.9,.76),(.95,.12,-.75),.02);area((2.2,2.6,2.6),1.2,110,(.75,.87,1),(0,0,1.2))
    c=bpy.data.cameras.new('c');c.lens=82;c.dof.use_dof=True;c.dof.aperture_fstop=2.8;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);t=Vector((0,-.08,.92 if n!='tr' else 1.02));o.location=Vector((1.55,-4.5,1.55))*(1.12 if n in('tr','ru')else 1);o.rotation_euler=(t-o.location).to_track_quat('-Z','Y').to_euler();c.dof.focus_distance=(t-o.location).length;S.camera=o
    S.render.engine='CYCLES';S.cycles.samples=smp;S.cycles.use_denoising=True;S.cycles.max_bounces=5;S.render.resolution_x=W;S.render.resolution_y=HH;S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.render.filepath=out;S.render.threads_mode='FIXED';S.render.threads=2;bpy.ops.render.render(write_still=True)
