# the picture of every power as a photograph: what really flies, drives or falls, in a real landscape (Poly Haven, CC0), with fire and smoke from the simulation. python3 pwicon.py OUTDIR [names]
import sys,os,json
ARGS=sys.argv[1:];NM=ARGS[1];from pwscenes import NAT
nat0,kk=NAT[NM]
sys.argv=['photo.py','/tmp/x.jpg',nat0,'mauler','320','320','40',json.dumps(kk)]
src=open('photo.py').read();exec(src[:src.index("d=K.get('d',9.5);ang=")])
import numpy as np
from mathutils import Euler
Q=int(os.environ.get('Q','320'));SP=int(os.environ.get('SP','48'))
HC=K.get('h',1.55);AIMP=Vector(K.get('aim',(0,10,1.6)));LENS=K.get('lens',50);CAM=Vector((0,0,HC))
T_=(AIMP-CAM).normalized();RT=T_.cross(Vector((0,0,1))).normalized();UP=RT.cross(T_)
def wat(u,v,d):return CAM+(T_+RT*u*.36*50/LENS+UP*v*.36*50/LENS)*d   # u,v from -1 to 1 over the picture, d metres away
def wgrp(fn,loc,rot=(0,0,0),size=None,s=1,front=None):
    """builds something, turns it (pitch, roll, yaw; wnose along -Y) and brings its largest side to size"""
    a=set(S.objects);fn();bpy.context.view_layer.update();new=[o for o in S.objects if o not in a];e=bpy.data.objects.new('e',None);S.collection.objects.link(e);top=[o for o in new if o.parent is None or o.parent not in new]
    lo=Vector((1e9,)*3);hi=-lo
    for o in new:
        if o.type in('MESH','CURVE')and not o.hide_render:
            for c in o.bound_box:
                w=o.matrix_world@Vector(c);lo=Vector(map(min,lo,w));hi=Vector(map(max,hi,w))
    ext=max(hi-lo)if new else 1;k=(size/ext if size else 1)*s;ce=(lo+hi)/2
    for o in top:o.parent=e;o.matrix_parent_inverse=Matrix.Translation(-ce)if size and not front else Matrix.Identity(4)
    R=Matrix.Rotation(rot[2],4,'Z')@Matrix.Rotation(rot[0],4,'X')@Matrix.Rotation(rot[1],4,'Y');e.matrix_world=Matrix.Translation(loc)@R@Matrix.Scale(k,4);bpy.context.view_layer.update();e['k']=k;return e
def wmdl(n,loc,rot=(0,0,0),size=None,s=1,stand=False,bolts=False):
    def f():
        fn,p,sc_=M[n];a=set(S.objects);random.seed(7);TP.clear();fn(p);bpy.context.view_layer.update();swap([o for o in S.objects if o not in a])
        if n=='falcon'or n.startswith('jet_'):
            # the wheels are up in flight
            new=[o for o in S.objects if o not in a and o.type=='MESH'];B={o:[o.matrix_world@Vector(c)for c in o.bound_box]for o in new};lo=min(c.z for v in B.values()for c in v);H_=max(c.z for v in B.values()for c in v)-lo
            for o,v in B.items():
                zs=[c.z for c in v];big=max(max(c.x for c in v)-min(c.x for c in v),max(c.y for c in v)-min(c.y for c in v))
                if min(zs)<lo+.16*H_ and big<1.3 and max(zs)<lo+.5*H_:bpy.data.objects.remove(o,do_unlink=True)
        if bolts:fittings([o for o in S.objects if o not in a])
    return wgrp(f,loc,rot,size,s,stand)
wRAW={}
def wfilm(f,k):
    if f not in wRAW:wRAW[f]=np.memmap(f'/home/claude/fx/{f}.raw','f4','r',shape=(64,256,256,4))
    return np.array(wRAW[f][k])
