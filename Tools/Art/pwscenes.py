# which landscape and wlight each power has, and what stands in the picture
A='"x"'
G_=['#6f787e','#5a6268','#3c4247'];SKY=dict(aim=(0,10,5.2),col=G_,pat=1,sun=3.2,sky=.55)
def sk(nat,**k):return nat,{**SKY,**k}
def gd(nat,**k):return nat,{**dict(aim=(0,10,1.7),sun=3.0,sky=.55),**k}
NAT={
'recon':sk('tr',aim=(0,10,3.2)),'airborne':sk('us',aim=(0,10,5.6)),'airstrike':sk('us'),'airstrike_gr':sk('gr'),'airstrike_il':sk('il'),'fieldfix':gd('ru',h=3.2,aim=(0,3.4,0),sun=3.5),'gunship':sk('us',aim=(0,10,3.4)),'switchblade':sk('us',aim=(0,10,3.6)),'tomahawk':sk('us',aim=(0,10,2.2)),'cyber':('us',dict(aim=(0,3.3,1.25),h=1.9,sky=.02,col=G_,pat=0,ev=.2)),'mop':sk('us',aim=(0,10,5.0)),
'artillery':gd('ru'),'funds':('cn',dict(aim=(.05,3.35,.35),h=2.9,sky=.5,sun=3.2)),'rally':gd('cn'),'minefield':gd('ir',h=1.5,aim=(0,3.4,.0),sun=3.4),'rocketstorm':gd('cn',aim=(0,10,3.0)),'cnair':sk('cn',aim=(0,10,5.2)),'cnswarm':sk('cn',aim=(0,10,4.6)),'df17':sk('cn',aim=(0,10,7.5),tint=(.45,.62,1.0)),
'thermobaric':gd('ru',aim=(0,10,2.6)),'carpet':sk('ru',aim=(0,10,2.9)),'lancet':sk('ru',aim=(0,10,2.6)),'vdv':sk('ru',aim=(0,10,5.8)),'iskander':gd('ru',aim=(0,10,3.2)),'kinzhal':sk('ru',aim=(0,10,5.6)),
'droneraid':sk('tr',aim=(0,10,3.4)),'jammer':gd('il',aim=(0,10,2.3)),'patrol':sk('tr',aim=(0,10,4.6)),'trlg':gd('tr',aim=(0,10,2.9)),'som':sk('tr',aim=(0,10,4.2)),'bora':gd('tr',aim=(0,10,3.2)),'akinci':sk('tr',aim=(0,10,2.9)),
'commandos':gd('gr',aim=(0,10,3.6)),'fortify':gd('gr',aim=(0,8,1.25)),'thunder':gd('gr',aim=(0,10,1.9)),'mlrs':gd('gr',aim=(0,10,2.9)),'scalp':sk('gr',aim=(0,10,4.4)),'apache':sk('gr',aim=(0,10,3.3)),'rafale':sk('gr',aim=(0,10,2.9)),
'salvo':gd('ir',aim=(0,10,2.9)),'tunnelnet':gd('ir',aim=(0,8,1.3)),'ambush':gd('ir',aim=(0,7,1.15)),'ballistic':gd('ir',aim=(0,10,4.4)),'shahed':sk('ir',aim=(0,10,3.0)),'gpsjam':('ir',dict(aim=(0,2.6,1.25),h=1.55,sky=.45,sun=2.2)),'zolfaghar':gd('ir',aim=(0,10,3.4)),'fattah':sk('ir',aim=(0,10,5.4)),
'precision':('il',dict(h=17,aim=(0,9,0),lens=50,sun=3.0,sky=.5)),'dome':gd('il',aim=(0,10,3.1),tint=(.16,.22,.40),sky=.35,sun=.5,sunc=(.6,.75,1)),'harop':sk('il',aim=(0,10,2.6)),'rampage':sk('il',aim=(0,10,4.4)),'bunker':gd('il',aim=(0,10,2.6)),
}
for _k in NAT:
    if NAT[_k][0]=='il':NAT[_k][1].setdefault('ev',.55)
    if NAT[_k][0]=='gr':NAT[_k][1].setdefault('ev',.25)
#SCENES
def wsky_bombs(j,jr,js=5.6,n=3,at_=(-.08,.42,11),col=None):
    p=wat(*at_);wmdl(j,p,jr,js);R=wnose(jr)
    for i in range(n):q=wat(at_[0]+.10+.17*i,at_[1]-.42-.30*i,9.6-.5*i);wgrp(lambda:wbomb(3,.25,wOLV),q,(.55+.22*i,.3*i,jr[2]),1.5+.12*i)
