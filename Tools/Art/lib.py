import bpy,math,random
from math import pi,sin,cos
from mathutils import Vector,noise
bpy.ops.wm.read_factory_settings(use_empty=True);S=bpy.context.scene
random.seed(4)
def lin(h):
    r=[int(h[i:i+2],16)/255 for i in(1,3,5)];return[*(c/12.92 if c<=.04045 else((c+.055)/1.055)**2.4 for c in r),1]
def P(m):return next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
PR={}
def mat(*a,**k):
    m=mat0(*a,**k);d=dict(zip(['h','rough','metal','em','h2'],a));d.update(k);PR[m.name]=d;return m
def mat0(h,rough=.5,metal=0,em=0,h2=None,scale=3,bump=.0,lo=.42,hi=.62):
    m=bpy.data.materials.new('m');m.use_nodes=True;b=P(m);N=m.node_tree.nodes;L=m.node_tree.links
    b.inputs['Base Color'].default_value=lin(h);b.inputs['Roughness'].default_value=rough;b.inputs['Metallic'].default_value=metal
    if em:b.inputs['Emission Color'].default_value=lin(h);b.inputs['Emission Strength'].default_value=em
    if h2 or bump:
        tc=N.new('ShaderNodeTexCoord');n=N.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=scale;n.inputs['Detail'].default_value=10;n.inputs['Roughness'].default_value=.65
        g=N.new('ShaderNodeNewGeometry');L.new(g.outputs['Position'],n.inputs['Vector'])
        if h2:
            r=N.new('ShaderNodeValToRGB');r.color_ramp.elements[0].color=lin(h);r.color_ramp.elements[1].color=lin(h2);r.color_ramp.elements[0].position=lo;r.color_ramp.elements[1].position=hi
            L.new(n.outputs[0],r.inputs[0]);L.new(r.outputs[0],b.inputs['Base Color'])
        if bump:
            n2=N.new('ShaderNodeTexNoise');n2.inputs['Scale'].default_value=scale*4;n2.inputs['Detail'].default_value=8;L.new(g.outputs['Position'],n2.inputs['Vector'])
            u=N.new('ShaderNodeBump');u.inputs['Strength'].default_value=bump;u.inputs['Distance'].default_value=.05;L.new(n2.outputs[0],u.inputs['Height']);L.new(u.outputs[0],b.inputs['Normal'])
    return m
def fin(o,m,bev=0,smooth=False):
    o.data.materials.append(m)
    if bev:
        b=o.modifiers.new('b','BEVEL');b.width=bev;b.segments=1;b.limit_method='ANGLE';b.angle_limit=.6
    if smooth:
        for f in o.data.polygons:f.use_smooth=True
        w=o.modifiers.new('w','WEIGHTED_NORMAL')
    return o
def mesh(v,f,m,bev=.02):
    me=bpy.data.meshes.new('x');me.from_pydata(v,[],f);me.update();o=bpy.data.objects.new('x',me);S.collection.objects.link(o)
    import bmesh;b=bmesh.new();b.from_mesh(me);bmesh.ops.recalc_face_normals(b,faces=b.faces);b.to_mesh(me);b.free();return fin(o,m,bev)
def box(l,s,m,bev=.02,rot=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(size=1,location=l,rotation=rot);o=bpy.context.object;o.scale=s;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True);return fin(o,m,bev)
def cyl(l,r,d,m,rot=(0,0,0),bev=.02,r2=None,n=96):
    n=min(n,12 if r<.3 else 18 if r<1.2 else 26);bev=bev if r>.3 else 0
    bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r if r2 is None else r2,depth=d,location=l,rotation=rot);return fin(bpy.context.object,m,bev,True)
def lathe(p,m,l=(0,0,0),rot=(0,0,0),n=128,close=False):
    n=min(n,28)
    v=[];f=[];k=len(p)
    for i in range(n):
        a=2*pi*i/n;v+=[(r*cos(a),r*sin(a),z)for r,z in p]
    for i in range(n):
        for j in range(k if close else k-1):
            q=(i+1)%n;j2=(j+1)%k;f.append((i*k+j,q*k+j,q*k+j2,i*k+j2))
    me=bpy.data.meshes.new('l');me.from_pydata(v,[],f);me.update();o=bpy.data.objects.new('l',me);S.collection.objects.link(o);o.location=l;o.rotation_euler=rot;o.data.materials.append(m)
    for q in me.polygons:q.use_smooth=True
    e=o.modifiers.new('e','EDGE_SPLIT');e.split_angle=.6;return o
def prism(pts,z0,z1,m,bev=.02):
    n=len(pts);return mesh([(x,y,z0)for x,y in pts]+[(x,y,z1)for x,y in pts],[tuple(range(n)),tuple(range(n,2*n))]+[(i,(i+1)%n,n+(i+1)%n,n+i)for i in range(n)],m,bev)
