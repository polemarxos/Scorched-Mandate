from kit import *
import numpy as np,json,base64,sys
from mathutils.bvhtree import BVHTree
random.seed(5)
I=Pal(('#6f7a50','#535c3a'),('#4b533a','#373d2d'),'#c8281c',.3,.6,.12);U=Pal(('#b9935f','#94592f'),('#77593a','#583c24'),'#86c926',.5,.8,.08,'#c9ff57')
LEG=[]
ROLE={I.a.name:.25,I.b.name:.5,I.acc.name:.75}
def man(p,arm,s=1):
    a=set(S.objects);soldier(p,1,arm)
    objs=[o for o in S.objects if o not in a]
    for o in objs:
        z=max((o.matrix_world@Vector(c)).z for c in o.bound_box) if False else o.location.z
        if z<.5:o['part']='l' if o.location.x<0 else 'r'
    TP['l']=(-.13,0,.76);TP['r']=(.13,0,.76)
def dozer(p):
    for s in(-1,1):track(s*1.15,p,1.9,.55,.55)
    box((0,.5,1.25),(1.7,2.6,.9),p.a,.1);box((0,.7,2.1),(1.4,1.3,1.0),p.a,.1);box((0,.03,2.2),(1.2,.06,.6),p.gl,0);box((0,-1.2,1.1),(1.4,1.2,.5),p.b,.06)
    mesh([(-1.8,-2.5,.05),(1.8,-2.5,.05),(1.8,-2.2,.7),(-1.8,-2.2,.7),(1.8,-2.4,1.35),(-1.8,-2.4,1.35),(-1.8,-2.25,.05),(1.8,-2.25,.05),(1.8,-2.0,.7),(-1.8,-2.0,.7),(1.8,-2.2,1.35),(-1.8,-2.2,1.35)],[(0,1,2,3),(3,2,4,5),(6,9,8,7),(9,11,10,8),(0,3,9,6),(3,5,11,9),(1,7,8,2),(2,8,10,4),(5,4,10,11),(0,6,7,1)],p.acc,0)
    for s in(-1,1):box((s*1.3,-1.2,.75),(.18,2.2,.2),p.s,.02)
    box((0,.7,2.7),(.4,.2,.12),p.g,0)
def cargo(p,rag=False):
    truck(p);box((0,1.35,1.6),(1.6,2.4,.9),p.b,.06)
    for y in(.5,1.35,2.2):box((0,y,1.65),(1.66,.1,.95),p.acc,.01)
def flaktrack(p):
    truck(p)
    with TUR((0,1.3,1.1)):
        cyl((0,0,.15),.7,.3,p.b);box((0,.1,.7),(1.3,.9,.7),p.a,.08)
        for x in(-.5,.5):
            for z in(.55,.9):gun((x,-.3,z),0,2.0,.07,p,.45)
        box((0,.4,1.1),(.7,.1,.5),p.s,.02)
def scrap(p):
    tank(p,.92);box((0,1.6,1.9),(1.5,.6,.5),p.s,.04);[box((s*1.5,-.2+i*1.1,1.62),(.7,.9,.07),p.s if i%2 else p.b,0,(0,random.uniform(-.1,.1),random.uniform(-.2,.2)))for s in(-1,1)for i in range(3)]
def bomb(p):
    truck(p);[cyl((x,y,1.55),.3,.95,p.acc,n=12)for x in(-.45,.3)for y in(.6,1.4,2.2)];box((0,1.4,2.15),(.7,.9,.3),p.k,.03);cyl((0,1.4,2.4),.1,.25,mat('#ff2a10',.3,0,4),n=8)
def barr(p):
    box((0,0,.12),(7,6,.24),p.c,.06)
    for x in(-1.8,1.8):
        prism([(cos(t)*1.5,sin(t)*1.6)for t in[pi*k/9 for k in range(10)]],-2.4,2.4,p.a,.04).rotation_euler=(pi/2,0,0);S.objects[-1].location=(x,.2,.2) if False else (0,0,0);bpy.context.view_layer.update()
    for o in list(S.objects)[-2:]:pass
def halls(p):
    box((0,0,.12),(7.4,6,.24),p.c,.06)
    for x in(-1.85,1.85):
        o=prism([(cos(t)*1.5,sin(t)*1.7)for t in[pi*k/9 for k in range(10)]],-2.4,2.4,p.a,.04);o.rotation_euler=(pi/2,0,0);o.location=(x,.2,.24)
        box((x,-2.22,.95),(1.0,.1,1.4),p.k,.02);box((x,-2.25,1.72),(1.3,.08,.12),p.g,0);box((x,.2,1.93),(.35,4.6,.06),p.acc,0)
        for y in(-1.2,.2,1.6):o=prism([(cos(t)*1.56,sin(t)*1.76)for t in[pi*k/9 for k in range(10)]],-.08,.08,p.b,0);o.rotation_euler=(pi/2,0,0);o.location=(x,y,.24)
    for x in(-3.2,0,3.2):cyl((x,-2.7,.6),.3,.9,p.b,n=8)
    cyl((0,2.4,2.4),.06,4.4,p.s,n=6);box((.55,2.4,4.2),(1.0,.04,.6),p.acc,0)