def wpara(u,v,d,s=1,man='commando'):
    p=wat(u,v,d);wmdl('chute',p,(0,0,u*3),2.9*s,stand=False);q=p-Vector((0,0,1.95*s));wmdl(man,q,(0,0,u*5+.4),1.05*s)
def wlaunch(truck,tr,tp,ts,tubes,dirs,n,L=1.7,r=.10,col=None,trails=1,body=None):
    wmdl(truck,tp,tr,ts,stand=True,bolts=False)
def wsmokeline(a,b,r0,r1,n=26,bend=0,**k):
    a,b=Vector(a),Vector(b);m=(a+b)/2+UP*bend;wtrail([a.lerp(m,t)*(1-t)+m.lerp(b,t)*t for t in[i/8 for i in range(9)]],r0,r1,n,**k)
def wfly(fn,p,rot,size,fl=1.,fr=.16,tr=None,r1=.5,n=26,bend=0):
    """a wrocket in the air with its wflame and its wtrail. tr: where the wtrail ends"""
    e=wgrp(fn,p,rot,size);d=wnose(rot);t=Vector(p)-d*size*.5
    if fl:wflame(t,t-d*fl,fr)
    if tr is not None:wsmokeline(t-d*fl*.55,tr,fr*1.15,r1,n,bend)
    wlight(t-d*.4,140*fr*10,.2);return e
def wbattery(model,nat_s,yaw,dirv,n,u=(-.15,-.45),d=12,size=7.2,rk=None,L=1.5,spread=.16,first=.9,step=.55,dust=True):
    g=wat(u[0],u[1],d);g.z=0;wground();wmdl(model,g,(0,0,yaw),size,stand=True);top=g+Vector((0,0,2.3));dv=Vector(dirv).normalized();rk=rk or(lambda:wrocket(4,.16,wOLV,wOLD,False,True,.2))
    pit=-math.asin(dv.z);yw=math.atan2(dv.x,-dv.y)
    for i in range(n):
        o=RT*(i%3-1)*spread+UP*((i*7)%3-1)*spread;p=top+dv*(first+1.2+i*step*2.2)+o*(1+i*.55);wfly(rk,p,(pit,0,yw),L,.95,.10,top+o*.4,.34,18)
    for i in range(7 if dust else 0):wpuff('d',30+i*3,top-dv*(.5+i*.45)+UP*(-.3-.12*i)+RT*(.1*i),1.0+.22*i,i*2.1,1.1,.85)
    wlight(top+dv*.4,300,.4)
def wdusty(u,v,d,r,k=22,t=(1.05,1,.92)):wpuff('c',k,wat(u,v,d),r,u*7,1.35,.8,tint=t)
def wsoldier(x,y,rz,pose='low'):
    K['men']=[[x,y,rz,pose]];exec(open('photo_men.py').read(),globals())
def wcloudrow(v,us,d,r,ks,f='ab'):
    for i,(u,k)in enumerate(zip(us,ks)):p=wat(u,v,d+i*.3);wblast(p,r*(1+.05*(i%3)),k,f[i%2])
def s_precision():
    wreal_ground(('dry_ground_rocks_Diffuse_2k.jpg','dry_ground_rocks_nor_gl_2k.jpg'),7);e=wmdl('aegis_ru',(0,9,0),(0,0,.9),6.2,stand=True);wgrp(lambda:wbomb(3,.25,wOLV),(-1.6,7.6,6.6),(1.15,0,.9),2.3)
