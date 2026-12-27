from lib import *
from contextlib import contextmanager
@contextmanager
def grp(l=(0,0,0),rz=0,s=1,tilt=(0,0)):
    a=set(S.objects);yield
    e=bpy.data.objects.new('g',None);S.collection.objects.link(e)
    for o in set(S.objects)-a-{e}:
        if o.parent is None:o.parent=e
    e.location=l;e.rotation_euler=(tilt[0],tilt[1],rz);e.scale=(s,)*3
class Pal:
    def __init__(p,a,b,acc,wear=.25,rough=.55,metal=.2,glow='#ffd9a0'):
        p.a=mat(a[0],rough,metal,0,a[1],1.3,wear);p.b=mat(b[0],rough,metal,0,b[1],1.6,wear);p.acc=mat(acc,.45,0,0)
        p.k=mat('#1a1b1e',.6,.3);p.s=mat('#5b5f63',.38,.8,0,'#33363a',3,wear);p.g=mat(glow,.2,0,4);p.c=mat('#9a948a',.85,0,0,'#706a60',1.2,wear)
        p.gl=mat('#1c3340',.08,.3)
def track(x,p,L=2.5,zr=.62,w=.6,yc=.2):
    pr=[(yc-L+zr+zr*cos(pi/2+pi*k/6),zr+zr*sin(pi/2+pi*k/6))for k in range(7)]+[(yc+L-zr+zr*cos(-pi/2+pi*k/6),zr+zr*sin(-pi/2+pi*k/6))for k in range(7)]
    o=prism(pr,-w/2,w/2,p.k,.02);o.rotation_euler=(pi/2,0,pi/2);o.location=(x,0,0)
    n=int(2*(L-zr)/.27)
    for i in range(n+1):box((x,yc-L+zr+i*2*(L-zr)/n,2*zr+.01),(w+.06,.15,.06),p.s,0)
    for j in range(6):
        t=pi/2+pi*(j+.5)/6;box((x,yc-L+zr+(zr+.02)*cos(t),zr+(zr+.02)*sin(t)),(w+.06,.15,.07),p.s,0,(t-pi/2,0,0))
    m=max(4,int(L*1.8))
    for i in range(m):
        for sd in(1,-1):cyl((x+sd*(w/2+.03),yc-L+zr+i*2*(L-zr)/(m-1),zr*.95),zr*.68,.09,p.b,(0,pi/2,0),n=28)
def gun(o,yaw,L,r,p,pitch=.05,brake=True):
    from mathutils import Euler
    R=(pi/2-pitch,0,yaw);D=Euler(R).to_matrix()@Vector((0,0,1));O=Vector(o)
    cyl(O+D*L/2,r,L,p.b,R,.01,n=32);cyl(O+D*L*.35,r*1.4,L*.22,p.b,R,.01,n=32)
    if brake:cyl(O+D*L,r*1.6,r*3,p.s,R,.01,n=32)
TP={}
@contextmanager
def TUR(l,rz=0,s=1):
    a=set(S.objects)
    with grp(l,0,s):yield
    for o in set(S.objects)-a:o['part']='t'
    TP['t']=l
