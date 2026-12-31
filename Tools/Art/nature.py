# δέντρα, θάμνοι και βράχια από σαρωμένα μοντέλα του Poly Haven (CC0) -> μικρά πλέγματα με χρώμα ανά κορυφή
import bpy,sys,json,math,random,base64,numpy as np
from mathutils import Vector,Matrix,Euler
from mathutils.bvhtree import BVHTree
rng=np.random.default_rng(5);OUT={}
def clear():bpy.ops.wm.read_factory_settings(use_empty=True)
def load(n,skip=()):
    clear();bpy.ops.import_scene.gltf(filepath=f'm/{n}/{n}.gltf');return[o for o in bpy.context.scene.objects if o.type=='MESH']
IM={}
def img(mt):
    if mt.name in IM:return IM[mt.name]
    b=next(n for n in mt.node_tree.nodes if n.type=='BSDF_PRINCIPLED');l=b.inputs['Base Color'].links;n=l[0].from_node if l else None
    while n and n.type!='TEX_IMAGE':n=next((i.links[0].from_node for i in n.inputs if i.links),None)
    if not n:IM[mt.name]=None;return None
    im=n.image;w,h=im.size;a=np.empty(w*h*4,'f4');im.pixels.foreach_get(a);IM[mt.name]=a.reshape(h,w,4);return IM[mt.name]
def tris(o):
    """θέσεις Nx3x3, χρώμα Nx3x3, υλικό N"""
    me=o.data;me.calc_loop_triangles();n=len(me.loop_triangles);v=np.empty(len(me.vertices)*3,'f4');me.vertices.foreach_get('co',v);v=v.reshape(-1,3);M=np.array(o.matrix_world);v=v@M[:3,:3].T+M[:3,3]
    vi=np.empty(n*3,'i4');me.loop_triangles.foreach_get('vertices',vi);li=np.empty(n*3,'i4');me.loop_triangles.foreach_get('loops',li);mi=np.empty(n,'i4');me.loop_triangles.foreach_get('material_index',mi)
    uv=np.empty(len(me.loops)*2,'f4');me.uv_layers[0].data.foreach_get('uv',uv);uv=uv.reshape(-1,2)[li];C=np.full((n*3,3),.4,'f4')
    for k,mt in enumerate(me.materials):
        a=img(mt)
        if a is None:continue
        s=np.repeat(mi==k,3);u=uv[s]%1;h,w=a.shape[:2];C[s]=a[np.clip((u[:,1]*h).astype(int),0,h-1),np.clip((u[:,0]*w).astype(int),0,w-1),:3]
    return v[vi].reshape(-1,3,3),C.reshape(-1,3,3),mi,[m.name for m in me.materials]
def dec(o,n,mats=None):
    """απλοποίηση σε n τρίγωνα και χρώμα ανά κορυφή (πρώτα ψήνεται σε attribute)"""
    me=o.data;bpy.context.view_layer.objects.active=o
    P,C,mi,names=tris(o);vi=np.empty(len(me.loop_triangles)*3,'i4');me.loop_triangles.foreach_get('vertices',vi);acc=np.zeros((len(me.vertices),3));cn=np.zeros(len(me.vertices));np.add.at(acc,vi,C.reshape(-1,3));np.add.at(cn,vi,1);acc/=np.maximum(cn,1)[:,None]
    a=me.color_attributes.new('bk','FLOAT_COLOR','POINT');a.data.foreach_set('color',np.concatenate([acc,np.ones((len(acc),1))],1).astype('f4').ravel())
    if mats is not None:
        import bmesh;b=bmesh.new();b.from_mesh(me);bmesh.ops.delete(b,geom=[f for f in b.faces if not any(k in me.materials[f.material_index].name for k in mats)],context='FACES');b.to_mesh(me);b.free()
    import bmesh;b=bmesh.new();b.from_mesh(me);bmesh.ops.remove_doubles(b,verts=b.verts,dist=1e-4);b.to_mesh(me);b.free()
    for u in list(me.uv_layers):me.uv_layers.remove(u)
    if mats is not None:
        b=bmesh.new();b.from_mesh(me);seen=set();I=[]
        for f in b.faces:
            if f in seen:continue
            st=[f];seen.add(f);g=[]
            while st:
                q=st.pop();g.append(q)
                for e in q.edges:
                    for h in e.link_faces:
                        if h not in seen:seen.add(h);st.append(h)
            I.append((sum(x.calc_area()for x in g),g))
        I.sort(key=lambda x:-x[0]);tot=sum(i[0]for i in I);cum=0;kill=[]
        for a_,g in I:
            if cum>tot*.72:kill+=g
            cum+=a_
        bmesh.ops.delete(b,geom=kill,context='FACES');b.to_mesh(me);b.free()
    while sum(len(p.vertices)-2 for p in o.data.polygons)>n*1.15:
        t=sum(len(p.vertices)-2 for p in o.data.polygons);m=o.modifiers.new('d','DECIMATE');m.ratio=max(.05,n/t);dg=bpy.context.evaluated_depsgraph_get();new=bpy.data.meshes.new_from_object(o.evaluated_get(dg));o.modifiers.clear();old=o.data;o.data=new
        if sum(len(p.vertices)-2 for p in new.polygons)>t*.95:break
    me=o.data;me.calc_loop_triangles();v=np.empty(len(me.vertices)*3,'f4');me.vertices.foreach_get('co',v);v=v.reshape(-1,3);M=np.array(o.matrix_world);v=v@M[:3,:3].T+M[:3,3];c=np.empty(len(me.vertices)*4,'f4');me.color_attributes['bk'].data.foreach_get('color',c);f=np.empty(len(me.loop_triangles)*3,'i4');me.loop_triangles.foreach_get('vertices',f)
    return v,c.reshape(-1,4)[:,:3],f.reshape(-1,3)
