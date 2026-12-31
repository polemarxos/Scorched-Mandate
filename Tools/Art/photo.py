# photographs that never were: the detailed models in a real landscape (Poly Haven, CC0), seen from the height of the camera that took it
import sys,json
AA=sys.argv[:];sys.argv=['h'];exec(open('heroes.py').read().split("if __name__=='__main__':")[0]);exec(open('real.py').read())
def cyl(l,r,d,m,rot=(0,0,0),bev=.02,r2=None,n=96):
    n=n if n<=8 else 20 if r<.06 else 40 if r<.3 else 64;bpy.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r if r2 is None else r2,depth=d,location=l,rotation=rot);o=bpy.context.object;o.data.materials.append(m)
    for f in o.data.polygons:f.use_smooth=len(f.vertices)==4
    if bev and r>.1:b=o.modifiers.new('b','BEVEL');b.width=min(bev,.03);b.segments=2;b.limit_method='ANGLE';b.angle_limit=.6
    return o
out,nat,key,W,H,SMP=AA[1],AA[2],AA[3],int(AA[4]),int(AA[5]),int(AA[6]);K=json.loads(AA[7])if len(AA)>7 else{}
# landscape, turn of it, colours: main, second, dark; kind of pattern
SET={'us':('goegap',.18,('#a8916a','#8d7650','#5b4c36'),0),'cn':('autumn_hilly_field',.12,('#5d6847','#8a7f55','#2d3327'),1),'ru':('pisztyk',.25,('#4f5a3d','#6b5d42','#22261d'),1),'tr':('drakensberg_solitary_mountain',.15,('#6a6f50','#7d6a4a','#33372a'),1),'gr':('fouriesburg_mountain_midday',.3,('#55603f','#6e5b3d','#26291f'),1),'ir':('dry_cracked_lake',.1,('#a58d62','#7b6a45','#4e4431'),1),'il':('quarry_03',.35,('#8b8567','#7b7558','#4d4a3a'),0)}
land,rot,COL,pat=SET[nat];rot=K.get('rot',rot);COL=K.get('col',COL);pat=K.get('pat',pat);land=K.get('land',land);DUST={'ru':'#6d5b45','cn':'#7a6748','gr':'#94785a','tr':'#8f7655','us':'#b8935f','ir':'#a98a62','il':'#cfc5ab'}[nat]
def steel(h,kind='paint',rough=.62,metal=0,tex='green_metal_rust',sc=1.1,camo=None,dust=1.):
    m=bpy.data.materials.new('q');m.use_nodes=True;N=m.node_tree.nodes;L=m.node_tree.links;b=P(m);new=N.new
    def val(t,**k):n=new(t);[setattr(n,a,v)for a,v in k.items()];return n
    def mth(op,a,c=None,cl=False):
        n=val('ShaderNodeMath',operation=op,use_clamp=cl)
        for i,x in enumerate((a,c)):
            if x is None:continue
            if isinstance(x,(int,float)):n.inputs[i].default_value=x
            else:L.new(x,n.inputs[i])
        return n.outputs[0]
    def mr(x,a,c,d=0,e=1):n=val('ShaderNodeMapRange',interpolation_type='SMOOTHSTEP');L.new(x,n.inputs[0]);[n.inputs[i].default_value.__class__ and setattr(n.inputs[i],'default_value',v)for i,v in((1,a),(2,c),(3,d),(4,e))];return n.outputs[0]
    def mixc(f,a,c,bl='MIX'):
        n=val('ShaderNodeMixRGB',blend_type=bl)
        if isinstance(f,(int,float)):n.inputs[0].default_value=f
        else:L.new(f,n.inputs[0])
        for i,x in((1,a),(2,c)):
            if isinstance(x,(tuple,list)):n.inputs[i].default_value=x
            else:L.new(x,n.inputs[i])
        return n.outputs[0]
    g=new('ShaderNodeNewGeometry');tc=new('ShaderNodeTexCoord');pos=tc.outputs['Object'];wp=g.outputs['Position']
    def noi(scale,det=6,ro=.6,off=0,st=None):
        n=new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=scale;n.inputs['Detail'].default_value=det;n.inputs['Roughness'].default_value=ro;q=new('ShaderNodeMapping');q.inputs['Location'].default_value=(off,off*1.7,off*.6)
        if st:q.inputs['Scale'].default_value=st
        L.new(wp,q.inputs[0]);L.new(q.outputs[0],n.inputs['Vector']);return n.outputs[0]
    col=lin(h)
    if camo:
        for i,c in enumerate(camo):e=mr(noi(.62+.25*i,2.5,.55,7.3*i+3),.525,.54);col=mixc(e,col,lin(c))
    # a photograph of worn painted metal gives the small unevenness
    t=new('ShaderNodeTexImage');t.image=bpy.data.images.load(TX+tex+'_c.jpg',check_existing=True);t.projection='BOX';t.projection_blend=.25;mp=new('ShaderNodeMapping');mp.inputs['Scale'].default_value=(sc,)*3;L.new(wp,mp.inputs[0]);L.new(mp.outputs[0],t.inputs[0]);bw=new('ShaderNodeRGBToBW');L.new(t.outputs[0],bw.inputs[0]);a=np.empty(t.image.size[0]*t.image.size[1]*4,'f4');t.image.pixels.foreach_get(a);mean=max(.02,float((a.reshape(-1,4)[:,:3]**2.2).mean()));k=mth('MULTIPLY',bw.outputs[0],1/mean);col=mixc(.42 if kind=='paint' else .75,col,k,'MULTIPLY')
    col=mixc(mr(noi(2.2,8,.7,11),.35,.75,0,.30),col,(.55,.52,.47,1),'MULTIPLY') # faded and dirty places
    bv=new('ShaderNodeBevel');bv.samples=6;bv.inputs[0].default_value=.012 if kind!='cloth' else .02
    # edges: where the rounded normal leaves the real one
    d=val('ShaderNodeVectorMath',operation='DOT_PRODUCT');L.new(bv.outputs[0],d.inputs[0]);L.new(g.outputs['True Normal'],d.inputs[1]);ed=mr(d.outputs['Value'],.985,.80);wear=mth('MULTIPLY',ed,mr(noi(9,8,.75,5),.46,.62));sp=mr(noi(26,6,.7,9),.715,.75,0,.8);ro=rough;me=metal
    if kind=='paint':wear=mth('MAXIMUM',wear,mth('MULTIPLY',sp,mr(noi(1.4,3,.5,2),.5,.62)));col=mixc(wear,col,mixc(noi(40,3),lin('#3b3733'),lin('#6d5748')));me=mth('MULTIPLY',wear,.55)
    # rain has drawn streaks down the sides
    sx=new('ShaderNodeSeparateXYZ');L.new(g.outputs['True Normal'],sx.inputs[0]);nz=sx.outputs[2];side=mth('SUBTRACT',1,mth('ABSOLUTE',nz));stk=mth('MULTIPLY',mr(noi(5,5,.6,4,(1,1,.09)),.55,.75,0,.55),side);col=mixc(stk,col,lin('#4a3c2c'),'MIX')
    # dust from below and on everything flat, dirt in the corners
    sz=new('ShaderNodeSeparateXYZ');L.new(wp,sz.inputs[0]);low=mr(mth('ADD',sz.outputs[2],mth('MULTIPLY',noi(1.7,6,.65,1),1.5)),.75,1.75,1,0);flat=mr(nz,.55,.98,0,.5);ao=new('ShaderNodeAmbientOcclusion');ao.samples=6;ao.inputs['Distance'].default_value=.16;cav=mr(ao.outputs['AO'],.35,.95,.55,0);du=mth('MULTIPLY',mth('MAXIMUM',mth('MULTIPLY',low,.92),mth('MAXIMUM',mth('MULTIPLY',flat,mr(noi(3.1,7,.7,6),.36,.68,.05,1)),mth('MULTIPLY',cav,.8))),dust,True);dc=mixc(noi(14,8,.8,8),tuple(x*.72 for x in lin(DUST)[:3])+(1,),lin(DUST));col=mixc(du,col,dc);r2=mth('ADD',rough,mth('MULTIPLY',du,.34));r2=mth('ADD',r2,mth('MULTIPLY',mth('SUBTRACT',k,1),.10));L.new(mth('MINIMUM',r2,.98),b.inputs['Roughness'])
    if not isinstance(me,(int,float)):L.new(mth('MULTIPLY',me,mth('SUBTRACT',1,du)),b.inputs['Metallic'])
    else:b.inputs['Metallic'].default_value=me
    bu=new('ShaderNodeBump');bu.inputs['Strength'].default_value=.35;bu.inputs['Distance'].default_value=.006;L.new(mth('ADD',mth('MULTIPLY',k,.5),mth('MULTIPLY',du,noi(60,5,.8,3))),bu.inputs['Height']);L.new(bv.outputs[0],bu.inputs['Normal']);L.new(bu.outputs[0],b.inputs['Normal']);L.new(col,b.inputs['Base Color']);return m