def tank(p,ch=1,yaw=0,kind='std'):
    """ch = υπερβολή στις αναλογίες"""
    W=1.55*(1+.05*(ch-1));z=.62*ch**.6
    if kind=='heavy':
        for x in(-1,1):track(x*2.0,p,3.1,.75,.95)
        z=.75;H=3.1;W=2.0
    elif kind=='hover':
        prism([(-1.7,-2.1),(-1.0,-2.9),(1.0,-2.9),(1.7,-2.1),(1.9,2.4),(-1.9,2.4)],.35,.75,p.k,.1)
        for y in(-1.5,1.4):
            for x in(-1.75,1.75):cyl((x,y,.55),.62,.38,p.b,n=40);cyl((x,y,.33),.5,.05,p.g,n=40,bev=0)
        H=2.6;z=.65;W=1.2
    else:
        for x in(-1,1):track(x*W,p,2.6,z,.62*ch)
        H=2.6
    x=W-.32 if kind!='hover' else 1.35;zz=z*1.15
    v=[(-x,-H*.98,zz),(x,-H*.98,zz),(x,-H*.45,zz+.65),(-x,-H*.45,zz+.65),(-x*.85,-H*.75,zz-.5),(x*.85,-H*.75,zz-.5),(x,H,zz+.6),(-x,H,zz+.6),(x*.9,H,zz-.5),(-x*.9,H,zz-.5)]
    mesh(v,[(0,1,2,3),(0,4,5,1),(3,2,6,7),(4,9,8,5),(7,6,8,9),(1,5,8,6,2),(0,3,7,9,4)],p.a,.05)
    if kind!='hover':
        for s in(-1,1):box((s*W,.15,2*z+.12),(.78*ch if kind=='std' else 1.1,2*H*.98,.08),p.a,.02);box((s*W,H*.55,2*z+.27),(.5,1.3,.24),p.b,.04)
    for s in(-1,1):cyl((s*x*.75,-H*.93,zz+.1),.1*ch,.08,p.g,(pi/2,0,0),0,n=20)
    top=zz+.62
    for k in(-.6,0,.6):box((k,H*.8,top+.04),(.5,.8,.08),p.k,.01)
    with TUR((0,.1,top),yaw,ch if kind=='std' else(1.35 if kind=='heavy' else 1)):
        T=[(-.5,-1.3),(.5,-1.3),(1.15,-.4),(1.05,1.35),(-1.05,1.35),(-1.15,-.4)] if kind!='hover' else [(-.3,-1.5),(.3,-1.5),(1.05,.3),(.75,1.4),(-.75,1.4),(-1.05,.3)]
        h=.72 if kind!='hover' else .6
        mesh([(a,b,0)for a,b in T]+[(a*.76,b*.8+.1,h)for a,b in T],[tuple(range(6)),tuple(range(6,12))]+[(i,(i+1)%6,6+(i+1)%6,6+i)for i in range(6)],p.a,.05)
        if kind=='heavy':
            for s in(-.3,.3):gun((s,-1.0,.38),0,3,.12,p)
            box((0,-1.15,.38),(1.2,.4,.5),p.b,.05)
        elif kind=='hover':
            for s in(-.16,.16):box((s,-2.1,.36),(.1,2.1,.3),p.b,.03)
            box((0,-2.0,.36),(.12,2.0,.1),p.g,.0);cyl((0,-3.2,.36),.1,.08,p.g,(pi/2,0,0),0)
        else:box((0,-1.15,.36),(.6,.4,.46),p.b,.05);gun((0,-1.2,.38),0,2.7,.11*ch**.5,p)
        cyl((-.4,.35,h+.06),.32,.14,p.b,n=32);cyl((-.4,.35,h+.14),.24,.05,p.k,n=32);cyl((.42,.1,h+.12),.17,.26,p.b,n=24)
        box((0,1.45,h*.55),(1.7,.35,.45),p.b,.05);box((.42,.95,h+.03),(.5,.6,.05),p.acc,.01);cyl((.8,1.2,h+.8),.012,1.6,p.k,bev=0,n=6)
    box((0,-H*.62,zz+.5),(x*1.2,.22,.05),p.acc,.01,(.45,0,0))
