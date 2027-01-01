wGREY=wmetal('#7d8488',.5);wLG=wmetal('#a7adaf',.45,dust=.2);wDG=wmetal('#33383b',.5);wOLV=wmetal('#4f5a3a',.55);wOLD=wmetal('#39422c',.6);wWHT=wmetal('#a9aaa4',.42,dust=.25);wYEL=wmetal('#c79a1e',.5,dust=.2);wRED=wmetal('#9c2318',.5,dust=.2);wSAND=wmetal('#a58d63',.6);wBLK=wmetal('#17191a',.5,dust=.3);wSTL=wmetal('#77797b',.34,.9,'metal_plate_02',.2)
def wnose(rot):return Matrix.Rotation(rot[2],3,'Z')@Matrix.Rotation(rot[0],3,'X')@Vector((0,-1,0))
def wbomb(L=3.,r=.24,body=None,long=1):
    """a guided wbomb: round wnose, straps along the body, tail with four fins"""
    b=body or wGREY;h=L/2;wlat([(0,-h),(r*.22,-h*.985),(r*.52,-h*.90),(r*.80,-h*.76),(r*.97,-h*.56),(r,-h*.36),(r,h*.28),(r*.86,h*.50),(r*.70,h*.66),(r*.66,h*.97),(0,h)],b);wlat([(r*1.006,-h*.60),(r*1.012,-h*.58),(r*1.018,-h*.54),(r*1.012,-h*.53)],wYEL);wlat([(r*1.02,-h*.25),(r*1.05,-h*.23),(r*1.05,-h*.20),(r*1.02,-h*.18)],wDG);wlat([(r*1.02,h*.08),(r*1.05,h*.10),(r*1.05,h*.13),(r*1.02,h*.15)],wDG)
    for a in(pi/4,3*pi/4,5*pi/4,7*pi/4):
        u=Vector((cos(a),0,sin(a)));wfin(u*r*.6+Vector((0,h*.55,0)),u*r*1.75+Vector((0,h*.76,0)),u*r*1.75+Vector((0,h*.96,0)),u*r*.6+Vector((0,h*.96,0)),wDG,.025);wfin(u*r*.95+Vector((0,-h*.42,0)),u*r*1.28+Vector((0,-h*.25,0)),u*r*1.28+Vector((0,h*.15,0)),u*r*.95+Vector((0,h*.2,0)),b,.02)
def wrocket(L=6.,r=.3,body=None,tip=None,bands=True,fins=True,cone=.26):
    b=body or wOLV;t=tip or b;h=L/2;c=L*cone;wlat([(0,h),(r*.55,h),(r*.72,h*.985),(r,h*.94),(r,-h+c)],b);wlat([(r,-h+c),(r*.97,-h+c*.78),(r*.82,-h+c*.5),(r*.58,-h+c*.24),(r*.28,-h+c*.06),(0,-h)],t);wlat([(r*.62,h*1.0),(r*.5,h*1.035),(0,h*1.0)],wBLK)
    if bands:[wlat([(r*1.0,y-.02*L/6),(r*1.025,y-.012*L/6),(r*1.025,y+.012*L/6),(r,y+.02*L/6)],wDG)for y in(-h+c,-h*.1,h*.5)]
    if fins:
        for a in(pi/4,3*pi/4,5*pi/4,7*pi/4):u=Vector((cos(a),0,sin(a)));wfin(u*r*.9+Vector((0,h*.68,0)),u*r*2.1+Vector((0,h*.90,0)),u*r*2.1+Vector((0,h*.985,0)),u*r*.9+Vector((0,h*.985,0)),wDG,.03)