def normals(v,f):
    n=np.zeros_like(v);q=np.cross(v[f[:,1]]-v[f[:,0]],v[f[:,2]]-v[f[:,0]]);[np.add.at(n,f[:,i],q)for i in range(3)];return n/np.maximum(np.linalg.norm(n,axis=1),1e-9)[:,None]
def ao(v,n,f,R,k=36,g=True):
    b=BVHTree.FromPolygons([tuple(x)for x in v],[tuple(map(int,x))for x in f]);D=[]
    for i in range(k):z=(i+.5)/k;a=i*2.39996;r=math.sqrt(1-z*z);D.append(Vector((r*math.cos(a),r*math.sin(a),z)))
    o=np.ones(len(v))
    for i in range(len(v)):
        q=Vector(n[i]).to_track_quat('Z','Y');c=Vector(v[i])+Vector(n[i])*R*.02;h=0
        for d in D:
            w=q@d
            if g and w.z<-.05 and c.z+w.z*R<0:h+=.5;continue
            if b.ray_cast(c,w,R)[0]is not None:h+=1
        o[i]=1-h/k*.95
    return o
def leaves(objs,keys,N,size,asp=.5,drop=0,up=0,tint=(1,1,1),soft=.6,flat=.25):
    """δείγματα πάνω στα φύλλα: κάθε ένα γίνεται ρόμβος με το χρώμα της φωτογραφίας"""
    P=[];C=[]
    for o in objs:
        p,c,mi,nm=tris(o);s=np.isin(mi,[i for i,k in enumerate(nm)if any(q in k for q in keys)]);P.append(p[s]);C.append(c[s])
    P=np.concatenate(P);C=np.concatenate(C);A=np.linalg.norm(np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]),axis=1);i=rng.choice(len(P),N,p=A/A.sum());w=rng.dirichlet((1,1,1),N)[:,:,None];p=(P[i]*w).sum(1);c=(C[i]*w).sum(1);n=np.cross(P[i,1]-P[i,0],P[i,2]-P[i,0]);n/=np.maximum(np.linalg.norm(n,axis=1),1e-12)[:,None]
    cen=np.array([np.median(p[:,0]),np.median(p[:,1]),p[:,2].min()*.6+p[:,2].max()*.4]);out=p-cen;ol=np.linalg.norm(out,axis=1);out/=np.maximum(ol,1e-6)[:,None];n[n[:,2]<0]*=-1;n=n*(1-soft)+out*soft+np.array([0,0,flat]);n/=np.linalg.norm(n,axis=1)[:,None]
    d=out*np.array([1,1,.4])+rng.normal(0,.45,(N,3))+np.array([0,0,up]);d-=n*(d*n).sum(1)[:,None];d/=np.linalg.norm(d,axis=1)[:,None];s=np.cross(n,d);L=size*rng.uniform(.6,1.35,N)[:,None]
    dk=c.mean(1)<.11;good=c[~dk]
    c[dk]=good[rng.integers(0,len(good),dk.sum())] if len(good)>N*.1 else np.array([.36,.40,.22])*rng.uniform(.75,1.3,(dk.sum(),1))
    v=np.stack([p-d*L*.5,p+s*L*asp*.5,p+d*L*.55-np.array([0,0,drop])*L,p-s*L*asp*.5],1).reshape(-1,3);nn=np.repeat(n,4,0)+np.tile(np.array([[0,0,0]]*4),(N,1));sh=np.clip((ol/np.percentile(ol,92)),0,1);sh=np.clip(.25+.75*sh**1.5*(.75+.25*np.clip(out[:,2]+.6,0,1)),0,1)
    b=np.arange(N)[:,None]*4;f=np.concatenate([b+np.array([0,1,2]),b+np.array([0,2,3])],1).reshape(-1,3);c=np.clip(c*np.array(tint)*rng.uniform(.82,1.18,(N,1)),0,1);return v,np.repeat(c,4,0),f,nn/np.linalg.norm(nn,axis=1)[:,None],np.repeat(sh,4)