def glass():
    m=mat('#0b1416',.06,0);b=P(m);b.inputs['Coat Weight'].default_value=1;b.inputs['Base Color'].default_value=(.012,.02,.022,1);return m
army=steel(COL[0],camo=(COL[1],COL[2])if pat else None);second=steel(COL[1]if not pat else COL[0],camo=(COL[2],)if pat else None);rub=steel('#1d1c1b','rubber',.85,0,'rubberized_track',2.5,dust=.72);stl=steel('#4a4641','steel',.42,.85,'metal_plate_02',1.6);clo=steel('#6b6347','cloth',.95,0,'denim_fabric',5);gls=glass();dk=mat('#070707',.9);tim=steel('#7a6243','wood',.85,0,'wood_planks_grey',.8)
def swap(objs):
    for o in objs:
        if o.type not in('MESH','CURVE'):continue
        for q in o.material_slots:
            if not q.material:continue
            n=q.material.name;pr=PR.get(n,{});ty=MT.get(n,10);u=I if n in(I.a.name,I.b.name,I.acc.name)else None;h=pr.get('h','#444444');c=lin(h)
            if pr.get('em'):q.material=mat('#c8a070',.2,0,0)if 0 else gls;continue
            if n in(I.a.name,RP.army.name):q.material=army
            elif n in(I.b.name,):q.material=second
            elif n==I.acc.name:q.material=army
            elif n in(I.gl.name,)or ty==8:q.material=gls
            elif ty==2:q.material=rub
            elif ty==1:q.material=stl
            elif ty==5:q.material=clo
            elif ty==7:q.material=tim
            elif max(c[:3])<.012:q.material=dk
            elif max(c[:3])<.05:q.material=rub
            else:q.material=second