def factory(p):
    box((0,0,.12),(10,8.6,.24),p.c,.06);box((-.6,.9,2.1),(7.6,5.8,3.8),p.a,.16)
    for i in range(3):
        y=-1.0+i*1.9;mesh([(-4.4,y,4.0),(3.2,y,4.0),(3.2,y+1.9,4.0),(-4.4,y+1.9,4.0),(-4.4,y+1.75,5.0),(3.2,y+1.75,5.0)],[(0,1,5,4),(0,4,3),(1,2,5),(4,5,2,3)],p.b,0);box((-.6,y+.85,4.52),(6.8,1.2,.05),p.gl,0,(.52,0,0))
    box((-.6,-2.06,1.7),(4.6,.12,2.9),p.k,.02)
    for i in range(6):box((-.6,-2.14,.45+i*.5),(4.5,.05,.06),p.s,0)
    box((-.6,-2.12,3.4),(6.6,.1,.35),p.acc,0)
    for x in(-3.6,2.4):box((x,-2.15,2.4),(.5,.12,.35),p.g,0)
    for y in(1.0,2.8):cyl((4.1,y,2.8),.42,5.2,p.c,n=12);cyl((4.1,y,5.2),.46,.3,p.acc,n=12)
def airfield(p):
    box((0,0,.12),(13,10,.24),p.c,.05);box((0,-1.4,.26),(12.4,3.4,.05),p.k,0)
    for i in range(7):box((-5.4+i*1.8,-1.4,.3),(1,.16,.02),mat('#e8e4d4',.6),0)
    for x in(-3.6,1.6):
        o=prism([(cos(t)*2.3,sin(t)*2.2)for t in[pi*k/9 for k in range(10)]],-1.7,1.7,p.a,.04);o.rotation_euler=(pi/2,0,0);o.location=(x,2.9,.24);box((x,1.16,1.1),(3.2,.1,1.7),p.k,.02)
    box((5.2,2.9,2.2),(1.6,1.6,4),p.a,.1);box((5.2,2.9,4.7),(2.3,2.3,1.1),p.gl,.08);box((5.2,2.9,5.35),(2.5,2.5,.2),p.b,.03);box((5.2,2.9,4.1),(2.4,2.4,.15),p.acc,0)
def silo(p):
    lathe([(1.7,.05),(1.7,.6),(2.6,.6),(2.9,.5),(3.6,0)],p.c);yl=mat('#eab312',.5);cyl((0,0,.03),1.7,.04,p.k)
    for i in range(16):
        a0=2*pi*i/16;a1=a0+pi/16;prism([(1.8*cos(a0),1.8*sin(a0)),(1.8*cos(a1),1.8*sin(a1)),(2.5*cos(a1),2.5*sin(a1)),(2.5*cos(a0),2.5*sin(a0))],.59,.63,yl,0)
    for s in(-1,1):box((s*2.9,.6,3.0),(.35,.35,5.4),p.s,.03);box((s*2.0,.6,3.4),(1.6,.2,.2),p.s,.02);box((s*2.0,.6,5.0),(1.6,.2,.2),p.s,.02)
    box((0,3.6,1.1),(3.6,1.6,2),p.a,.1);box((0,2.78,1.3),(2.6,.05,.4),p.g,0);box((0,2.78,1.9),(3.4,.06,.2),p.acc,0)
def nuke(p):missile((0,0,0),p.wh,p.acc,p.k,1.75)
def shack(p,w=5,d=4,h=2.8):
    box((0,0,h/2),(w,d,h),p.a,.05);box((0,0,h+.15),(w+.6,d+.6,.12),p.b,.02,(.08,.04,0));box((-1.2,-d/2-.04,1.0),(1.1,.1,1.9),p.k,.02);box((1.2,-d/2-.04,1.7),(1.1,.08,.7),p.k,.02)
    for i in range(int(w/.72)):box((-w/2+.3+i*.72,-d/2-.08,.45),(.6,.07,.9),p.s if i%2 else p.b,0,(0,random.uniform(-.1,.1),0))
def flag(p,x,y,z,h=2.4):cyl((x,y,z+h/2),.07,h,p.s,n=6);box((x+.5,y,z+h-.35),(.95,.04,.6),p.acc,0)
def den(p):
    with grp((-1.6,.6,0)):shack(p,6,5.4,3.4)
    with grp((3.2,.9,0),-.12):shack(p,3.4,4.2,2.4)
    with grp((-1.8,1.0,3.5),.1,.8):shack(p,4,3.4,2.2)
    flag(p,-3.2,2.2,5.2,3);flag(p,4.2,2.2,2.4)
    lathe([(0,0),(.7,.15),(1.1,.5),(1.05,.5),(.6,.2),(0,.07)],p.s,(3.2,.9,2.9),(-.9,.3,0),14)
    for i in range(9):puff((-4.6+i*.62,-3.3+.12*(i%2),.22),(.42,.26,.24),p.b,.1,1)