def wcruise(kind='tom'):
    b=wWHT if kind=='tom'else wGREY if kind=='som'else wLG
    if kind=='tom':
        wlat([(0,-3),(.10,-2.94),(.19,-2.75),(.25,-2.45),(.26,-2.1),(.26,2.3),(.20,2.75),(.14,2.95),(0,3)],b);wlat([(.262,-1.75),(.268,-1.73),(.268,-1.6),(.262,-1.58)],wRED)
        for s in(-1,1):wfin((s*.2,-.55,.0),(s*1.35,-.15,.04),(s*1.35,.12,.04),(s*.2,.05,.0),wLG,.045)
        for a in(0,pi/2,pi,3*pi/2):u=Vector((cos(a),0,sin(a)));wfin(u*.2+Vector((0,2.2,0)),u*.72+Vector((0,2.5,0)),u*.72+Vector((0,2.72,0)),u*.2+Vector((0,2.72,0)),wLG,.03)
        box((0,1.5,-.30),(.26,.75,.20),wLG,.05);box((0,1.11,-.31),(.20,.03,.14),wBLK,.01)
    else:
        w,z=(.30,.24);R=[(-2.6,.12,.03),(-2.3,.62,.5),(-1.9,.92,.9),(-1.4,1,1),(1.7,1,1),(2.3,.8,.7),(2.55,.5,.45)];v=[];f=[];n=20
        for y,sx,sz in R:
            for i in range(n):a=i*2*pi/n;c_,s_=cos(a),sin(a);q=(abs(c_)**3.2+abs(s_)**3.2)**(-1/3.2);v.append((c_*q*w*sx,y,s_*q*z*sz))
        for j in range(len(R)-1):
            for i in range(n):f.append((j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i))
        f.append(tuple(range(n)));f.append(tuple(range(len(v)-1,len(v)-n-1,-1)));mesh(v,f,b,.0);o=bpy.context.object
        for s in(-1,1):wfin((s*.24,-.35,.18),(s*1.45,.35,.22),(s*1.45,.62,.22),(s*.24,.25,.18),b,.045);wfin((s*.2,1.75,.1),(s*.72,2.25,.32),(s*.72,2.5,.32),(s*.2,2.3,.1),b,.03);wfin((s*.16,1.85,-.15),(s*.5,2.3,-.38),(s*.5,2.5,-.38),(s*.16,2.35,-.15),b,.03)
        box((0,-2.28,-.02),(.20,.14,.12),gls,.04);[wlat([(0,0),(0,.001)],wBLK)]
def wglide():
    """a flat arrowhead that rides on its own shock wave"""
    v=[(0,-3.2,0),(-1.05,1.6,-.02),(1.05,1.6,-.02),(0,1.6,.52),(0,1.6,-.34),(-.42,1.6,.28),(.42,1.6,.28),(0,-1.2,.20),(0,-1.2,-.16)];mesh(v,[(0,7,5,1),(0,2,6,7),(7,6,3),(7,3,5),(0,1,4,8),(0,8,4,2),(1,5,3,6,2,4)],wBLK,.025)
    for s in(-1,1):wfin((s*.62,.75,.10),(s*1.0,1.35,.62),(s*1.0,1.65,.62),(s*.62,1.65,.10),wDG,.04)
def wswitchb():
    cyl((0,0,0),.17,2.3,wOLV,(pi/2,0,0),.03);wlat([(0,-1.62),(.10,-1.58),(.16,-1.42),(.17,-1.15)],gls);cyl((0,-1.14,0),.18,.06,wDG,(pi/2,0,0),.01);[wfin((s*.1,y,.12),(s*1.75,y+.05,.20),(s*1.75,y+.28,.20),(s*.1,y+.32,.12),wOLD,.035)for s in(-1,1)for y in(-.75,.62)];cyl((0,1.2,0),.11,.18,wBLK,(pi/2,0,0),.02);wprop(0,1.32,0,.55)
    wfin((0,.9,.1),(0,1.15,.6),(0,1.32,.6),(0,1.2,.1),wOLD,.03)
def wprop(x,y,z,r):
    m=bpy.data.materials.new('pr');m.use_nodes=True;b=P(m);b.inputs['Base Color'].default_value=(.03,.03,.03,1);b.inputs['Alpha'].default_value=.22;cyl((x,y,z),r,.008,m,(pi/2,0,0),0);o=box((x,y,z),(r*1.9,.02,.07),wBLK,.005,(0,.6,0))
