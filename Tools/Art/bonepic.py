import sys,numpy as np
A=sys.argv[:];sys.argv=['x'];exec(open('lib.py').read());sys.argv=A
out,key,view=A[1:4];fr=[int(q)for q in A[4].split(',')];cols=int(A[5])
z=np.load(f'/tmp/bn_{key}.npz');PP=z['P'];F=z['F'];C=z['C']
m=bpy.data.materials.new('m');m.use_nodes=True;N=m.node_tree.nodes;a=N.new('ShaderNodeAttribute');a.attribute_name='c';m.node_tree.links.new(a.outputs['Color'],N['Principled BSDF'].inputs['Base Color'])
rows=(len(fr)+cols-1)//cols;dx=1.5;dz=2.3
for i,f in enumerate(fr):
    p=PP[f].copy();
    if view=='side':p=np.stack([-p[:,1],p[:,0],p[:,2]],1)
    elif view=='q':q=.9;p=np.stack([p[:,0]*cos(q)-p[:,1]*sin(q),p[:,0]*sin(q)+p[:,1]*cos(q),p[:,2]],1)
    p+=np.array([(i%cols)*dx,0,-(i//cols)*dz]);me=bpy.data.meshes.new('p');me.from_pydata(p.tolist(),[],F.tolist());at=me.attributes.new('c','FLOAT_COLOR','POINT');at.data.foreach_set('color',np.c_[np.array(C)**2.2,np.ones(len(p))].astype('f4').ravel());o=bpy.data.objects.new('p',me);S.collection.objects.link(o);me.materials.append(m)
for r in range(rows):
    o=box((cols*dx/2-dx/2,0,-r*dz-.02),(cols*dx,1.6,.04),mat('#8a7a5a'),0)
sky('#c8d0d8','#a8b8d0',.8);area((cols*dx/2-3,-12,6),6,1500,to=(cols*dx/2,0,-rows*dz/2))
W=cols*dx;H=rows*dz;c=bpy.data.cameras.new('c');c.type='ORTHO';c.ortho_scale=max(W,H);o=bpy.data.objects.new('c',c);S.collection.objects.link(o);o.location=(W/2-dx/2,-20,-H/2+dz-.25+2);o.rotation_euler=(pi/2-.1,0,0);S.camera=o
S.render.engine='CYCLES';S.cycles.samples=10;S.cycles.use_denoising=True;S.cycles.max_bounces=2;k=1500/max(W,H);S.render.resolution_x=int(W*k);S.render.resolution_y=int(H*k);S.view_settings.view_transform='Standard';S.render.filepath=out;S.render.image_settings.file_format='JPEG';bpy.ops.render.render(write_still=True)
