# γρήγορη εικόνα μοντέλων με τα υλικά του παιχνιδιού
import sys
AA=sys.argv[:];sys.argv=['h'];exec(open('heroes.py').read().split("if __name__=='__main__':")[0])
_s=open('real.py').read()
exec(_s)
TX_={3:('concrete_wall_005',.35),4:('corrugated_iron',.5),6:('worn_plaster_wall',.3),5:('denim_fabric',2),7:('wood_planks_grey',.6),1:('metal_plate_02',1),9:('green_metal_rust',.8),0:('green_metal_rust',1.1),2:('rubberized_track',2)}
out,W,H,sm,dist=AA[1],int(AA[2]),int(AA[3]),int(AA[4]),float(AA[5]);names=AA[6].split(',');gap=float(AA[7])if len(AA)>7 else 14
for i,n in enumerate(names):
    a=set(S.objects);random.seed(7);TP.clear();fn,p,sc=M[n];fn(p)
    for o in[o for o in S.objects if o not in a and o.type=='MESH']:pass
    bpy.context.view_layer.update();e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
    for o in S.objects:
        if o not in a and o.parent is None and o!=e:o.parent=e
    e.location=((i-(len(names)-1)/2)*gap,0,0);e.scale=(sc,)*3
    if 'mauler' in n or(n in RM2 and RM2[n][1]is I)or n in('goliath','rampart'):e.rotation_euler=(0,0,-.6)
nat=PA['gr'];cam={RP.army.name:nat[0],RP.b.name:nat[1],RP.acc.name:nat[2],RP.ct.name:nat[1],RP.net.name:nat[0],I.a.name:nat[0],I.b.name:nat[1],I.acc.name:nat[2]};cache={}
for o in S.objects:
    if o.type in('MESH','CURVE'):
        for q in o.material_slots:
            nm=q.material.name
            if nm not in PR or nm.startswith('p.')and 0:continue
            if nm not in cache:
                pr=PR[nm];ty=MT.get(nm,10);t=TX_.get(ty);c2=nat[3]if nm in(RP.net.name,I.a.name,RP.army.name)else None
                cache[nm]=q.material if pr.get('em')else ph(cam.get(nm,pr['h']),t[0]if t else None,t[1]if t else 1,pr.get('rough',.8),pr.get('metal',0),.4,c2,2 if nm==RP.net.name else .8)
            q.material=cache[nm]
g=ph('#a58a63','coast_sand_01',.13,.95,0,.9);bpy.ops.mesh.primitive_plane_add(size=300);bpy.context.object.data.materials.append(g)
w=bpy.data.worlds.new('w');S.world=w;w.use_nodes=True;N=w.node_tree.nodes;t=N.new('ShaderNodeTexEnvironment');t.image=bpy.data.images.load('/home/claude/tex/sky.hdr');w.node_tree.links.new(t.outputs[0],N['Background'].inputs[0]);N['Background'].inputs[1].default_value=.6;sun(3.6,(1,.9,.76),(.75,.55,-.8),.02)
c=bpy.data.cameras.new('c');c.lens=70;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);t=Vector((0,0,1.2));o.location=t+Vector((0,-.80,.62)).normalized()*dist;o.rotation_euler=(t-o.location).to_track_quat('-Z','Y').to_euler();S.camera=o
S.render.engine='CYCLES';S.cycles.samples=sm;S.cycles.use_denoising=True;S.cycles.max_bounces=3;S.render.resolution_x=W;S.render.resolution_y=H;S.view_settings.view_transform='AgX';S.view_settings.look='AgX - Medium High Contrast';S.render.filepath=out;bpy.ops.render.render(write_still=True)