def s_cyber():
    box((0,3.3,.45),(4,2.4,.1),mat('#15110e',.5),.01);box((0,3.2,.55),(1.9,1.28,.07),wDG,.03)
    for j in range(5):
        for i in range(13):box((-.80+i*.133,2.86+j*.13,.595),(.112,.108,.03),wBLK,.012)
    box((0,2.70,.588),(.5,.16,.01),wGREY,.01);box((0,3.90,1.22),(1.92,.05,1.25),wBLK,.03,(-.16,0,0))
    def dr(a,d):
        R=random.Random(4);w,h=a.size
        for i in range(27):
            y=10+i*19;x=14
            while x<w*.58:
                l=R.randint(2,9);d.text((x,y),''.join(R.choice('0123456789abcdefx{};=()[]<>_')for _ in range(l)),fill=(40,R.randint(120,255),90)if R.random()>.06 else(255,70,40),font_size=17);x+=l*10+9
        d.rectangle((w*.60,16,w-16,h*.52),outline=(60,200,120),width=3);import math as q
        cx,cy=w*.79,h*.27;[d.ellipse((cx-r,cy-r,cx+r,cy+r),outline=(40,150,90),width=2)for r in(36,72,108)]
        for k in range(9):x=cx+R.randint(-110,110);y=cy+R.randint(-95,95);d.line((cx,cy,x,y),fill=(255,80,40),width=2);d.ellipse((x-7,y-7,x+7,y+7),fill=(255,70,40))
        d.rectangle((w*.60,h*.57,w-16,h*.95),fill=(120,14,8));d.text((w*.66,h*.62),'ACCESS',fill=(255,210,190),font_size=52);d.text((w*.63,h*.76),'GRANTED',fill=(255,210,190),font_size=52)
    wscreen(1.80,1.13,dr,(0,3.865,1.22),(-.16,0,0),'cyber',3.2);wlight((0,3.1,1.5),14,.5,(.25,1,.5));wlight((-2.2,2.0,2.2),60,.4,(.25,.45,1));wlight((2.4,2.6,1.6),45,.4,(1,.25,.12))
def s_gps():
    def b():box((0,0,0),(1.0,.22,1.75),wOLD,.09);box((0,-.105,.24),(.84,.03,1.02),wBLK,.03);[box((-.27+i*.27,-.125,-.48),(.19,.05,.12),wDG,.03)for i in range(3)];[box((-.27+i*.27,-.125,-.67),(.19,.05,.12),wDG,.03)for i in range(3)];cyl((.32,0,1.05),.075,.5,wBLK,(0,0,0),.03)
    c=(0,2.6,1.25);wgrp(b,c,(0,0,.22))
    def dr(a,d):
        w,h=a.size;R=random.Random(3);d.rectangle((0,0,w,h),fill=(20,44,34));[d.line((0,y,w,y+R.randint(-60,60)),fill=(40,82,60),width=3)for y in range(40,h,90)];[d.line((x,0,x+R.randint(-80,80),h),fill=(40,82,60),width=3)for x in range(40,w,120)];d.line((60,h-60,300,h*.6,420,h*.35,760,90),fill=(200,170,70),width=12)
        for i in range(2600):x,y=R.randint(0,w),R.randint(0,h);d.rectangle((x,y,x+R.randint(4,60),y+3),fill=(R.randint(20,120),)*3)
        d.rectangle((50,h*.36,w-50,h*.66),fill=(150,14,8));d.text((120,h*.385),'NO GPS',fill=(255,235,225),font_size=150);d.text((175,h*.555),'SIGNAL LOST',fill=(255,210,200),font_size=72)
    o=wscreen(.78,.96,dr,Vector(c)+Matrix.Rotation(.22,3,'Z')@Vector((0,-.124,.24)),(0,0,.22),'gps',1.25);wground();g=wat(.62,-.28,16);g.z=0;wmdl('ewar',g,(0,0,2.3),8,stand=True)
def s_fix():
    bpy.ops.mesh.primitive_plane_add(size=12,location=(0,3.4,0));o=bpy.context.object;o.data.materials.append(wmetal('#4b5350',.5,.0,'metal_plate_02',.5));random.seed(3)
    [wbolthex((x,y,.0),.16,wSTL,.3)for x,y in((-1.1,4.35),(1.12,2.75),(1.25,4.3),(-1.15,2.55))]
    wgrp(lambda:wwrenchR(3.0,wSTL),(-.05,3.4,.20),(0,0,.78));wgrp(lambda:(cyl((0,-.2,0),.055*3,1.5,wRED,(pi/2,0,0),.05),cyl((0,-1.0,0),.13,.2,wBLK,(pi/2,0,0),.03),cyl((0,1.1,0),.055,1.5,wSTL,(pi/2,0,0),.01),wfin((-.09,1.75,0),(.09,1.75,0),(.07,2.0,0),(-.07,2.0,0),wSTL,.03)),(.05,3.35,.42),(0,0,-.78))