def stash(p):
    shack(p,5.4,4,2.6);flag(p,2.2,1.4,2.6)
    for i in range(7):q=.7;box((3.6+(i%2)*.8,-1.4+(i//2)*.85,.35+(.7 if i==6 else 0)),(q,q,q),p.b if i%2 else p.a,.02,(0,0,.1*i))
    box((0,-2.9,2.2),(5,1.8,.08),p.acc,0,(-.12,0,0));[cyl((x,-3.7,1.0),.06,2.1,p.s,n=6)for x in(-2.3,2.3)]
def camp(p):
    for x,y,r in((-2,.6,.1),(2,.4,-.12)):
        with grp((x,y,0),r):mesh([(-1.7,-2,0),(1.7,-2,0),(1.7,2,0),(-1.7,2,0),(0,-2.1,2.4),(0,2.1,2.4)],[(0,3,5,4),(1,4,5,2),(0,4,1),(3,2,5)],p.a,0);mesh([(-.5,-2.06,0),(.5,-2.06,0),(0,-2.12,1.7)],[(0,1,2)],p.k,0);box((0,0,2.42),(.14,4.4,.08),p.acc,0)
    cyl((0,-2.8,.1),.6,.2,p.k,n=10);cyl((0,-2.8,.28),.3,.2,mat('#ff8a1e',.4,0,4),n=8);flag(p,0,2.4,0,4)
    for i in range(4):cyl((-3.6+i*.55,2.9,.45),.26,.85,p.acc if i%2 else p.b,n=10)
def yard(p):
    with grp((-.6,1,0)):shack(p,7.2,5,3.6)
    box((-.6,-1.6,1.5),(3.6,.12,2.7),p.k,.02);box((-.6,-2.6,3.3),(5,2,.1),p.b,0,(-.14,0,0))
    cyl((3.9,-1.6,2.6),.14,5.2,p.s,n=8);box((2.4,-1.6,5.1),(3.6,.2,.24),p.acc,0);cyl((.9,-1.6,4.3),.03,1.5,p.k,n=5);box((.9,-1.6,3.4),(.4,.3,.4),p.s,.02)
    for i in range(3):cyl((-4.6,-1.8+i*.2,.25+i*.36),.5,.34,p.k,n=14)
    flag(p,2.6,3,3.6)
def tunnel(p):
    rk=mat('#94703f',.95,0,0,'#7a5a34');lathe([(1.35,.25),(1.75,.95),(2.5,.5),(3.1,0)],rk,n=16);cyl((0,0,.2),1.4,.1,p.k)
    for a in range(9):
        if a!=6:t=a*2*pi/9;puff((1.95*cos(t),1.95*sin(t),.95),(.5,.34,.26),p.b,.1,1)
    with TUR((0,1.7,1.2)):cyl((0,0,.3),.12,.7,p.s,n=8);box((0,-.2,.75),(.9,.1,.6),p.s,.0);[gun((s,-.25,.7),0,1.9,.06,p,.05)for s in(-.14,.14)]
def launcher(p):
    cyl((0,0,.2),3.9,.4,p.c,n=10)
    for i in(-1,0,1):
        with grp((i*1.7,0,1.2),0,1,(-.75,0)):box((0,0,1.0),(.5,.3,5.2),p.s,.04);[box((0,.35,-1+k*1.0),(.9,.5,.12),p.b,.02)for k in range(5)]
    for i in range(5):cyl((-3+i*.75,-3.3,.85),.32,.9,p.acc if i%2 else p.b,n=12)
    with grp((0,3.6,0)):shack(p,3.4,1.8,2)
def tox(p):missile((0,0,0),p.a,p.acc,p.k,1.0)
def derrick(p):
    st=mat('#6a5a4a',.6,.4);box((0,0,.15),(5,5,.3),p.c,.05)
    for a in range(4):
        t=a*pi/2+pi/4;tracer((2.2*cos(t),2.2*sin(t),.2),(.5*cos(t),.5*sin(t),7.5),st,.12)
        for z in(1.8,3.6,5.4):q=2.2-1.7*(z-.2)/7.3;t2=t+pi/2;tracer((q*cos(t),q*sin(t),z),(q*cos(t2),q*sin(t2),z),st,.07)
    cyl((0,0,3.6),.12,7,p.s,n=8);box((0,0,7.6),(1.2,1.2,.25),st,.02);cyl((1.9,1.6,.9),.8,1.4,p.b,n=14)
def pile(p):
    w=mat('#a9824f',.85);w2=mat('#7d8a5a',.8)
    for i in range(14):q=.95;l=i//9;box(((i%3-1)*1.05+random.uniform(-.08,.08) if l<1 else (i%3-1)*.9,((i%9)//3-1)*1.05 if l<1 else (i%2-.5),.48+l*.96),(q,q,q),w if i%3 else w2,.0,(0,0,random.uniform(-.12,.12)))
def house(p,k=0):
    ws=mat(['#cdb48a','#c2a274'][k],.95,0,0,'#a68a60');dk=mat('#2b241d',.9);bl=mat(['#3f6f86','#7d4a34'][k],.7)
    box((0,0,1.6),(5.4,5,3.2),ws,.05);[box(l,s,ws,0)for l,s in(((0,-2.4,3.4),(5.4,.2,.5)),((0,2.4,3.4),(5.4,.2,.5)),((-2.6,0,3.4),(.2,5,.5)),((2.6,0,3.4),(.2,5,.5)))]
    box((-1.2,-2.52,1.05),(1.1,.08,2.1),bl,0);[box((x,-2.52,1.9),(.8,.08,.8),dk,0)for x in(.6,1.9)];[box((2.72,y,1.9),(.08,.8,.8),dk,0)for y in(-1.2,1)]
    if k==0:box((-1,.8,4.4),(3,3,2.0),ws,.04);box((-.6,-.72,4.5),(.7,.06,.8),dk,0)
    else:cyl((1.4,1.2,4.2),.6,1.4,mat('#8d979c',.4,.6),n=12)
    box((.6,-3.1,2.7),(3.4,1.2,.07),bl,0,(-.2,0,0))
def ruin(p):
    ws=mat('#b89c70',.95,0,0,'#8f7650');dk=mat('#6e5b41',.95)
    for l,s in(((-2.4,0,1.2),(.3,5,2.4)),((0,2.4,.9),(5,.3,1.8)),((1.9,2.4,2.2),(1.2,.3,1.2)),((-1.6,-2.4,.6),(1.6,.3,1.2)),((-2.4,1.6,2.8),(.3,1.6,1.0)),((2.4,1.4,.5),(.3,2,1))):box(l,s,ws,0)
    for i in range(12):box((random.uniform(-1.8,2),random.uniform(-1.8,1.8),.2),(random.uniform(.4,1),random.uniform(.3,.8),.4),dk if i%2 else ws,0,(random.random(),random.random(),random.random()))
def palm(p):
    tk=mat('#7a5f3f',.9);lf=mat('#5c7a35',.8,0,0,'#46622a')
    for i in range(6):cyl((.05*i*i*.4,0,.5+i*.95),.24-.02*i,1.0,tk,(0,.05*i,0),0,n=7)
    for a in range(8):
        t=a*pi/4;c,s=cos(t),sin(t);P=[(0,0),(1.0,.45),(2.0,.2),(2.8,-.7)];v=[];f=[]
        for j,(r,h) in enumerate(P):
            w=(.1,.42,.36,.03)[j];v+=[(.5+r*c-w*s,r*s+w*c,5.7+h-.12),(.5+r*c,r*s,5.7+h),(.5+r*c+w*s,r*s-w*c,5.7+h-.12)]
        for j in range(3):
            for q in(0,1):b=j*3+q;f+=[(b,b+1,b+4,b+3)]
        me=bpy.data.meshes.new('f');me.from_pydata(v,[],f);o=bpy.data.objects.new('f',me);S.collection.objects.link(o);o.data.materials.append(lf)
def missl(p):cyl((0,0,0),.12,.9,p.b,(pi/2,0,0),0,n=8);cyl((0,-.6,0),.12,.35,p.acc,(pi/2,0,0),0,.01,n=8);box((0,.4,0),(.5,.2,.03),p.k,0);box((0,.4,0),(.03,.2,.5),p.k,0)

def wheels(p,xs,ys,r=.56,w=.42):
    for y in ys:
        for x in xs:cyl((x,y,r),r,w,p.k,(0,pi/2,0),.05,n=16);cyl((x+(.23 if x>0 else -.23),y,r),r*.5,.04,p.s,(0,pi/2,0),0,n=10)
def carrier(p,L=8.6):
    wheels(p,(-1.25,1.25),[-L/2+1.1,-L/2+2.4,L/2-2.5,L/2-1.2]);box((0,0,.98),(2.0,L,.4),p.k,.04);box((0,.6,1.25),(2.6,L-2.2,.14),p.b,.02)
    box((0,-L/2+.75,1.75),(2.7,1.7,1.5),p.a,.16);box((0,-L/2-.13,1.98),(2.2,.06,.5),p.gl,0)
    for s in(-1,1):box((s*1.36,-L/2+.55,2.0),(.05,.8,.5),p.gl,0);cyl((s*.95,-L/2-.12,1.3),.15,.08,p.g,(pi/2,0,0),0,n=10);box((s*1.33,.5,1.0),(.12,L-4.6,.5),p.a,.03)
    box((0,-L/2-.12,.95),(2.6,.2,.4),p.s,.04);box((0,-L/2+.75,2.53),(1.5,1.1,.05),p.acc,0)
def behemoth(p):
    for x in(-2.25,2.25):
        for y in(-1.95,2.15):
            with grp((0,y,0)):track(x,p,1.95,.78,1.15,0)
    hullbox(p,2.7,4.3,.8,2.35,1.7)
    for s in(-1,1):
        box((s*2.75,.1,1.95),(.35,7.6,.75),p.b,.05);[box((s*2.96,-2.6+i*1.75,1.95),(.06,1.4,.6),p.a,0)for i in range(4)];cyl((s*2.0,-3.62,1.75),.2,.12,p.g,(pi/2,0,0),0)
        with grp((s*1.95,-2.1,2.35),s*.25,.62):cyl((0,0,.35),.75,.7,p.b,n=10);[gun((q,-.4,.45),0,1.8,.08,p)for q in(-.2,.2)]
    for k in(-1.1,0,1.1):box((k,3.4,2.38),(.9,1.1,.1),p.k,0)
    with TUR((0,.9,2.35),0,1.35):
        turbody(p,1.45,1.5,1.6,.95,.55)
        box((0,-1.3,.48),(1.75,.5,.66),p.b,.06);[gun((s,-1.3,.48),0,3.1,.125,p)for s in(-.5,0,.5)]
        for s in(-1,1):box((s*1.4,.7,.95),(.5,1.5,.62),p.b,.05);[cyl((s*1.4+a,-.07,.95+b),.1,.06,p.acc,(pi/2,0,0),0,n=8)for a in(-.12,.12)for b in(-.14,.14)]
        cyl((-.4,.4,1.05),.36,.2,p.b);box((0,1.05,.97),(1.5,.9,.06),p.acc,0)
def rampart(p):
    for x in(-1,1):track(x*1.7,p,2.9,.66,.78)
    hullbox(p,1.66,3.1,.45,1.75,2.2)
    for s in(-1,1):
        box((s*2.05,.1,1.15),(.12,5.6,.75),p.a,.03);[box((s*2.13,-2.0+i*1.1,1.15),(.05,.9,.6),p.b,0)for i in range(5)];cyl((s*1.05,-2.72,1.25),.12,.08,p.g,(pi/2,0,0),0)
    box((0,3.05,1.2),(1.5,.1,.9),p.k,0)
    with TUR((0,.8,1.75)):
        turbody(p,1.5,2.0,1.6,.72,.2)
        gun((0,-1.5,.34),0,3.0,.13,p)
        for s in(-1,1):box((s*1.12,.5,.7),(.45,.8,.45),p.b,.05);[cyl((s*(1.12+q),.06,.7),.09,.06,p.acc,(pi/2,0,0),0,n=8)for q in(-.12,.12)]
        cyl((.35,.6,.85),.3,.25,p.b);box((-.25,.95,.76),(.9,.8,.05),p.acc,0);[tracer((-1.1+i*.44,1.65,.1),(-1.1+i*.44,1.65,.75),p.s,.03)for i in range(6)];cyl((.9,1.4,1.6),.015,1.8,p.k,bev=0,n=5)
def rack(p):
    carrier(p)
    with TUR((0,1.4,1.7)):
        cyl((0,0,0),1.1,.4,p.b,n=20)
        with grp((0,.6,.75),0,1,(-.5,0)):
            box((0,-.4,.35),(2.7,4.4,1.5),p.a,.06)
            for i in range(5):
                for j in range(3):x=-1.04+i*.52;z=-.12+j*.48;cyl((x,-2.64,z),.21,.1,p.s,(pi/2,0,0),0,n=9);cyl((x,-2.7,z),.16,.06,p.acc,(pi/2,0,0),0,n=9)
            for y in(-1.8,.9):box((0,y,.35),(2.8,.16,1.6),p.b,.02)
def aegis(p):
    carrier(p)
    with grp((0,2.0,1.35)):
        for x in(-.62,.62):
            for y in(0,1.15):
                cyl((x,y+.6,2.25),.52,4.3,p.a,n=14);cyl((x,y+.6,4.43),.54,.12,p.b,n=14);cyl((x,y+.6,3.0),.545,.4,p.acc,n=14,bev=0);[cyl((x,y+.6,z),.56,.12,p.b,n=14,bev=0)for z in(.8,2.0,3.8)]
    for s in(-1,1):
        for y in(-1.6,3.3):box((s*1.75,y,.95),(.9,.22,.2),p.s,0);cyl((s*2.1,y,.5),.1,.9,p.s);cyl((s*2.1,y,.06),.3,.1,p.s)
    with TUR((0,-1.0,1.35)):
        box((0,0,.75),(.3,.3,1.6),p.s,.02)
        with grp((0,0,1.65),0,1,(-.2,0)):box((0,0,.5),(2.1,.2,1.3),p.b,.05);[box((-.8+i*.4,-.12,.15+j*.35),(.3,.04,.26),p.gl,0)for i in range(5)for j in range(3)]
def longbow(p):
    carrier(p,9.4)
    with grp((0,3.4,1.75),0,1,(-.42,0)):
        box((0,-2.9,-.35),(1.0,6.6,.3),p.b,.04);[box((0,-.4-i*1.6,-.02),(1.5,.3,.5),p.s,.03)for i in range(4)]
        cyl((0,-2.6,.72),.62,5.4,p.a,(pi/2,0,0),0,n=16);cyl((0,-6.4,.72),.62,2.2,p.b,(pi/2,0,0),0,.03,n=16);[cyl((0,y,.72),.64,.3,p.acc,(pi/2,0,0),0,n=16)for y in(-5.1,-1.0)];cyl((0,.3,.72),.45,.5,p.k,(pi/2,0,0),n=12)
        for a in range(4):t=a*pi/2+pi/4;box((.85*cos(t),-.35,.72+.85*sin(t)),(.7,.9,.06),p.acc,0,(0,-t,0))
    for s in(-1,1):box((s*1.7,4.0,.95),(.8,.22,.2),p.s,0);cyl((s*2.0,4.0,.5),.1,.9,p.s)
def hornet(p):
    mesh([(0,-3.3,-.1),(.62,-2.2,.1),(.75,-.4,.7),(.6,2.0,.65),(-.6,2.0,.65),(-.75,-.4,.7),(-.62,-2.2,.1),(0,-2.6,-.62),(.55,0,-.72),(.45,1.9,-.4),(-.45,1.9,-.4),(-.55,0,-.72)],[(0,1,6),(1,2,5,6),(2,3,4,5),(0,7,1),(0,6,7),(1,7,8,2),(2,8,9,3),(7,11,8),(8,11,10,9),(6,5,11,7),(5,4,10,11),(3,9,10,4)],p.a,.05)
    puff((0,-1.75,.42),(.42,.75,.36),p.gl,0,2);puff((0,-.85,.78),(.42,.7,.36),p.gl,0,2)
    mesh([(-.36,1.9,.6),(.36,1.9,.6),(.14,5.4,.62),(-.14,5.4,.62),(-.3,1.9,-.2),(.3,1.9,-.2),(.12,5.4,.3),(-.12,5.4,.3)],[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)],p.a,.03)
    mesh([(-.06,4.8,.5),(-.06,5.9,1.9),(-.06,6.3,1.9),(-.06,5.6,.4),(.06,4.8,.5),(.06,5.9,1.9),(.06,6.3,1.9),(.06,5.6,.4)],[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)],p.acc,0)
    cyl((0,.1,1.15),.2,.9,p.s)
    for s in(-1,1):
        box((s*.72,.9,.55),(.5,1.9,.6),p.b,.1);box((s*1.55,.25,-.05),(1.9,.75,.12),p.a,.02);box((s*2.3,.25,.02),(.5,.75,.03),p.acc,0)
        for q in(1.35,2.2):cyl((s*q,.1,-.38),.27,1.4,p.b,(pi/2,0,0),0,n=10);cyl((s*q,-.62,-.38),.2,.06,p.acc,(pi/2,0,0),0,n=8)
        box((s*.8,.4,-1.0),(.1,.1,.7),p.s,0);cyl((s*.8,.2,-1.3),.2,.14,p.k,(0,pi/2,0))
    cyl((0,-2.35,-.72),.26,.3,p.b);[gun((q,-2.45,-.8),0,1.3,.05,p,-.06)for q in(-.08,.08)]
    a=set(S.objects)
    cyl((0,.1,1.62),.32,.18,p.k)
    for i in range(5):t=i*2*pi/5+.3;box((2.35*cos(t),.1+2.35*sin(t),1.64),(4.5,.3,.05),p.k,0,(0,0,t))
    for o in set(S.objects)-a:o['part']='s'
    TP['s']=(0,.1,1.62)
def falcon(p):
    mesh([(0,-3.3,.0),(.42,-2.5,.05),(.42,1.6,.05),(.2,2.7,.1),(-.2,2.7,.1),(-.42,1.6,.05),(-.42,-2.5,.05),(0,-2.7,.5),(0,-1.4,.55),(0,2.6,.35),(0,-2.7,-.35),(0,1.6,-.3)],[(0,1,7),(0,7,6),(1,2,8,7),(6,7,8,5),(2,3,9,8),(5,8,9,4),(0,10,1),(0,6,10),(1,10,11,2),(6,5,11,10),(2,11,3),(5,4,11),(3,4,9),(3,11,4)],p.a,.04)
    for s in(-1,1):
        mesh([(s*.3,-.7,.3),(s*5.4,-.2,.5),(s*5.4,.35,.5),(s*.3,.7,.3),(s*.3,-.7,.18),(s*5.4,-.2,.45),(s*5.4,.35,.45),(s*.3,.7,.18)],[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)],p.a,0);box((s*4.6,.08,.5),(1.5,.64,.08),p.acc,0)
        tracer((s*1.0,.4,.3),(s*1.0,4.3,.3),p.b,.075);mesh([(s*1.0,3.6,.3),(s*1.0,4.4,.3),(0,4.6,1.5),(0,3.9,1.5),(s*1.06,3.6,.24),(s*1.06,4.4,.24),(0,4.6,1.42),(0,3.9,1.42)],[(0,1,2,3),(4,7,6,5),(0,4,5,1),(1,5,6,2),(3,2,6,7),(0,3,7,4)],p.acc,0)
        for q in(1.7,2.5):cyl((s*q,-.1,.08),.1,1.4,p.b,(pi/2,0,0),0,n=8)
    cyl((0,2.85,.15),.16,.3,p.k,(pi/2,0,0));cyl((0,-2.0,-.45),.27,.3,p.b)