wIMG={}
GND=[0]
def wpuff(f,k,loc,r,rot=0,gain=1,al=1,flip=False,tint=None,stretch=1):
    """one picture of a simulated cloud, facing the camera"""
    key=(f,k);loc=Vector(loc)
    if GND[0]and loc.z<r*.84*stretch:loc.z=r*.84*stretch
    if f in'ab'and not tint:tint=(1,.60,.20)
    if key not in wIMG:
        a=wfilm(f,k).copy();i=bpy.data.images.new(f'{f}{k}',256,256,alpha=True,float_buffer=True);i.colorspace_settings.name='Linear Rec.709';i.alpha_mode='CHANNEL_PACKED';i.pixels.foreach_set(a[::-1].ravel());i.update();wIMG[key]=i
    m=bpy.data.materials.new('f');m.use_nodes=True;N=m.node_tree.nodes;L=m.node_tree.links;N.clear();t=N.new('ShaderNodeTexImage');t.image=wIMG[key];t.extension='CLIP';e=N.new('ShaderNodeEmission');e.inputs[1].default_value=gain
    if tint:x=N.new('ShaderNodeMixRGB');x.blend_type='MULTIPLY';x.inputs[0].default_value=1;x.inputs[2].default_value=(*tint,1);L.new(t.outputs[0],x.inputs[1]);L.new(x.outputs[0],e.inputs[0])
    else:L.new(t.outputs[0],e.inputs[0])
    tr=N.new('ShaderNodeBsdfTransparent');mx=N.new('ShaderNodeMixShader');mu=N.new('ShaderNodeMath');mu.operation='MULTIPLY';mu.inputs[1].default_value=al;L.new(t.outputs[1],mu.inputs[0]);L.new(mu.outputs[0],mx.inputs[0]);L.new(tr.outputs[0],mx.inputs[1]);L.new(e.outputs[0],mx.inputs[2]);o=N.new('ShaderNodeOutputMaterial');L.new(mx.outputs[0],o.inputs[0])
    me=bpy.data.meshes.new('q');me.from_pydata([(-1,-1,0),(1,-1,0),(1,1,0),(-1,1,0)],[],[(0,1,2,3)]);u=me.uv_layers.new();[setattr(u.data[i],'uv',c)for i,c in enumerate(((0,0),(1,0),(1,1),(0,1)))];o=bpy.data.objects.new('q',me);S.collection.objects.link(o);me.materials.append(m)
    X=(RT*cos(rot)+UP*sin(rot))*r*(-1 if flip else 1);Y=(UP*cos(rot)-RT*sin(rot))*r*stretch;n=-T_;o.matrix_world=Matrix(((X.x,Y.x,n.x,loc[0]),(X.y,Y.y,n.y,loc[1]),(X.z,Y.z,n.z,loc[2]),(0,0,0,1)));o.visible_shadow=False;o.visible_diffuse=False;return o
def wlight(loc,e,r=.5,c=(1,.55,.22)):l=bpy.data.lights.new('p','POINT');l.energy=e;l.color=c;l.shadow_soft_size=r;o=bpy.data.objects.new('p',l);S.collection.objects.link(o);o.location=loc
def wblast(loc,r,k=6,f='a',smoke=True,g=1.25,e=1):
    loc=Vector(loc)
    if smoke:
        for i in range(3):wpuff('b'if i%2 else'a',26+i*5,loc+T_*(.6+.3*i)+UP*r*(.55+.38*i)+RT*r*(-.2+.22*i),r*(1.1+.12*i),i*1.7,1.5,.92)
    wpuff(f,k,loc+UP*r*.12,r*1.55,0,g);wlight(loc-T_*r*.7+UP*r*.3,r*r*420*e,r*.5)
def wearth(loc,r,k=10,tint=(1,1,1)):wpuff('c',k,loc,r*1.9,0,1.3,1,tint=tint)
def wflame(a,b,r,g=1):
    """the burning end of a wrocket, from a to b"""
    a,b=Vector(a),Vector(b);d=(b-a);L_=d.length
    for i in range(9):t=i/8;w=r*(1-.72*t)*(1.15 if i==1 else 1);p=a+d*t;wpuff('a',3,p,w*1.9,i*1.3,g*(3.4-2.4*t),.95*(1-t*.55),tint=(1,.74-.34*t,.34-.28*t))
def wtrail(P,r0,r1,n=26,al=.95,g=1.15,k0=10,k1=46,tint=None):
    """white smoke along the points P"""
    P=[Vector(p)for p in P];R=random.Random(int(r0*997)+n)
    for i in range(n):
        t=(i+.5)/n;q=t*(len(P)-1);j=min(int(q),len(P)-2);f=q-j;p=P[j].lerp(P[j+1],f);r=r0+(r1-r0)*t**.75;wpuff('d',int(k0+(k1-k0)*t),p+RT*R.gauss(0,r*.18)+UP*R.gauss(0,r*.18)+T_*.02*i,r*1.75,R.random()*6.28,g,al*(1-.45*t),R.random()<.5,tint)
def wmetal(h,r=.45,m=.0,tex='green_metal_rust',dust=.35):return steel(h,'paint' if m<.5 else'steel',r,m,tex,1.1,dust=dust)
def wground(c='#a98a62'):
    GND[0]=1
    bpy.ops.mesh.primitive_plane_add(size=400);g=bpy.context.object;g.is_shadow_catcher=True;return g