def s_funds():
    bpy.ops.mesh.primitive_plane_add(size=8,location=(0,3.4,0));bpy.context.object.data.materials.append(wmetal('#3c4a3a',.5,0,'green_metal_rust',.3))
    for j,n in((0,4),(1,3),(2,2)):
        for i in range(n):wgoldbar((-.62+(i-(n-1)/2)*.43,3.1+.02*j,j*.225),pi/2+.02*(i-1),1.05)
    for i,(x,y,r,n)in enumerate(((.72,3.5,.25,7),(1.0,2.95,-.2,4),(.35,4.25,.1,9))):wnotes((x,y,0),r,'#7f9a78'if i!=1 else'#9a6f6a',n,1.05)
def s_mine():
    wreal_ground(('gravelly_sand_Diffuse_2k.jpg','gravelly_sand_nor_gl_2k.jpg'),14);wminef((.08,2.9,-.10),.62,.3);wminef((-1.05,4.5,-.16),.62,1);wminef((1.15,4.9,-.14),.62,2);wminef((.1,6.9,-.12),.62,.5)
    R=random.Random(5);m=ph('#9a8058','coast_sand_01',2,.98,0)
    for i in range(150):a=R.random()*6.28;r=R.uniform(.56,.86);b=R.choice(((.08,2.9),(-1.05,4.5),(1.15,4.9)));s=R.uniform(.006,.022);bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=s,location=(b[0]+r*cos(a),b[1]+r*sin(a),s*.3));bpy.context.object.data.materials.append(m)
def s_fort():
    wground();random.seed(2);wwall(-2.6,2.2,7.2,5);wwall(-3.2,-2.5,7.6,4,1.4);wmdl('iflak',(.3,10.6,0),(0,0,.35),4.6,stand=True);whedgehog((2.05,6.2,.55),.62);whedgehog((-2.3,6.0,.5),.55)
def s_dome():
    wground();g=(-1.6,12,0);wmdl('aegis_il',g,(0,0,.75),6.4,stand=True)
    for i,(u,v)in enumerate(((.15,.72),(.52,.48),(.74,.10))):
        q=wat(u,v,12+i);a=Vector((-1.2,12,2.7));h=(a+q)/2+UP*(1.1-.2*i);P_=[a.lerp(h,t).lerp(h.lerp(q,t),t)for t in[k/10 for k in range(11)]];wtrail(P_[::-1],.07,.26,30,.9,.75,tint=(1,.80,.58));d=(P_[-1]-P_[-3]).normalized();wflame(q,q-d*.8,.11,1.6);wlight(q,120,.3);wgrp(lambda:wrocket(3,.11,wWHT,wDG,False,True,.2),q+d*.3,(-math.asin(d.z),0,math.atan2(d.x,-d.y)),.75)
    wblast(wat(-.55,.74,20),.9,4,'b',False,1.3,.4);wlight((-1,11,3),220,.4)
def s_ambush():
    wground();random.seed(4)
    for x,y,s in((1.55,5.2,.85),(2.3,6.3,1.3),(-2.5,6.0,.9)):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=5,radius=s,location=(x,y,s*.25));o=bpy.context.object;t=bpy.data.textures.new('c','VORONOI');t.noise_scale=.7;d=o.modifiers.new('d','DISPLACE');d.texture=t;d.strength=.5*s;o.data.materials.append(ph('#8f7a5c','cliff_side_Diffuse'if 0 else'coast_sand_01',1.2,.95,0,.6))
    wsoldier(-.55,4.7,.25,'aim');wsoldier(.75,6.1,-.1,'aim');wsoldier(-1.5,7.3,.3,'low');wsoldier(.05,8.6,.05,'low')
def s_tunnel():
    wground();wmdl('rtunnel',(.15,8.6,0),(0,0,.35),5.4,stand=True);wsoldier(-1.35,5.9,.35,'low');wsoldier(1.55,6.6,-.35,'aim');wdusty(-.1,-.25,9.6,1.5,34)
def s_rally():
    wground();wmdl('mauler_cn',(1.2,13.2,0),(0,0,.35),9.6,stand=True,bolts=True);wmdl('mauler_cn',(-4.2,20,0),(0,0,.35),9.6,stand=True);[wdusty(u,v,d,r,26+i*3)for i,(u,v,d,r)in enumerate(((-.55,-.05,22,3.0),(.75,.0,17,2.6),(.35,.1,19,2.4),(.95,-.1,16,2)))];wsoldier(-1.75,7.2,.2,'low');wsoldier(-.75,9.0,.25,'low');wsoldier(-2.9,9.6,.15,'low')