def uplink(p):
    cyl((0,0,.25),3.6,.5,p.c,n=8,bev=.08);cyl((0,0,1.6),1.2,2.4,p.a,r2=.8,n=8,bev=.06)
    lathe([(0,0),(1.2,.18),(2.4,.75),(3.3,1.6),(3.2,1.66),(2.3,.9),(1.1,.33),(0,.18)],p.a,(0,0,3.2),(.5,0,0),26);lathe([(3.3,1.6),(3.36,1.7),(3.2,1.66)],p.acc,(0,0,3.2),(.5,0,0),26)
    cyl((0,-.95,4.9),.08,3.0,p.s,(.5,0,0));cyl((0,-1.7,6.1),.3,.4,p.g,(.5,0,0))
    for a in range(4):box((2.6*cos(a*pi/2+.8),2.6*sin(a*pi/2+.8),1),(.6,.6,1.4),p.b,.05)
    box((0,3.5,1.1),(3.8,1.4,1.9),p.b,.08);box((0,2.78,1.3),(2.6,.05,.4),p.g,0);box((0,2.78,1.85),(3.4,.06,.22),p.acc,0)
def commando(p):
    man(p,'rifle');[box((s*.12,.3,1.1),(.2,.16,.42),p.k,.02)for s in(-1,1)];box((0,-.02,1.68),(.36,.36,.1),p.acc,0);box((0,-.155,1.5),(.24,.05,.1),p.k,0)