def wreal_ground(tex,sc,bump=.05,size=400,loc=(0,10,0)):
    """earth with its own stones, for what is seen from close by or from above"""
    bpy.ops.mesh.primitive_plane_add(size=size,location=loc);g=bpy.context.object;m=bpy.data.materials.new('g');m.use_nodes=True;N=m.node_tree.nodes;L=m.node_tree.links;b=P(m);b.inputs['Roughness'].default_value=.96;t=N.new('ShaderNodeTexImage');T='/home/claude/tex/';t.image=bpy.data.images.load(T+tex[0]);c=N.new('ShaderNodeTexCoord');q=N.new('ShaderNodeMapping');q.inputs['Scale'].default_value=(sc*size/60,)*3;L.new(c.outputs['UV'],q.inputs[0]);L.new(q.outputs[0],t.inputs[0]);L.new(t.outputs[0],b.inputs['Base Color'])
    if len(tex)>1:n=N.new('ShaderNodeTexImage');n.image=bpy.data.images.load(T+tex[1]);n.image.colorspace_settings.name='Non-Color';L.new(q.outputs[0],n.inputs[0]);nm=N.new('ShaderNodeNormalMap');nm.inputs[0].default_value=1.3;L.new(n.outputs[0],nm.inputs[1]);L.new(nm.outputs[0],b.inputs['Normal'])
    g.data.materials.append(m);return g
def wlat(pts,m,n=48,flip=True):
    """turned round the Y axis: (radius, y)"""
    lathe([(r,y)for r,y in pts],m,(0,0,0),(-pi/2,0,0),n)
def wfin(a,b,c,d_,m,t=.02):
    """flat plate by its four corners"""
    a,b,c,d_=map(Vector,(a,b,c,d_));n=(b-a).cross(d_-a).normalized()*t/2;mesh([a-n,b-n,c-n,d_-n,a+n,b+n,c+n,d_+n],[(0,1,2,3),(7,6,5,4),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)],m,.004)
exec(open('pwparts.py').read());import pwscenes;exec(open('pwscenes.py').read().split('#SCENES')[1],globals())
SC[NM]()
# the world and the camera
w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;L=w.node_tree.links;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load(f'/home/claude/hdri/{land}.hdr');mp=N.new('ShaderNodeMapping');tc=N.new('ShaderNodeTexCoord');mp.inputs['Rotation'].default_value=(0,0,rot*2*pi);L.new(tc.outputs['Generated'],mp.inputs[0]);L.new(mp.outputs[0],t.inputs[0]);bgc=t.outputs[0]
if K.get('tint'):x=N.new('ShaderNodeMixRGB');x.blend_type='MULTIPLY';x.inputs[0].default_value=1;x.inputs[2].default_value=(*K['tint'],1);L.new(bgc,x.inputs[1]);bgc=x.outputs[0]
L.new(bgc,N['Background'].inputs[0]);N['Background'].inputs[1].default_value=K.get('sky',.55);w.cycles.sampling_method='MANUAL';w.cycles.sample_map_resolution=2048
if K.get('sun'):l=bpy.data.lights.new('s','SUN');l.energy=K['sun'];l.angle=.02;l.color=K.get('sunc',(1,.93,.82));o=bpy.data.objects.new('s',l);S.collection.objects.link(o);o.rotation_euler=(-Vector(K.get('sund',(-.5,-.65,.75)))).to_track_quat('-Z','Y').to_euler()
c=bpy.data.cameras.new('c');c.lens=LENS;c.clip_end=3000;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);o.location=CAM;o.rotation_euler=T_.to_track_quat('-Z','Y').to_euler();S.camera=o
S.render.engine='CYCLES';S.cycles.samples=SP;S.cycles.use_denoising=True;S.cycles.max_bounces=6;S.cycles.transparent_max_bounces=64;S.render.resolution_x=S.render.resolution_y=Q;S.render.threads_mode='FIXED';S.render.threads=int(os.environ.get('TH','1'));S.render.image_settings.file_format='PNG';S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.view_settings.exposure=K.get('ev',0)
S.render.filepath=f'{ARGS[0]}/{NM}.png';bpy.ops.render.render(write_still=True);
if NM=='precision':
    from PIL import Image as I_,ImageDraw as D_
    f=S.render.filepath;a=I_.open(f).convert('RGB').resize((Q*3,)*2,I_.LANCZOS);d=D_.Draw(a);q=Q*3;c=(int(q*.47),int(q*.47));w=(255,70,45);r=int(q*.30);e=int(q*.10);t=max(3,q//70)
    for sx in(-1,1):
        for sy in(-1,1):x,y=c[0]+sx*r,c[1]+sy*r;d.line((x,y,x-sx*e,y),fill=w,width=t);d.line((x,y,x,y-sy*e),fill=w,width=t)
    for dx,dy in((1,0),(-1,0),(0,1),(0,-1)):d.line((c[0]+dx*r*.45,c[1]+dy*r*.45,c[0]+dx*r*1.25,c[1]+dy*r*1.25),fill=w,width=t)
    a.resize((Q,Q),I_.LANCZOS).save(f)
print('ok',NM,flush=True)