def s_arty():
    wground();wmdl('siege_ru',(1.5,13.5,0),(0,0,-.95),9.5,stand=True,bolts=True);q=wat(-.72,.30,10.0);wpuff('b',3,q,1.25,.4,1.6);wpuff('a',6,q+T_*.3+RT*-.3,1.3,2,1.3);wlight(q,900,.5);[wpuff('d',26+i*5,q+RT*(-.2+.35*i)+UP*(.1+.12*i)+T_*.6,1.1+.2*i,i*2,1,.8)for i in range(5)];[wdusty(-.5+.3*i,-.52,11.5,1.5,24+i*4)for i in range(4)]
def s_big(d=34,r=7.2,k=8,hs=(('house0',-7,26),('house1',-3.2,29),('house0',5.5,27),('tower',8.6,31))):
    wground();p=wat(.02,.10,d);wblast(p,r,k,'a',True,1.5,.6);wpuff('b',k+1,p-UP*r*.34+RT*r*.55,r*1.1,1,1.3);wpuff('b',k+3,p-UP*r*.36-RT*r*.6,r*1.1,3,1.2)
    for n,x,y in hs:wmdl(n,(x,y,0),(0,0,x),4.6,stand=True)
    for i in range(7):wdusty(-.9+.3*i,-.22,d-4,3.4,20+i*3)
def s_rows(planes,n=5,near=15):
    for m,u,v,d,rt,sz in planes:wmdl(m,wat(u,v,d),rt,sz)
    for m,u,v,d,rt,sz in planes:
        for i in range(3):wgrp(lambda:wbomb(3,.25,wOLV),wat(u+.08+.07*i,v-.20-.17*i,d-.6),(.5+.25*i,0,rt[2]),1.0)
    wground()
    for i in range(n):d=near+i*4.2;p=wat(.62-.34*i*(1-.02*i),-.50+.10*i,d);p.z=max(p.z,.6);wblast(p,2.0,(5,7,9,12,16,20)[i],'ab'[i%2],i>1,1.3)
def s_launch(truck,yaw,u=-.2,d=14,sz=9,L=5.2,r=.30,body=None,tip=None,n=1,top=.45,up=.1,lean=.06,cone=.26):
    wground()
    if truck:g=wat(u+.35,-.5,d+1.5);g.z=0;wmdl(truck,g,(0,0,yaw),sz,stand=True)
    for i in range(n):
        q=wat(u+i*.42*(1 if n<3 else .9)-(0 if n<3 else .25),top-.22*i,d+i*1.5);rt=(-pi/2+lean,0,.5);wfly(lambda:wrocket(6,.34*r/.3,body or wOLV,tip,True,True,cone),q,rt,L,2.2,.36,None);b=q-Vector((0,0,L/2+1.2));g=Vector((b.x-.15,b.y,.4));wsmokeline(b,g,.42,.95,20);[wpuff('d',24+j*3,g+RT*(j-3.5)*.72+UP*(.15+.1*(j%3))-T_*.3,1.55,j*1.9,1.15,.92)for j in range(8)];wlight(b,1500,.6)
def wstrikeair(pl,pr,ps,mis,mr,ms,pa=(.05,.42,12),ma=(-.05,-.28,9),fl=.6,fr=.09,tr=True):
    wmdl(pl,wat(*pa),pr,ps);p=wat(*ma);wfly(mis,p,mr,ms,fl,fr,p-wnose(mr)*6+UP*.35 if tr else None,.28,26)
wTD=(-1,-.45,.95)
def s_df():
    c=wat(-.02,.02,7);rt=(.22,.30,.80);d=wnose(rt);wgrp(wglide,c,rt,3.9);[wpuff('a',3,c+d*(1.72-.05*i)+UP*(-.05*i),.34+.20*i,i*2,3.2-.6*i,.80-.10*i,tint=(1,.62-.06*i,.22))for i in range(4)];wtrail([c-d*1.5,c-d*4,c-d*7+UP*.3],.22,.55,22,.7,1.2,tint=(1,.72,.42));wlight(c+d*2,260,.4)
