import math,random
N=dict(us=0,cn=1,ru=2,tr=3,gr=4,ir=5,il=6)
def w(n,body): open(n+'.txt','w').write(body.strip()+'\n')
def mp(*c): return 'map cross 0 '+' '.join(f'{N[x]}:{i}' for i,x in enumerate(c))+'\n'
def both(n,body,h,v):
    for p,(d,cams) in (('h',h),('k',v)): w(p+n,body+f'film {d}\n'+''.join('cam '+c+'\n' for c in cams))
# China builds
both('02',mp('cn','ru','us','il')+'''b fac ifactory 0 42 158 .1
b pw ipower 0 44 171
u d1 dozer 0 48.5 163 230
u d2 dozer 0 35 161 160
u t1 goliath 0 38 177 120
u t2 goliath 0 32 180 120
u tr itruck 0 54 168 270
at 0 move tr 38 167
grow fac .25 .9
pre .5
''',(3.6,['0 35 168.5 35 -26 -14','3.6 34.5 169 29 -10 -14']),(2.6,['0 30.5 168 42 -24 -14','2.6 29.5 168.5 37 -12 -14']))
# Turkey on the road
both('03',mp('tr','ru','us','il')+'''u t0 goliath 0 50 142 45
u t1 goliath 0 45 146 45
u t2 mauler 0 47 150 45
u t3 mauler 0 41 150 45
u t5 apc 0 38 154 45
u t6 guntruck 0 43 155 45
at 0 group t* 92 104
pre 2
follow t0
''',(4,['0 -.5 .8 12 112 1','4 -2.4 2 15.5 138 -4']),(3,['0 -1 1 16 116 -10','3 -2.5 2.5 20 134 -14']))
# USA against China
both('05',mp('us','cn','ru','il')+'''u a0 goliath 0 77 150 90 8
u a1 goliath 0 74 156 90 8
u a2 mauler 0 70 146 90 8
u a3 mauler 0 68 151 90 8
u v valkyrie 0 80 145 90 8
row i conscript 0 79 152.5 90 4 .5 1.5 5
u b0 goliath 1 97 148 270 .55
u b1 mauler 1 99 154 270 .8
u b2 goliath 1 102 143 270 1.2
u b3 mauler 1 103 151 270 1.5
u b4 apc 1 96 158 270 .9
row j conscript 1 94 146 270 5 .5 1.5 1.5
at -.4 attack a0 b0
at -.2 attack b3 a0
at .1 attack b1 a1
at .2 attack v b2
at .5 attack a1 b1
at .6 attack i* j*
at 1 attack j* a*
at 1.1 attack a2 b2
at 1.5 attack b2 a2
at 1.7 attack a3 b0
pre .8
''',(4.2,['0 82.5 150 22 -64 -12','4.2 86 149.5 25 -44 -13']),(3.2,['0 82 151 27 -70 -12','3.2 85 151 30 -56 -12']))
# Iran fires
both('06',mp('ir','cn','ru','us')+'''neutral 62 160 12
row r rockettruck 0 70 142 90 3 1 7 4
u z zagros 0 74 160 90 4
u f0 goliath 1 108 146 200 40
u f1 goliath 1 110 152 200 40
u f2 mauler 1 108 158 200 40
at .1 attack r* f*
at 0 attack z f1
pre .6
''',(3.6,['0 76 153 24 48 -12','3.6 77 153 27 30 -14']),(2.8,['0 73 155 36 62 -12','2.8 74 155 39 48 -14']))
# Russia against Turkey
both('07',mp('ru','tr','us','il')+'''u l leviathan 0 78 151 75 8
u a0 behemoth 0 74 143 80 8
u a1 mauler 0 73 158 80 8
row i conscript 0 82 156 80 4 1 1.5 5
u b0 goliath 1 98 146 260 .5
u b1 goliath 1 100 153 260 .6
u b2 mauler 1 97 159 260 .6
at -.8 attack l b0
at -.5 attack a0 b1
at 0 attack a1 b2
at .2 attack i* b2
at .6 attack b* l
at .9 boom 98 146 1.5
at 1.9 boom 100 153 1.7
pre 1
''',(3.8,['0 82 151 23 -46 -12','3.8 85 151 22 -24 -12']),(3,['0 81 151 31 -62 -12','3 84 151 31 -46 -12']))
# Israel shoots rockets down
both('08',mp('il','cn','us','ru')+'''u k sentinel 0 82 152 60 8
u h rampart 0 74 148 60 8
u e aegis 0 86 160 60 5
row i conscript 0 77 158 60 4 1.5 1 8
row r rockettruck 1 112 128 225 4 5 4
at -.4 attack r* k
pre 1
''',(4,['0 83 152 23 -40 -12','4 83 152 19 -14 -10']),(3.2,['0 82.5 152 29 -42 -12','3.2 82.5 152 25 -24 -10']))
# all seven, everyone against everyone
order=['gr','cn','tr','us','ir','ru','il']; star=dict(gr='kerberos',us='stormrack',cn='colossus',ru='leviathan',tr='hive',ir='longbow',il='sentinel'); star['us']='valkyrie'
fac=dict(us=['goliath','mauler','hornet'],cn=['goliath','stormrack','goliath'],ru=['behemoth','mauler','hornet'],tr=['goliath','mauler','guntruck'],gr=['goliath','mauler','hornet'],ir=['mauler','rockettruck','guntruck'],il=['rampart','goliath','mauler'])
cx,cz=128,128; L='map ring 0 '+' '.join(f'{N[x]}:{i}' for i,x in enumerate(order))+'\nneutral 128 128 40\nprops 128 128 30\n'
for i,x in enumerate(order):
    th=math.radians(i*360/7+8); hd=math.degrees(th)+180
    def P(r,s): return cx+math.sin(th)*r+math.cos(th)*s,cz+math.cos(th)*r-math.sin(th)*s
    def U(n,k,r,s,hp):
        global L
        X,Z=P(r,s); L+=f'u {n} {k} {i} {X:.1f} {Z:.1f} {hd:.0f} {hp}\n'
    U(x+'s',star[x],27,0,4); 
    for j,(k,r,s) in enumerate(zip(fac[x],(20,20.5,25),(-4,4,8))): U(x+str(j),k,r,s,2.5)
    for j in range(4): U(x+'i'+str(j),'irocket' if j==3 else 'conscript',16.5,-3+j*2,2)
pairs=[(0,3),(1,4),(2,5),(3,6),(4,0),(5,1),(6,2)]
B=L+''.join(f'at {-1.2+.25*a:.2f} attack {order[a]}* {order[b]}*\n' for a,b in pairs)+'at 1.2 boom 126 125 1.5\nat 2.4 boom 133 130 1.8\nat 3.6 boom 122 131 1.6\npre 1.8\n'
both('09',B,(6,['0 128 130 52 -30 -12','6 128 130 46 6 -14']),(4.2,['0 128 130 72 -24 -12','4.2 128 130 66 0 -14']))
K='\n'.join(l for l in L.replace(' sentinel ',' goliath ').replace(' kerberos ',' goliath ').split('\n'))+''.join(f'at {-2.5+.3*a:.2f} attack {order[a]}* {order[b]}*\n' for a,b in pairs)+'b silo isilo 5 150 60\nb p ipower 5 160 66\nb p2 ipower 5 140 52\nb p3 ipower 5 160 52\nat -7.4 super 5 silo 128 128\npre 8\n'
both('11',K,(6.1,['0 128 124 80 -20 -16','6.1 128 119 96 -6 -18']),(4.3,['0 128 124 92 -20 -16','4.3 128 119 104 -8 -18']))