def wlancet():
    cyl((0,0,0),.13,2.6,wLG,(pi/2,0,0),.03);wlat([(0,-1.72),(.08,-1.68),(.14,-1.52),(.15,-1.28)],gls)
    for y,l in((-.55,.95),(.85,.78)):
        for a in(pi/4,3*pi/4,5*pi/4,7*pi/4):u=Vector((cos(a),0,sin(a)));wfin(u*.1+Vector((0,y,0)),u*l+Vector((0,y+.05,0)),u*l+Vector((0,y+.25,0)),u*.1+Vector((0,y+.3,0)),wLG,.03)
    wprop(0,1.4,0,.42);wlat([(.131,-.95),(.136,-.93),(.136,-.85),(.131,-.83)],wRED)
def wshahed(body=None):
    b=body or wLG;v=[(0,-1.75,0),(-1.25,1.05,0),(-1.25,1.35,0),(0,1.3,0),(1.25,1.35,0),(1.25,1.05,0)];t=.07;mesh([(x,y,-t)for x,y,_ in v]+[(x*.97,y,t)for x,y,_ in v],[(5,4,3,2,1,0),(6,7,8,9,10,11)]+[(i,(i+1)%6,(i+1)%6+6,i+6)for i in range(6)],b,.03)
    wlat([(0,-1.85),(.10,-1.80),(.19,-1.55),(.23,-1.1),(.23,.9),(.17,1.35),(0,1.42)],b);[wfin((s*1.22,.95,-.30),(s*1.22,1.05,.36),(s*1.22,1.42,.36),(s*1.22,1.38,-.30),b,.04)for s in(-1,1)];cyl((0,1.48,.0),.13,.2,wBLK,(pi/2,0,0),.02);wprop(0,1.62,0,.42)
def wharop():
    wlat([(0,-1.9),(.13,-1.84),(.2,-1.6),(.2,1.0),(.13,1.4),(0,1.45)],wLG);[wfin((s*.15,-.2,.05),(s*2.05,.55,.1),(s*2.05,.85,.1),(s*.15,1.0,.05),wLG,.05)for s in(-1,1)];[wfin((s*.1,-1.35,.02),(s*.75,-1.15,.04),(s*.75,-.95,.04),(s*.1,-.95,.02),wLG,.03)for s in(-1,1)];[wfin((s*1.2,.45,.1),(s*1.2,.75,.62),(s*1.2,1.0,.62),(s*1.2,.95,.1),wLG,.035)for s in(-1,1)];wprop(0,1.5,0,.45);bpy.ops.mesh.primitive_uv_sphere_add(radius=.17,location=(0,-1.45,-.18));bpy.context.object.data.materials.append(gls);bpy.ops.object.shade_smooth()
def wquadc(load=True):
    box((0,0,0),(.42,.62,.16),wBLK,.06);box((0,-.02,.10),(.26,.40,.08),wDG,.03)
    for sx in(-1,1):
        for sy in(-1,1):rod((sx*.15,sy*.2,0),(sx*.85,sy*.75,.06),.04,wBLK,8);cyl((sx*.85,sy*.75,.12),.075,.16,wDG);wrot_(sx*.85,sy*.75,.22)
        rod((sx*.18,-.2,-.05),(sx*.28,-.25,-.42),.022,wBLK,6);rod((sx*.18,.2,-.05),(sx*.28,.25,-.42),.022,wBLK,6);rod((sx*.28,-.4,-.42),(sx*.28,.4,-.42),.022,wBLK,6)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.09,location=(0,-.34,-.06));bpy.context.object.data.materials.append(gls)
    if load:wlat([(0,-.42),(.06,-.38),(.09,-.2),(.09,.1),(.05,.28),(0,.3)],wOLV);S.objects[-1].location=(0,0,-.24)
