import sys
AA=sys.argv[:];sys.argv=['h']
exec(open('heroes.py').read().split("if __name__=='__main__':")[0]);exec(open('mbt.py').read())
def tpal(n):
    a,b,ac,cm=PA[n]
    if n=='cn':a,b,ac,cm='#66734c','#3a4431','#c89a2a',('#46563a','#8b8a5c','#2b3427')
    p=Pal2((a,a),(b,b),ac);tx='green_metal_rust';p.a=ph(a,tx,1.1,.62,.15,.25,cm,.75);p.b=ph(b,tx,1.3,.6,.2,.25);p.k=ph('#222325','rubberized_track',2.5,.85,0,.3);p.s=ph('#5d5a55','metal_plate_02',1.6,.5,.75,.2);p.acc=ph(ac,tx,1.1,.7,0,.2);return p
def sc(objs,x,y,rz,s=1):
    e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in objs:
        if o.parent is None:o.parent=e
    e.location=(x,y,0);e.rotation_euler=(0,0,rz);e.scale=(s,)*3
A=AA;NM=A[2].split(',');W,H,sm=int(A[3]),int(A[4]),int(A[5]);C=int(A[6])if len(A)>6 else len(NM);sx,sy=7.6,8.6
for i,n in enumerate(NM):
    a=set(S.objects);random.seed(5)
    if n=='old':
        p=tpal('gr');tank(p);greeb(p,G['mauler'],9)
    else:p=tpal(n);TP.clear();MBT[n](p)
    bpy.context.view_layer.update();sc([o for o in S.objects if o not in a],(i%C)*sx,-(i//C)*sy,-.62)
R=(len(NM)-1)//C+1
g=ph('#a58a63','coast_sand_01',.22,.95,0,.9);bpy.ops.mesh.primitive_plane_add(size=200);bpy.context.object.data.materials.append(g)
w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load('/home/claude/tex/sky.hdr');w.node_tree.links.new(t.outputs[0],N['Background'].inputs[0]);N['Background'].inputs[1].default_value=.6
sun(3.6,(1,.9,.76),(.95,.12,-.75),.02)
c=bpy.data.cameras.new('c');c.lens=85;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);t=Vector(((min(C,len(NM))-1)*sx/2,-(R-1)*sy/2,.7));d=float(A[7])if len(A)>7 else 26;o.location=t+Vector((0,-.80,.62)).normalized()*d;o.rotation_euler=(t-o.location).to_track_quat('-Z','Y').to_euler();S.camera=o
S.render.engine='CYCLES';S.cycles.samples=sm;S.cycles.use_denoising=True;S.cycles.max_bounces=4;S.render.resolution_x=W;S.render.resolution_y=H;S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.render.filepath=A[1];bpy.ops.render.render(write_still=True)