def puffmat(fire,dark='#2a221e',light='#8f7f70',glow=9):
    m=bpy.data.materials.new('f');m.use_nodes=True;N=m.node_tree.nodes;L=m.node_tree.links;b=P(m);b.inputs['Roughness'].default_value=1
    a=N.new('ShaderNodeAttribute');a.attribute_name='h'
    r=N.new('ShaderNodeValToRGB');e=r.color_ramp.elements;e[0].color=lin(dark);e[0].position=.35;e[1].color=lin(light);e[1].position=.8;L.new(a.outputs['Fac'],r.inputs[0]);L.new(r.outputs[0],b.inputs['Base Color'])
    if fire:
        r2=N.new('ShaderNodeValToRGB');e=r2.color_ramp.elements;t=fire
        e[0].position=0;e[0].color=lin('#ffd25a');e[1].position=t+.12;e[1].color=(0,0,0,1)
        for p,c in((t*.45,'#ff9410'),(t*.75,'#ff4300'),(t,'#8a1500')):q=e.new(p);q.color=lin(c)
        L.new(a.outputs['Fac'],r2.inputs[0]);L.new(r2.outputs[0],b.inputs['Emission Color']);b.inputs['Emission Strength'].default_value=glow*.2
    return m
def puff(l,r,m,amp=.42,sub=6):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1);o=bpy.context.object;me=o.data;at=me.attributes.new('h','FLOAT','POINT');sd=Vector([random.random()*50 for _ in range(3)])
    for i,v in enumerate(me.vertices):
        p=v.co.copy();h=0;am=1;fr=1.7
        for k in range(5):h+=am*(1-2*abs(noise.noise(p*fr+sd)));am*=.5;fr*=2.1
        h=h/1.94;at.data[i].value=max(0,min(1,.5+h*.55 if False else (h+.15)/1.05));v.co=p*(1+amp*(h-.5))
    o.scale=(r,r,r) if not isinstance(r,tuple) else r;o.location=l;me.materials.append(m)
    for f in me.polygons:f.use_smooth=True
    return o
def area(l,size,e,col=(1,1,1),to=(0,0,0)):
    d=bpy.data.lights.new('a','AREA');d.size=size;d.energy=e;d.color=col;o=bpy.data.objects.new('a',d);S.collection.objects.link(o);o.location=l;o.rotation_euler=(Vector(to)-Vector(l)).to_track_quat('-Z','Y').to_euler()
def pt(l,e,col,r=.3):
    d=bpy.data.lights.new('p','POINT');d.energy=e;d.color=col;d.shadow_soft_size=r;o=bpy.data.objects.new('p',d);S.collection.objects.link(o);o.location=l
def sky(bot,top,st=1,z0=-.05,z1=.5):
    w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;L=w.node_tree.links;t=N.new('ShaderNodeTexCoord');s=N.new('ShaderNodeSeparateXYZ');r=N.new('ShaderNodeValToRGB');mr=N.new('ShaderNodeMapRange')
    mr.inputs[1].default_value=z0;mr.inputs[2].default_value=z1;r.color_ramp.elements[0].color=lin(bot);r.color_ramp.elements[1].color=lin(top)
    L.new(t.outputs['Generated'],s.inputs[0]);L.new(s.outputs[2],mr.inputs[0]);L.new(mr.outputs[0],r.inputs[0]);b=N['Background'];L.new(r.outputs[0],b.inputs[0]);b.inputs[1].default_value=st
def shoot(cam,to,lens,out,res=512,smp=72):
    c=bpy.data.cameras.new('c');c.lens=lens;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);o.location=cam;o.rotation_euler=(Vector(to)-Vector(cam)).to_track_quat('-Z','Y').to_euler();S.camera=o
    S.render.engine='CYCLES';S.cycles.samples=smp;S.cycles.use_denoising=True;S.cycles.max_bounces=5;S.render.resolution_x=S.render.resolution_y=res;S.view_settings.view_transform='Filmic';S.view_settings.look='High Contrast';S.render.filepath=out;bpy.ops.render.render(write_still=True)
def ground(m,z=0):
    bpy.ops.mesh.primitive_plane_add(size=80,location=(0,0,z));bpy.context.object.data.materials.append(m)
def missile(l,m,red,dark,s=1,rot=(0,0,0)):
    e=bpy.data.objects.new('e',None);S.collection.objects.link(e);R=.42;os=[]
    body=[(0,0),(R*.8,0),(R,.12),(R,2.6)]+[(R*cos(t)**.9 if t<pi/2 else 0,2.6+1.15*sin(t))for t in[k*pi/2/24 for k in range(3,25,3)]]
    os.append(lathe(body[:4],m));os.append(lathe(body[3:],red))
    for z in(.55,2.45,1.7):os.append(cyl((0,0,z),R+.012,.09,dark,bev=.005))
    os.append(cyl((0,0,-.13),R*.55,.3,dark,r2=R*.35))
    for k in range(4):
        a=k*pi/2+pi/4;o=mesh([(R*.9,-.035,.1),(R*2.1,-.02,-.25),(R*2.1,-.02,.25),(R*.9,-.035,1.05),(R*.9,.035,.1),(R*2.1,.02,-.25),(R*2.1,.02,.25),(R*.9,.035,1.05)],[(0,1,2,3),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],red,.01);o.rotation_euler=(0,0,a);os.append(o)
    for o in os:o.parent=e
    e.location=l;e.scale=(s,)*3;e.rotation_euler=rot;return e