def soldier(p,ch=1,arm='rifle',kneel=False):
    sk=mat('#c39270',.6)
    for s in(-1,1):cyl((s*.13,0,.38),.1*ch,.76,p.b,(.0,s*-.06,0),.03,.13*ch,n=16);box((s*.16,-.06,.07),(.17,.34,.14),p.k,.04)
    cyl((0,0,1.02),.2*ch,.62,p.a,(0,0,0),.05,.26*ch,n=20);box((0,.24,1.08),(.34,.2,.46),p.b,.05);box((0,-.2,1.02),(.36,.1,.3),p.b,.03)
    bpy.ops.mesh.primitive_uv_sphere_add(radius=.15*ch,location=(0,0,1.5+.04*ch),segments=10,ring_count=7);fin(bpy.context.object,sk,0,True)
    lathe([(.21*ch,0),(.2*ch,.05),(.17*ch,.14),(.09*ch,.2),(0,.22)],p.a,(0,0,1.5+.03*ch),n=24)
    for s in(-1,1):cyl((s*.24*ch,-.12,1.12),.075*ch,.5,p.a,(.9,0,-s*.35),.03,n=12)
    if arm=='rifle':box((.04,-.45,1.12),(.07,.85,.1),p.k,.01);box((.04,-.35,1.0),(.05,.08,.2),p.k,.01)
    elif arm=='rpg':cyl((.24,-.1,1.42),.06,1.5,p.b,(pi/2,0,0),.01,n=12);cyl((.24,-.95,1.42),.11,.3,p.acc,(pi/2,0,0),.01,.03,n=12)
    elif arm=='laser':box((.04,-.45,1.12),(.13,.95,.17),p.a,.03);box((.04,-.7,1.2),(.05,.5,.04),p.g,0)
    elif arm=='spray':cyl((.04,-.5,1.05),.05,.9,p.k,(pi/2,0,0),.01,n=12);[cyl((s*.13,.36,1.12),.12,.6,p.acc,n=16)for s in(-1,1)]
    box((-.27*ch,-.0,1.22),(.05,.14,.14),p.acc,.0)
def truck(p,load=None):
    for y in(-1.6,1.5):
        for s in(-1,1):cyl((s*.98,y,.52),.52,.36,p.k,(0,pi/2,0),.06,n=32);cyl((s*1.17,y,.52),.27,.04,p.s,(0,pi/2,0),.0,n=16)
    box((0,0,.8),(1.7,5,.3),p.k,.04);box((0,-2.0,1.15),(1.8,1.3,.55),p.a,.12);box((0,-.75,1.55),(1.75,1.5,1.2),p.a,.14)
    box((0,-1.5,1.75),(1.5,.06,.5),p.gl,.02,(.25,0,0))
    for s in(-1,1):box((s*.88,-.75,1.8),(.05,.9,.45),p.gl,.02);box((s*.88,1.35,1.3),(.1,2.5,.6),p.a,.03);cyl((s*.6,-2.67,1.18),.14,.06,p.g,(pi/2,0,0),0,n=20);box((s*.9,.9,1.2),(.06,1.2,.7),p.s,.02,(0,0,.03*s))
    box((0,-2.75,.85),(2.0,.16,.3),p.s,.03);box((0,2.6,1.3),(1.8,.08,.6),p.a,.03);box((0,1.35,1.02),(1.7,2.5,.08),p.b,0)
    if load=='gun':
        cyl((0,1.3,1.3),.12,.6,p.s,n=16)
        with TUR((0,1.3,1.05),0,1):
            box((0,-.1,1.05),(.9,.08,.75),p.s,.02)
            for s in(-.12,.12):gun((s,-.1,1.0),0,1.9,.05,p,.1)
            with grp((0,.65,0),0,1):soldier(p)
    if load=='rockets':
        with grp((0,1.35,1.55),0,1,(-.45,0)):
            box((0,0,.1),(1.7,2.6,.12),p.s,.02)
            for i in range(4):
                for j in range(2):x=-.6+i*.4;z=.35+j*.38;cyl((x,0,z),.15,2.6,p.b,(pi/2,0,0),.01,n=16);cyl((x,-1.45,z),.13,.45,p.acc,(pi/2,0,0),.0,.01,n=16)