def put(name,parts):
    """parts: (v,c,f,n,ao,τύπος,τραχύτητα,ρόλος)"""
    V=np.concatenate([p[0]for p in parts]);s=np.abs(V).max();b=0;F=[];X=[];Y=[]
    for v,c,f,n,a,t,r,ro in parts:F.append(f+b);b+=len(v);X.append(np.tile([r,0,0,ro],(len(v),1)));Y.append(np.tile([t,0,0,0],(len(v),1)))
    C=np.concatenate([np.concatenate([p[1],p[4][:,None]],1)for p in parts]);N=np.concatenate([p[3]for p in parts]);F=np.concatenate(F).ravel();y=lambda a:base64.b64encode(a.tobytes()).decode();sw=lambda a:np.stack([a[:,0],a[:,2],-a[:,1]],1)
    OUT[name]={'s':float(s)/32000,'p':{'b':{'v':[0,0,0],'P':y(np.round(sw(V)/s*32000).astype('<i2')),'N':y(np.round(sw(N)*127).astype('i1')),'C':y(np.round(np.clip(C,0,1)*255).astype('u1')),'X':y(np.round(np.concatenate(X)*255).astype('u1')),'Y':y(np.concatenate(Y).astype('u1')),'F':y(F.astype('<u2'if len(V)<65535 else'<u4'))}}};print(name,len(F)//3,'tris',np.round(V.min(0),2),np.round(V.max(0),2),flush=True)
def norm(vs,h=None,r=None):
    a=np.concatenate(vs);lo,hi=a.min(0),a.max(0);c=np.array([(lo[0]+hi[0])/2,(lo[1]+hi[1])/2,lo[2]]);k=h/(hi[2]-lo[2])if h else r/max(hi[0]-lo[0],hi[1]-lo[1])*2;return c,k
def tree(name,n,trunk,leaf,h,nt,N,size,only=None,cx=None,tt=7,**k):
    os_=load(n);os_=[min(os_,key=lambda o:len(o.data.polygons))]if only=='min' else [o for o in os_ if only is None or only(o)];L=leaves(os_,leaf,N,1,**k)if leaf else None;T=[]
    # το μέγεθος των φύλλων δίνεται στο τελικό ύψος, γι' αυτό πρώτα μετριέται το δέντρο
    P=np.concatenate([tris(o)[0].reshape(-1,3)for o in os_]);c,q=norm([P],h=h)
    if trunk is not None:
        base=P[P[:,2]<P[:,2].min()+(P[:,2].max()-P[:,2].min())*.04];c[:2]=base[:,:2].mean(0)
    if leaf:
        global rng;rng=np.random.default_rng(5);L=leaves(os_,leaf,N,size/q,**k)
    out=[]
    if nt:
        for o in os_:v,cc,f=dec(o,nt//len(os_),trunk);v=(v-c)*q;nn=normals(v,f);out.append((v,cc,f,nn,np.clip(.45+v[:,2]/h,0,1),tt,.9,0))
    if leaf:v,cc,f,nn,a=L;out.append(((v-c)*q,cc,f,nn,a,11,.7,0))
    put(name,out)
def rocks():
    src={}
    for n,t in(('namaqualand_boulder_03',3400),('namaqualand_boulder_04',3400),('namaqualand_boulder_06',3000),('boulder_01',3000),('namaqualand_boulder_02',3400),('namaqualand_boulder_05',160)):
        o=load(n)[0];v,c,f=dec(o,t);lo,hi=v.min(0),v.max(0);ce=(lo+hi)/2;ce[2]=lo[2];r=max(hi[0]-lo[0],hi[1]-lo[1])/2;src[n]=((v-ce)/r*np.array([1,1,.72]),c,f);print(n,len(f),np.round((hi-lo)/r/2,2),flush=True)
    lo_={}
    for n in list(src)[:5]:
        o=load(n)[0];v,c,f=dec(o,620);l,h=v.min(0),v.max(0);ce=(l+h)/2;ce[2]=l[2];r=max(h[0]-l[0],h[1]-l[1])/2;lo_[n]=((v-ce)/r*np.array([1,1,.8]),c,f)
    K=list(src);R=random.Random(11)
    for i in range(6):
        big=K[(0,1,4,3,2,1)[i]];pl=[(big,0,0,-.12,.92,R.uniform(0,6),(1,1,1.0+.15*(i%2)))]
        for k in range(R.randint(4,6)):a=R.uniform(0,6.28);s=R.uniform(.28,.52);d=R.uniform(.62,1.02)-s*.25;pl.append(('~'+R.choice(K[:5]),d*math.cos(a),d*math.sin(a),-.1*s-.04,s,R.uniform(0,6),(1,1,R.uniform(.8,1.3))))
        for k in range(7):a=R.uniform(0,6.28);s=R.uniform(.06,.16);d=R.uniform(.95,1.28);pl.append((K[5],d*math.cos(a),d*math.sin(a),-.02,s,R.uniform(0,6),(1,1,1.2)))
        V=[];C=[];F=[];b=0
        for n,x,y,z,s,a,q in pl:
            v,c,f=lo_[n[1:]]if n[0]=='~'else src[n] if n!=K[5] else (src[n][0],src[n][1],src[n][2]);M=np.array(Euler((R.uniform(-.15,.15),R.uniform(-.15,.15),a)).to_matrix());w=(v*np.array(q)*s)@M.T+np.array([x,y,z]);V.append(w);C.append(c);F.append(f+b);b+=len(v)
        V=np.concatenate(V);C=np.concatenate(C);F=np.concatenate(F);keep=(V[F][:,:,2]>-.03).any(1);F=F[keep];u,iv=np.unique(F,return_inverse=True);V=V[u];C=C[u];F=iv.reshape(-1,3)
        g=C.mean(1,keepdims=True);C=g*.45+C*.55;C=C/C.mean()*.42;N=normals(V,F);put('rock%d'%i,[(V,C,F,N,ao(V,N,F,.5),12,.92,1)])
    v,c,f=src[K[5]];C=c/c.mean()*.42;N=normals(v,f);put('peb',[(v,C,f,N,np.clip(.5+v[:,2],0,1),12,.92,1)])
if __name__=='__main__':
    for a in sys.argv[1:]:
        if a=='rocks':rocks()
        if a=='oak':tree('oak','island_tree_01',['island_tree_01'],['leaves'],5.2,2600,2600,.42,asp=.62,tint=(1.05,1.05,.95));tree('oak1','island_tree_02',['island_tree_02'],['leaves'],4.6,2600,2600,.42,asp=.62,tint=(1.05,1.05,.95))
        if a=='fir':
            for nm,H,W_,sd in(('fir',6.6,1.75,1),('fir1',5.4,1.6,2)):
                R=np.random.default_rng(sd);V=[];C=[];F=[];N=[];A=[];T=[];tc=[];tf=[]
                for j in range(7):
                    z=H*.95*j/6;r=.17*(1-j/6.3)
                    for q in range(7):t=q*6.283/7;T.append((r*math.cos(t),r*math.sin(t),z));tc.append(np.array([.36,.28,.21])*R.uniform(.8,1.15))
                    if j:
                        for q in range(7):a,b=(j-1)*7+q,(j-1)*7+(q+1)%7;tf+=[(a,b,b+7),(a,b+7,a+7)]
                z=.75
                while z<H*.97:
                    f=(z-.75)/(H-.75);L0=W_*(1-f)**.85+.12;nb=int(6+4*(1-f))
                    for b_ in range(nb):
                        t=R.uniform(0,6.28);L=L0*R.uniform(.75,1.12);dr=R.uniform(.12,.34);n=max(3,int(L*9))
                        for k in range(n):
                            e=(k+.6)/n;x,y=L*e*math.cos(t),L*e*math.sin(t);zz=z-dr*L*e*e+.06
                            for sg in(-1,1):
                                a=t+sg*R.uniform(.45,.95)*(1-.5*e);l=.44*(1-.45*e)*R.uniform(.8,1.25)*(.55+.45*(1-f));w=l*.17;dx,dy=math.cos(a),math.sin(a);b=len(V);c=np.array([.20,.29,.16])*R.uniform(.7,1.25)*(.7+.55*e)
                                V+=[np.array([x,y,zz]),np.array([x+dx*l*.5-dy*w,y+dy*l*.5+dx*w,zz-.03]),np.array([x+dx*l,y+dy*l,zz-.13*l/.44]),np.array([x+dx*l*.5+dy*w,y+dy*l*.5-dx*w,zz-.03])];C+=[c*.8,c,c*1.25,c];N+=[np.array([math.cos(t)*.5,math.sin(t)*.5,.8])]*4;A+=[.25+.75*e]*4;F+=[(b,b+1,b+2),(b,b+2,b+3)]
                    z+=.27+.16*(1-f)
                T=np.array(T);tf=np.array(tf);N=np.array(N);N/=np.linalg.norm(N,axis=1)[:,None];put(nm,[(T,np.array(tc),tf,normals(T,tf),np.full(len(T),.6),7,.9,0),(np.array(V),np.clip(np.array(C),0,1),np.array(F),N,np.array(A),11,.7,0)])
        if a=='shrub':
            for nm,n,w,h,nl,sz,kw in(('bush0','searsia_lucida',lambda o:'_a_'in o.name,1.5,620,.3,dict(asp=.5)),('bush1','searsia_burchellii',lambda o:'small'in o.name,1.35,560,.3,dict(asp=.55)),('bush2','searsia_lucida',lambda o:'_c_'in o.name,1.0,420,.24,dict(asp=.45,tint=(1.5,1.3,.8)))):
                tree(nm,n,['none'],['leaves'],h,0,nl,sz,only=w,**kw)
        if a=='quiver':tree('quiver','quiver_tree_01',['trunk'],['leaf'],3.4,1500,900,.5,asp=.2,soft=.3,up=.5,tint=(1.1,1.1,1))
        if a=='grass':
            for k,(col,n)in enumerate((((.34,.39,.18),92),((.60,.51,.32),80),((.43,.44,.22),110))):
                R=np.random.default_rng(k);V=[];C=[];F=[];N=[];A=[]
                for i in range(n):
                    a=R.uniform(0,6.28);r=.32*R.uniform()**.7;x,y=r*math.cos(a),r*math.sin(a);h=R.uniform(.28,.62);ln=R.uniform(.05,.4);t=a+R.normal(0,.7);w=R.uniform(.010,.019);dx,dy=math.cos(t),math.sin(t);b=len(V);c=np.clip(np.array(col)*R.uniform(.7,1.3),0,1)
                    for j,(q,e)in enumerate(((0,0),(.55,.35),(1,1))):
                        ww=w*(1-.95*(j==2));p=np.array([x+dx*ln*e,y+dy*ln*e,h*q]);V+=[p+np.array([-dy,dx,0])*ww,p-np.array([-dy,dx,0])*ww];C+=[c*(.7+.4*q)]*2;N+=[np.array([dx*.35,dy*.35,.9])]*2;A+=[.35+.65*q]*2
                    for j in(0,2):F+=[(b+j,b+j+1,b+j+2),(b+j+1,b+j+3,b+j+2)]
                put('grass%d'%k,[(np.array(V),np.array(C),np.array(F),np.array(N),np.array(A),11,.8,0)])
    f='/home/claude/sm/page/nature.js';import os
    old=json.load(open(f))if os.path.exists(f)else{};old.update(OUT);json.dump(old,open(f,'w'))