SC={
'recon':lambda:(wmdl('falcon',wat(.0,.05,8.0),(.08,-.42,.80),6.4),),
'airborne':lambda:(wmdl('cargo',wat(-.30,.62,26),(0,.1,1.15),15),wpara(.30,.10,11,1.15),wpara(-.42,-.12,13.5),wpara(.62,.55,17),wpara(.02,-.48,16),wpara(-.05,.42,20,.9)),
'cnair':lambda:(wmdl('cargo',wat(.12,.52,17),(-.05,.25,-.85),12),wpara(-.50,.05,13),wpara(.10,-.38,12,1.05),wpara(.62,-.05,15),wpara(-.62,.70,24)),
'vdv':lambda:(wmdl('cargo',wat(.30,.66,24),(0,-.15,-1.2),14),wpara(-.10,-.02,9,1.35,'conscript'),wpara(.62,-.18,13),wpara(-.66,.34,15),wpara(-.55,-.52,17)),
'airstrike':lambda:wsky_bombs('jet_us',(-.05,.35,.75)),'airstrike_gr':lambda:wsky_bombs('jet_tr',(-.05,.35,.75)),'airstrike_il':lambda:wsky_bombs('jet_us',(-.05,-.35,-.75),at_=(.0,.42,11)),
'fieldfix':s_fix,'cyber':s_cyber,'gpsjam':s_gps,'funds':s_funds,'minefield':s_mine,'fortify':s_fort,'dome':s_dome,'ambush':s_ambush,'tunnelnet':s_tunnel,'rally':s_rally,'artillery':s_arty,'precision':s_precision,
'gunship':lambda:(wmdl('hornet',wat(-.05,.10,8.5),(.10,-.12,.62),6.0),wmdl('hornet',wat(.62,.58,21),(.08,0,.62),6),wmdl('hornet',wat(-.62,.66,26),(.08,0,.62),6)),
'apache':lambda:(wmdl('hornet',wat(.10,.22,9.5),(.16,.1,-.78),6.2),[wfly(lambda:wrocket(3,.09,wOLV,wBLK,False,True,.15),wat(-.42-.22*i,-.18-.20*i,8.2-.5*i),(.30,0,-.95),.8,.55,.06,wat(.02,.10,9.2),.14,16)for i in range(2)],wmdl('hornet',wat(-.62,.66,24),(.08,0,-.7),6)),
'patrol':lambda:[wmdl('falcon',wat(u,v,d),(0,-.15,.85),4.8)for u,v,d in((-.08,-.12,8.8),(.52,.50,15),(-.60,.60,18))],
'switchblade':lambda:(wgrp(wswitchb,wat(-.02,.08,7),(.30,.15,.72),3.3),wgrp(wswitchb,wat(.60,.62,15),(.25,0,.72),3.3)),
'lancet':lambda:(wgrp(wlancet,wat(.0,.12,7),(.42,.2,.85),3.2),),
'droneraid':lambda:[wgrp(wquadc,wat(u,v,d),(.20,0,r),1.9)for u,v,d,r in((-.05,-.12,4.9,.35),(.55,.48,8.5,.2),(-.58,.55,10,.5),(.05,.78,14,.2))],
'cnswarm':lambda:[wgrp(lambda:wshahed(wGREY)if 0 else wquadc(False),wat(u,v,d),(.22,0,.3+.1*u),1.7)for u,v,d in((-.35,-.30,6.2),(.38,-.05,7),(-.05,.32,8.6),(-.70,.28,10),(.74,.46,10.5),(.28,.68,12),(-.36,.70,12.5),(.02,-.68,9.5),(.72,-.52,10),(-.76,-.62,12),(-.05,.9,16),(.55,.88,17))],
'shahed':lambda:(wgrp(wshahed,wat(-.05,-.06,6.0),(.95,-.25,.70),3.4),wgrp(wshahed,wat(.60,.60,12),(.95,-.25,.70),3.4),wgrp(wshahed,wat(-.60,.64,15),(.95,-.25,.70),3.4)),
'harop':lambda:(wgrp(wharop,wat(.0,.06,6.6),(.55,-.25,-.75),3.7),),
'tomahawk':lambda:(wfly(lambda:wcruise('tom'),wat(-.02,.10,7.2),(-.03,.22,.98),4.3,0),),
'som':lambda:wstrikeair('jet_tr',(0,-.3,.95),5.8,lambda:wcruise('som'),(.06,-.2,.95),3.5,fl=0,tr=False),
'scalp':lambda:wstrikeair('jet_gr',(0,.3,-.95),5.8,lambda:wcruise('scalp'),(.06,.2,-.95),3.5,ma=(.05,-.28,9),fl=0,tr=False),
'rampage':lambda:wstrikeair('jet_us',(0,.3,-.85),5.6,lambda:wrocket(5,.17,wSAND,wWHT,False,True,.28),(.16,0,-.95),3.0,pa=(.28,.46,12.5),ma=(-.25,-.30,9)),
'mop':lambda:(wmdl('b2',wat(0,.44,15),(-.12,.10,.35),9.6),wgrp(lambda:wbomb(6,.42,wGREY),wat(.06,-.34,9),(.95,0,.55),3.9)),
'bunker':lambda:(wground(),box(wat(.15,-.44,15)*1,(9,5,1.5),ph('#8c8a80','concrete_wall_005',.3,.9,0),.08),box(wat(.15,-.44,15)+Vector((0,-2.6,-.15)),(2.2,.3,1.1),wBLK,.02),wblast(wat(.30,-.12,15),1.6,6),[wgrp(lambda:wbomb(6,.36,wOLV),wat(-.30,.38,9.5),(.98,0,.9),3.7)]),
'rocketstorm':lambda:wbattery('stormrack',0,-1.2,(-1,-.35,.95),6,u=(.45,-.45),d=15,size=9),
'trlg':lambda:wbattery('rockettruck_tr',0,1.2,(1,-.35,.95),3,u=(-.42,-.45),d=15,size=9.5,L=2.2,step=.8),
'mlrs':lambda:wbattery('rockettruck_gr',0,-1.2,(-1,-.25,1.0),3,u=(.45,-.45),d=13,size=7.4,L=2.0,step=.85),
'salvo':lambda:wbattery('rockettruck_tr',0,-1.2,(-1,-.30,.80),5,u=(.50,-.45),d=15,size=9.5,L=1.5,step=.6),
'df17':lambda:s_df(),
'kinzhal':lambda:wstrikeair('jet_ru',(-.1,.3,.85),6.6,lambda:wrocket(7,.42,wWHT,wDG,True,True,.3),(-.12,0,.85),4.0,pa=(-.06,.48,13),ma=(.0,-.26,9),fl=1.2,fr=.2),
'fattah':lambda:wfly(lambda:wrocket(8,.46,wWHT,wDG,True,True,.42),wat(-.04,.20,9),(-1.0,0,.7),5.0,1.9,.30,wat(.55,-1.05,11),.62,30),
'iskander':lambda:s_launch('aegis_ru',.7,body=wOLV,tip=wOLD),
'bora':lambda:s_launch('rockettruck_tr',-.75,u=.18,body=wSAND,tip=wWHT,L=4.8),
'zolfaghar':lambda:s_launch(None,0,u=-.38,n=2,body=wSAND,tip=wOLD,d=14,L=5.4,top=.45,cone=.34),
'ballistic':lambda:s_launch(None,0,u=-.45,n=4,body=wWHT,tip=wRED,d=15,L=5.0,top=.62,cone=.24),
'thermobaric':lambda:s_big(),
'thunder':lambda:(wground(),[wblast(Vector((-4.6+i*2.05,13+i*3.2,1.1)),1.75,(4,6,8,10,14)[i],'ab'[i%2],i>1)for i in range(5)],[wdusty(-.8+.3*i,-.42,12,1.4,22+3*i)for i in range(6)]),
'carpet':lambda:s_rows([('jet_ru',-.05,.60,20,(0,0,.9),7),('jet_ru',.55,.74,27,(0,0,.9),7)]),
'rafale':lambda:s_rows([('jet_gr',-.12,.56,14,(0,-.2,.9),5.6)]),
'akinci':lambda:s_rows([('falcon',-.22,.52,12,(0,-.15,.85),5.4),('jet_tr',.56,.70,22,(0,0,.85),5.8)]),
'commandos':lambda:(wground(),wmdl('skylift',wat(.05,.55,17),(0,0,.85),10),[(rod(wat(u,.42,15.5),wat(u+.02,-.62,15.5),.03,wBLK,6),wmdl('commando',wat(u+.01,v,15.4),(0,0,u*4+.5),1.9))for u,v in((-.20,-.02),(.02,-.34),(.25,.10))],[wdusty(-.8+.32*i,-.58,14,1.9,26+i*3)for i in range(6)]),
'jammer':lambda:(wground(),wmdl('ewar',(.2,12.5,0),(0,0,.75),8.6,stand=True,bolts=True)),
}