def jet(p,ch=1):
    mesh([(0,-4,0),(.45,-1.5,.1),(.55,2.6,.1),(-.55,2.6,.1),(-.45,-1.5,.1),(0,-1.2,.62),(0,2.6,.45),(0,-1.5,-.3),(0,2.6,-.3)],[(0,1,5),(0,5,4),(0,7,1),(0,4,7),(1,2,6,5),(4,5,6,3),(1,7,8,2),(4,3,8,7),(2,8,3,6)],p.a,.04)
    for s in(-1,1):
        mesh([(s*.4,-1.3,.08),(s*3*ch**.3,1.7,.05),(s*3*ch**.3,2.2,.05),(s*.5,1.9,.08),(s*.4,-1.3,-.02),(s*3*ch**.3,1.7,0),(s*3*ch**.3,2.2,0),(s*.5,1.9,-.04)],[(0,1,2,3),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(0,3,7,4)],p.a,.01)
        mesh([(s*.45,1.5,.2),(s*.45,2.8,.2),(s*.9,3.1,1.3),(s*.9,2.6,1.3),(s*.51,1.5,.2),(s*.51,2.8,.2),(s*.94,3.1,1.3),(s*.94,2.6,1.3)],[(0,1,2,3),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(0,3,7,4)],p.acc,.01)
        cyl((s*.27,2.75,.08),.24,.4,p.k,(pi/2,0,0),.02,n=20);cyl((s*.27,2.98,.08),.18,.04,p.g,(pi/2,0,0),0,n=20);cyl((s*1.6,.9,-.12),.09,1.5,p.s,(pi/2,0,0),.03,n=12)
    puff((0,-1.6,.42),(.26,.8,.3),p.gl,0,3)
def hq(p):
    box((0,0,.2),(11,9,.4),p.c,.1);box((-1.2,.6,1.9),(6.5,6,3.2),p.a,.25);box((-1.2,1.2,4.1),(4.6,4,1.6),p.b,.2);box((3.6,1.4,1.3),(2.8,4.6,2),p.b,.2)
    for i in range(6):box((-3.7+i*1.0,-2.42,2.4),(.62,.06,.4),p.g,0)
    for i in range(4):box((-2.8+i*1.05,-.82,4.2),(.7,.06,.36),p.gl,0)
    box((-1.2,-2.5,1.0),(1.8,.2,1.5),p.k,.05);box((-1.2,-2.47,3.2),(6.4,.1,.28),p.acc,.02)
    cyl((3.6,1.4,2.36),1.25,.1,p.k,n=40);[box((3.6+s*.35,1.4,2.43),(.16,1.2,.02),p.acc,0)for s in(-1,1)];box((3.6,1.4,2.43),(.7,.16,.02),p.acc,0)
    cyl((-2.6,2.2,6.6),.09,3.6,p.s,n=10);box((-2.6,2.2,7.2),(1.2,.05,.05),p.s,0);cyl((-2.6,2.2,8.45),.12,.12,p.g,n=12)
    lathe([(0,0),(.5,.08),(.95,.35),(1.15,.7),(1.1,.7),(.9,.4),(.45,.14),(0,.07)],p.s,(.2,1.6,5.3),(-.9,.3,0),40);cyl((.2,1.9,5.1),.18,.8,p.s,n=12)
    for x,y in((-3.6,-1.4),(-3.6,2.8),(1.2,2.8)):box((x,y,3.7),(.9,.7,.4),p.s,.04)
def power(p):
    box((0,0,.15),(7,5,.3),p.c,.08)
    for x in(-1.6,1.7):
        lathe([(1.5,.2),(1.25,1.2),(1.02,2.4),(1.0,3.0),(1.1,3.7),(1.0,3.7),(.9,3),(.93,2.4)],p.c,(x,.4,0),(0,0,0),48);lathe([(1.03,3.0),(1.115,3.6)],p.acc,(x,.4,.02),(0,0,0),48);lathe([(1.33,1.0),(1.27,1.22)],p.k,(x,.4,.02),n=48)
    box((0,-1.7,.9),(5,1.2,1.3),p.a,.12)
    for i in range(5):box((-2+i,-2.32,1.0),(.5,.05,.35),p.g,0)