def place_model(name,x,y,rz,s=None):
    a=set(S.objects);random.seed(7);TP.clear();fn,p,sc_=M[name];fn(p);bpy.context.view_layer.update();new=[o for o in S.objects if o not in a];swap(new);e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in new:
        if o.parent is None:o.parent=e
        if o.type=='MESH':
            for f in o.data.polygons:f.use_smooth=f.use_smooth
    e.scale=(s or 1,)*3;e.rotation_euler=(0,0,rz);e.location=(x,y,K.get('z',0));return e
def fittings(objs):
    B=[];dg=bpy.context.evaluated_depsgraph_get();R=random.Random(11);bm_=bpy.data.meshes.new('bolt');import bmesh;b=bmesh.new();bmesh.ops.create_cone(b,cap_ends=True,segments=6,radius1=.0125,radius2=.010,depth=.012);b.to_mesh(bm_);b.free();bm_.materials.append(army);wl=bpy.data.meshes.new('weld');b=bmesh.new();bmesh.ops.create_cube(b,size=1);b.to_mesh(wl);b.free();wl.materials.append(army)
    def put(me,M4,s=(1,1,1)):o=bpy.data.objects.new('x',me);S.collection.objects.link(o);o.matrix_world=M4@Matrix.Diagonal((*s,1));B.append(o)
    for o in objs:
        if o.type!='MESH'or not o.material_slots or o.material_slots[0].material!=army or len(o.data.polygons)>40:continue
        mw=o.matrix_world
        for f in o.data.polygons:
            v=[mw@o.data.vertices[i].co for i in f.vertices]
            if len(v)<4 or f.area<.09:continue
            n=(v[1]-v[0]).cross(v[2]-v[1])
            if n.length<1e-6:continue
            n.normalize();c=sum(v,Vector())/len(v)
            if n.z<-.3:continue
            for i in range(len(v)):
                a,b2=v[i],v[(i+1)%len(v)];e=b2-a;l=e.length
                if l<.32:continue
                e/=l;inn=n.cross(e);k=int(l/.24)
                if inn.dot(c-a)<0:inn=-inn
                if R.random()<.30:continue
                for j in range(k):
                    q=a+e*((j+.5)*l/k)+inn*.045
                    put(bm_,Matrix.Translation(q+n*.006)@n.to_track_quat('Z','Y').to_matrix().to_4x4())
            if n.z>.8 and f.area>.5:
                for _ in range(min(6,int(f.area*2.2))): # small lids, brackets and lashing points on the roof
                    w_=[R.random()for _ in v];t_=sum(w_);q=sum((x*(y/t_)for x,y in zip(v,w_)),Vector());q=q.lerp(c,.25);s_=R.choice(((.16,.12,.03),(.09,.09,.04),(.22,.05,.025),(.05,.05,.06)));put(wl,Matrix.Translation(q+n*s_[2]*.5)@n.to_track_quat('Z','Y').to_matrix().to_4x4()@Matrix.Rotation(R.choice((0,1.57)),4,'Z'),s_)
    return B
_pm=place_model
def place_model(*a,**k):
    b=set(S.objects);e=_pm(*a,**k);bpy.context.view_layer.update();new=[o for o in S.objects if o not in b];B=fittings(new);w=e.matrix_world.copy()
    return e