def wrot_(x,y,z):
    m=bpy.data.materials.new('pr');m.use_nodes=True;b=P(m);b.inputs['Base Color'].default_value=(.02,.02,.02,1);b.inputs['Alpha'].default_value=.28;cyl((x,y,z),.48,.006,m,(0,0,0),0);box((x,y,z),(.92,.05,.012),wBLK,.003,(0,0,random.random()*3))
def wsandbag(l,rz,w=.66):
    m=clo;bpy.ops.mesh.primitive_cube_add(size=2);o=bpy.context.object;s=o.modifiers.new('s','SUBSURF');s.levels=s.render_levels=3;bpy.ops.object.modifier_apply(modifier='s');R=random.random()*9
    for v in o.data.vertices:p=v.co;n=p.length;q=max(abs(p.x),abs(p.y),abs(p.z));k=(1/max(q,.01))**.45;v.co=Vector((p.x*k*w*.52,p.y*k*.20*(1+.05*math.sin(p.x*9+R)),p.z*k*.125*(1+.06*math.sin(p.x*7+R*2))))
    o.data.materials.append(wBAG);bpy.ops.object.shade_smooth();o.location=l;o.rotation_euler=(0,random.uniform(-.05,.05),rz+random.uniform(-.06,.06))
wBAG=ph('#9a8560','denim_fabric',3,.95,0,.5)
def wwall(x0,x1,y,rows,rz=0,z=0):
    for j in range(rows):
        n=int((x1-x0)/.64)
        for i in range(n+1):wsandbag((x0+(i+(j%2)*.5)*.64,y+random.uniform(-.02,.02),z+.12+j*.215),rz)
def whedgehog(l,s=1):
    for r in((.7,.6,0),(-.7,.6,1.05),(.2,1.35,2.2)):
        with_=Euler(r);o=box(l,(.16*s,.05*s,2.1*s),wRUST,.01,r);box(l,(.05*s,.16*s,2.1*s),wRUST,.01,r)
wRUST=wmetal('#5a3d2c',.8,dust=.5)
def wminef(l,s=1,rz=0):
    def f():
        wlat2([(0,0),(.95,0),(1.0,.06),(1.0,.26),(.95,.34),(.72,.38),(.70,.44),(.66,.47),(0,.47)],wMINE);[box((.84*cos(a),.84*sin(a),.36),(.16,.05,.05),wMINE,.015,(0,0,a))for a in[k*pi/8 for k in range(16)]];wlat2([(0,.47),(.30,.47),(.31,.52),(.28,.60),(0,.62)],wDG);wlat2([(0,.62),(.12,.62),(.12,.68),(0,.69)],wRED)
    return wgrp(f,l,(0,0,rz),None,s)