def sdrone(p):
    mesh([(0,-1.5,0),(1.4,1.0,0),(0,.6,.22),(-1.4,1.0,0),(0,.6,-.16)],[(0,1,2),(0,2,3),(0,4,1),(0,3,4),(1,4,2),(3,2,4)],p.a,0);box((0,.75,.1),(.25,.4,.3),p.acc,0)
def pole(p):
    cyl((0,0,3.5),.055,7,p.wh,n=8,bev=0);bpy.ops.mesh.primitive_uv_sphere_add(radius=.12,location=(0,0,7.05),segments=10,ring_count=6);fin(bpy.context.object,p.ye,0,True)
def quad(p):
    box((0,0,0),(.34,.5,.14),p.a,.04);box((0,.02,.09),(.22,.3,.06),p.k,.02);box((0,-.27,-.03),(.12,.1,.1),p.k,.02);cyl((0,-.33,-.03),.035,.03,p.g,(pi/2,0,0),0,n=10);box((0,.18,.08),(.24,.06,.05),p.acc,0)
    for a in(-1,1):
        for b in(-1,1):rod((a*.12,b*.16,.02),(a*.5,b*.5,.07),.03,p.k);cyl((a*.5,b*.5,.1),.05,.12,p.k,n=8);[box((a*.5,b*.5,.17),(.62,.05,.012),p.s,0,(0,0,q+a*b))for q in(0,1.57)]
        for b in(-1,1):rod((a*.13,b*.2,-.06),(a*.18,b*.22,-.2),.015,p.k)
