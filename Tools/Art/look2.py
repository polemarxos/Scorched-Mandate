# look2.py out names... : γρήγορη εικόνα μοντέλων
import sys
A=sys.argv[:];OUT=A[1];NM=A[2:]
s=open('export2.py').read();s=s[:s.index("out={};only")];sys.argv=['x'];exec(s)
n=len(NM);C=min(n,4);X0=0;ground(mt(mat('#b59a70',.95),10));W=9.5;R=(n-1)//C+1
for i,k in enumerate(NM):
    fn,p,sc=M[k];a=set(S.objects)
    for o in a:o['z']=1
    random.seed(7)
    hid=[o for o in S.objects if o.type=='MESH' and o not in a]
    # το greeb διαβάζει όλη τη σκηνή, γι' αυτό τα παλιά φεύγουν προσωρινά
    old=[o for o in list(S.collection.objects)];[S.collection.objects.unlink(o)for o in old]
    TP.clear();fn(p);greeb(p,G[k],len(k)+3)if k in G else 0;bpy.context.view_layer.update();new=list(S.objects)
    e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    P=[o.matrix_world@Vector(c)for o in new if o.type=='MESH'for c in o.bound_box];d=max(max(q[j]for q in P)-min(q[j]for q in P)for j in(0,1,2));z=8.2/d;zz=min(q.z for q in P)
    for o in new:
        if o.parent is None:o.parent=e
    e.scale=(z,)*3;e.rotation_euler=(0,0,-.55);e.location=((i%C)*W,-(i//C)*W,-min(zz,0)*z);[S.collection.objects.link(o)for o in old]
sun(4,(1,.93,.82),(.75,.35,.5));sky('#d9c9b0','#7f9cc0',.8)
c=bpy.data.cameras.new('c');c.type='ORTHO';c.ortho_scale=C*W;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);t=Vector(((C-1)*W/2,-(R-1)*W/2,1.4));o.location=t+Vector((0,-50,52));o.rotation_euler=(t-o.location).to_track_quat('-Z','Y').to_euler();S.camera=o
S.render.engine='CYCLES';S.cycles.samples=14;S.cycles.use_denoising=True;S.cycles.max_bounces=3;S.render.resolution_x=1800;S.render.resolution_y=int(1800*(R*W*.78+1)/(C*W));S.view_settings.view_transform='AgX';S.render.filepath=OUT;bpy.ops.render.render(write_still=True)
