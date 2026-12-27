import cv2,numpy as np,sys
T=sys.argv[1];S=1024;R=np.random.default_rng(3)
rd=lambda n:cv2.imread(f't/{n}.jpg').astype('f4')/255
lin=lambda a:a**2.2
def det(n,k=1,chroma=.6):
    c=lin(cv2.resize(rd(n+'_c'),(S,S),interpolation=cv2.INTER_AREA));m=c.mean((0,1));g=c.mean(2,keepdims=True)/c.mean();d=(c/m)*chroma+g*(1-chroma);return 1+(d-1)*k
def nor(n):
    a=cv2.resize(rd(n+'_n'),(S,S),interpolation=cv2.INTER_AREA)[:,:,::-1]*2-1;return a[:,:,:2]
def rough(n):
    a=cv2.resize(rd(n+'_a'),(S,S),interpolation=cv2.INTER_AREA);return a[:,:,1],a[:,:,2]
def mirror(a):  # όταν η ραφή της φωτογραφίας δεν ταιριάζει
    h=S//2;q=cv2.resize(a,(h,h),interpolation=cv2.INTER_AREA);q=q if q.ndim==3 else q[:,:,None];b=np.concatenate([q,q[:,::-1]],1);return np.concatenate([b,b[::-1]],0)
def save(i,d,n,r):
    cv2.imwrite(f'{T}/mat{i}_c.jpg',np.clip(d*.4,0,1)**(1/2.2)*255,[1,94]);o=np.stack([r*2-1 if False else np.clip(r,0,1)*2-1,n[:,:,1],n[:,:,0]],2);cv2.imwrite(f'{T}/mat{i}_n.png',np.clip(o*.5+.5,0,1)*255)
# 0: πλάκες θωράκισης με αρμούς, πριτσίνια, γρατζουνιές
H=np.zeros((S,S),'f4');G=np.ones((S,S),'f4')
def line(x0,y0,x1,y1,w,d):
    for ox in(-S,0,S):
        for oy in(-S,0,S):cv2.line(H,(x0+ox,y0+oy),(x1+ox,y1+oy),d,w,cv2.LINE_AA)
rects=[(0,0,S,S)];out=[]
while rects:
    x,y,w,h=rects.pop()
    if max(w,h)<330 or(max(w,h)<560 and R.random()<.3):out.append((x,y,w,h));continue
    f=R.uniform(.35,.65)
    if w>h:q=int(w*f);rects+=[(x,y,q,h),(x+q,y,w-q,h)]
    else:q=int(h*f);rects+=[(x,y,w,q),(x,y+q,w,h-q)]
tone=np.zeros((S,S),'f4')
for x,y,w,h in out:
    line(x,y,x+w,y,5,-1.);line(x,y,x,y+h,5,-1.);tone[y:y+h,x:x+w]=R.uniform(-.07,.07)
    if R.random()<.75:
        st=46
        for k in range(24,w-16,st):[cv2.circle(H,(x+k,yy),5,.9,-1,cv2.LINE_AA)for yy in(y+17,y+h-17)]
        for k in range(24,h-16,st):[cv2.circle(H,(xx,y+k),5,.9,-1,cv2.LINE_AA)for xx in(x+17,x+w-17)]
    if R.random()<.45 and w>200 and h>200:cx,cy=x+w//2,y+h//2;q=int(min(w,h)*.22);cv2.rectangle(H,(cx-q,cy-q),(cx+q,cy+q),-.8,4,cv2.LINE_AA);[cv2.circle(H,(cx+a*(q-14),cy+b*(q-14)),4,.8,-1,cv2.LINE_AA)for a in(-1,1)for b in(-1,1)]
H=cv2.GaussianBlur(H,(0,0),1.1);ln=cv2.GaussianBlur((H<-.3).astype('f4'),(0,0),7);gx=np.roll(H,-1,1)-np.roll(H,1,1);gy=np.roll(H,-1,0)-np.roll(H,1,0);n=np.stack([-gx*1.1,gy*1.1],2)
sc=np.zeros((S,S),'f4')
for _ in range(260):
    a=R.uniform(0,6.28);l=R.uniform(10,90);x,y=R.integers(0,S,2);cv2.line(sc,(int(x),int(y)),(int(x+l*np.cos(a)),int(y+l*np.sin(a))),float(R.uniform(.2,1)),1,cv2.LINE_AA)
d=det('green_metal_rust',.8,.35);d=d*(1+tone[:,:,None])*(1-.45*np.clip(-H,0,1))[:,:,None]*(1-.28*ln)[:,:,None]+sc[:,:,None]*.35;rr,_=rough('green_metal_rust');save(0,d,n+nor('green_metal_rust')*.7,np.clip(rr*.9-sc*.2+ln*.1,0,1))
save(1,det('metal_plate_02',.9),nor('metal_plate_02'),rough('metal_plate_02')[0])
save(2,det('rubberized_track',1,.1),nor('rubberized_track'),np.full((S,S),.9,'f4'))
save(3,det('concrete_wall_005',1.25),nor('concrete_wall_005')*1.2,rough('concrete_wall_005')[0])
save(4,det('corrugated_iron_02',1.1),nor('corrugated_iron_02')*1.5,rough('corrugated_iron_02')[0])
a=rd('denim_fabric_c')[60:440,60:440] if False else rd('denim_fabric_c')
c=lin(a[60:360,60:360]) ;c=cv2.resize(c,(S,S));g=c.mean(2,keepdims=True)/c.mean();save(5,mirror(np.repeat(1+(g-1)*1.4,3,2)),np.zeros((S,S,2),'f4'),np.full((S,S),.95,'f4'))
save(6,det('worn_plaster_wall',1.),nor('worn_plaster_wall')*1.2,rough('worn_plaster_wall')[0])
save(7,det('wood_planks_grey',1.2,.4),nor('wood_planks_grey')*1.2,rough('wood_planks_grey')[0])
save(8,det('rock_face_03',1.15,.5),nor('rock_face_03')*1.3,rough('rock_face_03')[0])
for a,b in(('coast_sand_01','d0'),('gravel_ground_01','d1'),('dry_mud_field_001','d2'),('aerial_asphalt_01','con0'),('concrete_floor_worn_001','x'),('mud_cracked_dry_03','d3')):
    if b in('d0','d1','d2','d3'):cv2.imwrite(f'{T}/{b}_c.jpg',rd(a+'_c')*255,[1,93]);cv2.imwrite(f'{T}/{b}_n.jpg',rd(a+'_n')*255,[1,94])