def refinery(p):
    box((0,0,.15),(7,6,.3),p.c,.08);box((-1.7,1,1.4),(3,3.4,2.4),p.a,.15);box((-1.7,-.75,1.0),(2.2,.1,1.6),p.k,.03);box((-1.7,-.72,2.3),(2.9,.08,.22),p.acc,.01)
    for y in(-1.2,1.3):cyl((1.7,y,1.4),1.05,2.4,p.s,n=40,bev=.12);cyl((1.7,y,2.0),1.07,.2,p.acc,n=40)
    cyl((0,2.4,2.4),.22,4.6,p.s,n=16);cyl((1.7,.05,2.9),.1,2.6,p.s,(pi/2,0,0),n=10);cyl((.2,.9,2.75),.1,3,p.s,(0,pi/2,0),n=10)
def pill(p,ch=1):
    cyl((0,0,.6),1.6,1.2,p.c,n=8,r2=1.25,bev=.06);box((0,-1.35,.75),(1.2,.2,.2),p.k,0)
    with TUR((0,0,1.2)):cyl((0,0,.4),.85*ch,.8,p.a,r2=.65*ch,n=10,bev=.06);[gun((s*.25,-.5,.45),0,2.1,.09*ch,p)for s in(-1,1)];box((0,.4,.85),(.6,.5,.06),p.acc,.01)
def crates(p,n=5):
    for i in range(n):q=.55+.12*(i%4);box(((i%3-1)*1.15,(i//3-.5)*1.15,q/2),(.85,.85,q),p.b if i%2 else p.a,.03,(0,0,random.random()))
def rocks(m,n,R,avoid=0,mx=.35):
    for i in range(n):
        x,y=random.uniform(-R,R),random.uniform(-R,R)
        if abs(x)>avoid or abs(y)>avoid:puff((x,y,.0),random.uniform(.06,mx),m,sub=2)
def boom(l,r,glow=13):
    f=puffmat(.7,'#241a15','#7d5f48',glow);q=puffmat(.3,'#1b1614','#5a4a40',7);x,y,z=l
    for a,b,c,d in((-.7,0,.4,.8),(.7,.1,.4,.75),(0,0,1.0,1),(.1,-.6,.3,.7)):puff((x+a*r,y+b*r,z+c*r),d*r,f,sub=5)
    for a,b,c,d in((-.5,.5,2,.75),(.55,.4,2.2,.8),(0,.5,3,.85)):puff((x+a*r,y+b*r,z+c*r),d*r,q,sub=5)
    pt((x,y-r,z+r*1.2),160*r*r,(1,.38,.06),r*.3)
def sun(e,col,rot,ang=.03):
    d=bpy.data.lights.new('s','SUN');d.energy=e;d.color=col;d.angle=ang;o=bpy.data.objects.new('s',d);S.collection.objects.link(o);o.rotation_euler=rot
def tracer(a,b,m,r=.06):
    a,b=Vector(a),Vector(b);d=b-a;cyl((a+b)/2,r,d.length,m,d.to_track_quat('Z','Y').to_euler(),0,n=8)
def frame(cam,to,lens,out,w,h,smp):
    S.render.resolution_percentage=100
    import types
    shoot.__globals__  # noqa
    c=bpy.data.cameras.new('c');c.lens=lens;c.clip_end=500;o=bpy.data.objects.new('c',c);S.collection.objects.link(o);o.location=cam;o.rotation_euler=(Vector(to)-Vector(cam)).to_track_quat('-Z','Y').to_euler();S.camera=o
    S.render.engine='CYCLES';S.cycles.samples=smp;S.cycles.use_denoising=True;S.cycles.max_bounces=4;S.render.resolution_x=w;S.render.resolution_y=h;S.view_settings.view_transform='Filmic';S.view_settings.look='High Contrast';S.render.filepath=out;bpy.ops.render.render(write_still=True)