def msl(p):missile((0,0,0),p.wh,p.acc,p.k,1.0)
exec(open('supers.py').read())
def part(fn,k,piv):
    a=set(S.objects);fn()
    for o in set(S.objects)-a:
        if o.type in('MESH','CURVE'):o['part']=k
    TP[k]=piv
def mine(p):
    cyl((0,0,.12),.55,.24,p.b,r2=.45,n=14);cyl((0,0,.28),.16,.12,p.g,n=10)
    for i in range(6):t=i*pi/3;cyl((.5*cos(t),.5*sin(t),.2),.05,.2,p.s,(0,0,0),0,n=6)
exec(open('units2.py').read())
import os
exec(open('det.py').read())
I=Pal2(('#6f7a50','#535c3a'),('#4b533a','#373d2d'),'#c8281c');B=Pal2(('#6f7a50','#535c3a'),('#4b533a','#373d2d'),'#c8281c',True)
U=Pal2(('#b9935f','#94592f'),('#77593a','#583c24'),'#86c926',True)
ACC|={I.acc.name,B.acc.name};kit.box=box
ROLE={I.a.name:.25,I.b.name:.5,I.acc.name:.75,B.a.name:.25,B.b.name:.5,B.acc.name:.75}
SUP='valkyrie colossus leviathan hive kerberos zagros sentinel siege burrower'.split()
M={'ihq':(hq,B,.72),'ipower':(power,B,.72),'isupply':(refinery,B,.8),'ibarracks':(halls,B,.72),'ifactory':(factory,B,.72),'iair':(airfield,B,.72),'iflak':(pill,B,.78),'isilo':(silo,B,.8),'iuplink':(uplink,B,.86),'nuke':(nuke,I,.8),'rtunnel':(tunnel,B,.8),
 'dozer':(dozer,I,.62),'itruck':(cargo,I,.6),'conscript':(lambda p:man(p,'rifle'),I,.86),'irocket':(lambda p:man(p,'rpg'),I,.86),'commando':(commando,I,.9),'mauler':(tank,I,.62),'goliath':(lambda p:tank(p,1,0,'heavy'),I,.62),'flaktrack':(flaktrack,I,.62),'guntruck':(lambda p:truck(p,'gun'),I,.62),'rockettruck':(lambda p:truck(p,'rockets'),I,.64),'jet':(jet,I,.62),
 'hornet':(hornet,I,.6),'falcon':(falcon,I,.5),'stormrack':(rack,I,.52),'behemoth':(behemoth,I,.6),'aegis':(aegis,I,.52),'longbow':(longbow,I,.52),'rampart':(rampart,I,.64),'sdrone':(sdrone,I,.6),'msl':(msl,I,.8),'quad':(quad,I,.62),'radar':(radar,I,.6),'pole':(pole,I,1),
 'valkyrie':(lambda p:valkyrie(p,1),I,.6),'colossus':(colossus,I,.6),'leviathan':(leviathan,I,.6),'hive':(lambda p:hive(p,1),I,.54),'kerberos':(lambda p:kerberos(p,1),I,.63),'zagros':(zagros,I,.55),'sentinel':(sentinel,I,.63),'siege':(siege,I,.56),'burrower':(burrower,I,.62),'mine':(mine,I,.8),'apc':(apc,I,.6),'skylift':(skylift,I,.56),'fir':(fir,U,.72),'oak':(oak,U,.72),'tower':(tower,U,.8),'rubble':(rubble,U,.8),
 'derrick':(derrick,U,.7),'pile':(pile,U,.75),'house0':(lambda p:house(p,0),U,.8),'house1':(lambda p:house(p,1),U,.8),'ruin':(ruin,U,.8),'palm':(palm,U,.72),'missile':(missl,I,.8)}