def wlat2(p,m):lathe(p,m,n=64)
wMINE=wmetal('#59603d',.6,dust=.9)
def wgoldbar(l,rz,s=1):
    v=[(-.5,-.19,0),(.5,-.19,0),(.5,.19,0),(-.5,.19,0),(-.43,-.13,.22),(.43,-.13,.22),(.43,.13,.22),(-.43,.13,.22)]
    def f():mesh(v,[(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],wGOLD,.025);box((0,0,.222),(.5,.13,.006),wGOLD,.003)
    return wgrp(f,l,(0,0,rz),None,s)
wGOLD=ph('#e0a530',None,1,.26,1,.12)
def wnotes(l,rz,h='#6f8f70',n=5,s=1):
    """bundles of banknotes without any face on them"""
    i=wImage_notes(h);m=bpy.data.materials.new('n');m.use_nodes=True;N=m.node_tree.nodes;t=N.new('ShaderNodeTexImage');t.image=i;m.node_tree.links.new(t.outputs[0],P(m).inputs['Base Color']);P(m).inputs['Roughness'].default_value=.8;side=mat('#cfd3c4',.9)
    def f():
        for k in range(n):
            z=k*.15;box((0,0,z+.07),(1.0,.44,.13),side,.01);mesh([(-.5,-.22,z+.1365),(.5,-.22,z+.1365),(.5,.22,z+.1365),(-.5,.22,z+.1365)],[(0,1,2,3)],m,0);o=bpy.context.object;u=o.data.uv_layers.new()if not o.data.uv_layers else o.data.uv_layers[0];[setattr(u.data[q],'uv',c)for q,c in enumerate(((0,0),(1,0),(1,1),(0,1)))];box((0,0,z+.072),(.13,.45,.138),wWHT2,.004)
    return wgrp(f,l,(0,0,rz),None,s)
wWHT2=mat('#e6e2d4',.7)
def wImage_notes(h):
    from PIL import Image as I_,ImageDraw as D_
    p='/tmp/note_%s.png'%h[1:];a=I_.new('RGB',(400,176),h);d=D_.Draw(a);l=tuple(min(255,int(int(h[i:i+2],16)*1.35))for i in(1,3,5));k=tuple(int(int(h[i:i+2],16)*.55)for i in(1,3,5));d.rectangle((10,10,390,166),outline=k,width=3);d.rectangle((18,18,382,158),outline=l,width=2);[d.ellipse((150+i*4,38+i*4,250-i*4,138-i*4),outline=k if i%2 else l,width=2)for i in range(10)];[d.text((x,y),'100',fill=k,font_size=34)for x,y in((28,24),(310,118))];[d.line((40,80+i*6,130,80+i*6),fill=k)for i in range(6)];[d.line((270,40+i*6,360,40+i*6),fill=k)for i in range(6)];a.save(p);return bpy.data.images.load(p)
def wscreen(w,h,draw,l,rot,name,g=3.):
    from PIL import Image as I_,ImageDraw as D_
    p=f'/tmp/scr_{name}.png';a=I_.new('RGB',(800,int(800*h/w)),(2,6,8));draw(a,D_.Draw(a));a.save(p);m=bpy.data.materials.new('s');m.use_nodes=True;N=m.node_tree.nodes;t=N.new('ShaderNodeTexImage');t.image=bpy.data.images.load(p);b=P(m);b.inputs['Base Color'].default_value=(0,0,0,1);b.inputs['Roughness'].default_value=.15;m.node_tree.links.new(t.outputs[0],b.inputs['Emission Color']);b.inputs['Emission Strength'].default_value=g
    me=bpy.data.meshes.new('s');me.from_pydata([(-w/2,0,-h/2),(w/2,0,-h/2),(w/2,0,h/2),(-w/2,0,h/2)],[],[(0,1,2,3)]);u=me.uv_layers.new();[setattr(u.data[i],'uv',c)for i,c in enumerate(((0,0),(1,0),(1,1),(0,1)))];o=bpy.data.objects.new('s',me);S.collection.objects.link(o);me.materials.append(m);o.location=l;o.rotation_euler=rot;return o
def wwrenchR(L,m):
    w=L*.085
    def head(s,r):
        pts=[];y=s*L*.5
        for i in range(29):a=-pi/2*s+(-2.45+4.9*i/28)+pi*s*0;pts.append((r*cos(a+pi*s*0),y-s*0+r*sin(a)))
        return pts
    box((0,0,0),(w,L*.80,.10*L*.45),m,.02)
    for s in(-1,1):
        r=L*.115;ang=s*.26;n=40;out=[];jaw=r*.52
        for i in range(n+1):a=.62+(2*pi-1.24)*i/n;out.append((r*sin(a)*1.0,r*cos(a)))
        inn=[(-jaw,r*.72),(-jaw,-r*.18),(-jaw*.55,-r*.42),(jaw*.55,-r*.42),(jaw,-r*.18),(jaw,r*.72)];P_=out+inn;o=prism(P_,-.035*L,.035*L,m,.012);o.rotation_euler=(0,0,ang if s>0 else pi+ang*-1);o.location=(0,s*L*.47,0)
def wbolthex(l,r,m,h=.5):
    def f():cyl((0,0,r*.3),r,r*.62,m,(0,0,0),.03,n=6);cyl((0,0,-h/2),r*.55,h,m)
    return wgrp(f,l,(0,0,random.random()),None)