d=K.get('d',9.5);ang=K.get('a',.62);_e=place_model(key,K.get('x',0),d,ang,K.get('s',1))
if K.get('load'):exec(open('photo_load.py').read());load(_e)
bpy.context.view_layer.update()
if K.get('men'):exec(open('photo_men.py').read())
# the ground only catches shadows, some loose earth in front of the wheels
hcam=K.get('h',1.55);bpy.ops.mesh.primitive_plane_add(size=400);gp=bpy.context.object;gp.is_shadow_catcher=True;R_=random.Random(3);em=mat(DUST,.98)
for i in range(0 if K.get('z')else K.get('dirt',260)):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=1);o=bpy.context.object;s=R_.uniform(.012,.05)*(2 if R_.random()<.08 else 1);o.scale=(s*R_.uniform(.7,1.4),s*R_.uniform(.7,1.4),s*.7)
    side=R_.choice((-1,1));u=R_.uniform(-4.2,4.2);v=side*1.55+R_.gauss(0,.42);o.location=(K.get('x',0)+v*cos(ang)-u*sin(ang),d+v*sin(ang)+u*cos(ang),s*.3);o.rotation_euler=(R_.random()*6,)*3;o.data.materials.append(em)
w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;L=w.node_tree.links;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load(f'/home/claude/hdri/{land}.hdr');mp=N.new('ShaderNodeMapping');tc=N.new('ShaderNodeTexCoord');mp.inputs['Rotation'].default_value=(0,0,rot*2*pi);L.new(tc.outputs['Generated'],mp.inputs[0]);L.new(mp.outputs[0],t.inputs[0]);L.new(t.outputs[0],N['Background'].inputs[0]);w.cycles.sampling_method='MANUAL';w.cycles.sample_map_resolution=2048
c=bpy.data.cameras.new('c');c.lens=K.get('lens',48);o=bpy.data.objects.new('c',c);S.collection.objects.link(o);o.location=(0,0,hcam);tg=Vector((K.get('tx',0),d,K.get('tz',1.35)));o.rotation_euler=(tg-o.location).to_track_quat('-Z','Y').to_euler();S.camera=o
S.render.engine='CYCLES';S.cycles.use_denoising=True;S.cycles.max_bounces=5;S.render.resolution_x=W;S.render.resolution_y=H;S.render.threads_mode='FIXED';S.render.threads=2;S.render.image_settings.file_format='OPEN_EXR';S.render.image_settings.color_depth='32'
def rend(f,smp,tr):S.cycles.samples=smp;S.render.film_transparent=tr;S.render.filepath=f;bpy.ops.render.render(write_still=True);i=bpy.data.images.load(f);a=np.empty(W*H*4,'f4');i.pixels.foreach_get(a);return a.reshape(H,W,4)
fg=rend(f'/tmp/ph_{nat}_a.exr',SMP,True)
for q in list(S.objects):
    if q.type in('MESH','CURVE'):q.hide_render=True
bg=rend(f'/tmp/ph_{nat}_b.exr',4,False)[:,:,:3]
# the landscape: sharp where the vehicle stands, softer further away, as with a real lens
from scipy.ndimage import gaussian_filter
f=.5*W/math.tan(c.angle_x/2)if W>=H else .5*H/math.tan(c.angle_y/2);pit=math.asin((hcam-tg.z)/(tg-o.location).length);yy=(np.arange(H)+.5-H/2)/f;el=np.arctan(yy)-pit;dist=np.where(el<-.004,hcam/np.tan(np.maximum(.004,-el)),400);blur=np.abs(1/dist-1/d)*d*W*K.get('soft',.0032);Ls=[bg]+[np.stack([gaussian_filter(bg[:,:,i],s)for i in range(3)],2)for s in(1,2,4)];bl=np.zeros_like(bg)
for y in range(H):
    b_=min(3.99,max(0,math.log2(max(blur[y],.25))+1));i=int(b_);u=b_-i;A_=Ls[min(i,3)][y];B_=Ls[min(i+1,3)][y];bl[y]=A_*(1-u)+B_*u
im=fg[:,:,:3]*K.get('gain',.33)+bl*(1-fg[:,:,3:4]);im*=K.get('ev',1.)
r=bpy.data.images.new('r',W,H,float_buffer=True);r.pixels.foreach_set(np.concatenate([im,np.ones((H,W,1))],2).astype('f4').ravel());S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.render.image_settings.file_format='JPEG';S.render.image_settings.quality=95;S.render.film_transparent=False;r.save_render(out,scene=S)
print('exposure',float(np.median(im)))