G={'mauler':4,'goliath':5,'apc':22,'rampart':18,'behemoth':31,'stormrack':15,'aegis':18,'longbow':15,'siege':20,'burrower':4,'valkyrie':26,'colossus':48,'leviathan':53,'kerberos':40,'zagros':31,'sentinel':31,'skylift':18,'hornet':4,'hive':8,'ihq':26,'ifactory':18,'ipower':5,'isupply':5,'isilo':5,'iuplink':4}
exec(open('real.py').read())
out={};only=sys.argv[1:]
for name,(fn,p,sc)in M.items():
    if only and name not in only:continue
    for o in list(S.objects):bpy.data.objects.remove(o)
    TP.clear();random.seed(7);fn(p);greeb(p,G[name],len(name)+3)if name in G else 0;
    for o in S.objects:
        if o.type=='MESH':
            for q in o.modifiers:
                if q.type=='BEVEL' and len(o.data.materials)==1:o.data.materials.append(o.data.materials[0]);q.material=1
    bpy.context.view_layer.update();dg=bpy.context.evaluated_depsgraph_get()
    parts={}
    for o in S.objects:
        if o.type not in('MESH','CURVE')or o.hide_render:continue
        ev=o.evaluated_get(dg);me=ev.to_mesh();me.calc_loop_triangles();mw=o.matrix_world;nm=mw.to_3x3().inverted().transposed()
        pr=PR[o.data.materials[0].name];c1=lin(pr['h']);c2=lin(pr['h2'])if pr.get('h2')else c1;col=[(a*.6+b*.4)for a,b in zip(c1,c2)][:3]
        L=parts.setdefault(o.get('part','b'),[])
        cn=me.corner_normals
        for t in me.loop_triangles:
            L.append([(mw@me.vertices[v].co,(nm@cn[l].vector).normalized())for v,l in zip(t.vertices,t.loops)]+[(col,pr.get('rough',.5),pr.get('metal',0),1 if pr.get('em')else 0,ROLE.get(o.data.materials[0].name,0),MT.get(o.data.materials[0].name,10),1 if t.material_index==1 else 0)])
        ev.to_mesh_clear()
    vv=[];ff=[]
    for L in parts.values():
        for t in L:b=len(vv);vv+=[t[0][0],t[1][0],t[2][0]];ff.append((b,b+1,b+2))
    bvh=BVHTree.FromPolygons(vv,ff);dirs=[]
    for i in range(36):
        z=(i+.5)/36;a=i*2.39996;r=math.sqrt(1-z*z);dirs.append(Vector((r*cos(a),r*sin(a),z)))
    sz=max(max(max(abs(c)for c in v)for v in vv),max(max(abs(c-d)for c,d in zip(v,TP.get(k,(0,0,0))if k!='b'else(0,0,0)))for k,L in parts.items()for t in L for v in(t[0][0],t[1][0],t[2][0])));rec={'s':sz*sc/32000,'p':{}};nt=0
    for k,L in parts.items():
        piv=Vector(TP.get(k,(0,0,0)))if k!='b'else Vector((0,0,0));idx={};P=[];N=[];C=[];X=[];Y=[];F=[]
        for t in L:
            col,ro,me_,em,rl,ty,ed=t[3]
            for co,n in t[:3]:
                key=(round(co.x,3),round(co.y,3),round(co.z,3),round(n.x,1),round(n.y,1),round(n.z,1),ro,em,rl,round(col[0],3),ty,ed)
                if key not in idx:
                    idx[key]=len(P);q=n.to_track_quat('Z','Y');hit=0
                    if not em:
                        for d in dirs:
                            w=q@d
                            if w.z<-.05 and co.z+w.z*2.2<0:hit+=.55;continue
                            if bvh.ray_cast(co+n*.03,w,2.2)[0]is not None:hit+=1
                    ao=1-hit/36*.95
                    d=co-piv;P.append((d.x,d.z,-d.y));N.append((n.x,n.z,-n.y));C.append([max(0,min(1,c))**(1/2.2)for c in col]+[ao]);X.append((ro,me_,em,rl));Y.append((ty,ed*255,0,0))
                F.append(idx[key])
        P=np.array(P)*32000/sz;b6=lambda a:base64.b64encode(a.tobytes()).decode()
        rec['p'][k]={'v':[round(piv.x*sc,3),round(piv.z*sc,3),round(-piv.y*sc,3)],'P':b6(np.round(P).astype('<i2')),'N':b6(np.round(np.array(N)*127).astype('i1')),'C':b6(np.round(np.array(C)*255).astype('u1')),'X':b6(np.round(np.array(X)*255).astype('u1')),'Y':b6(np.array(Y,'u1')),'F':b6(np.array(F,'<u2' if len(P)<65535 else '<u4'))};nt+=len(F)//3
    out[name]=rec;print(name,nt,'tris',list(parts))
if only and os.path.exists('page/models2.js'):
    old=json.loads(open('page/models2.js').read()[len('window.MODELS='):-1]);old.update(out);out=old
open('page/models2.js','w').write('window.MODELS='+json.dumps(out,separators=(',',':'))+';')
