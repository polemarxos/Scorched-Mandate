# soldiers next to the vehicle: the figures of the game before they are made small
def _men():
    src=open('bake_old.py').read();a=src.index("def rifleman");b=src.index("def rocketeer");c=src.index("def patch");d_=src.index("def rocketeer");exec(src[a:c],globals());
    p=HP();cl='denim_fabric';cm=[COL[1],COL[2]]if pat else[COL[1],COL[0]];p.a=ph(COL[0],cl,7,.9,0,.3,cm+[COL[2]]if pat else(COL[1],'#c0ab84',COL[1]),8,.15);p.b=ph(COL[1]if not pat else COL[0],cl,8,.88,0,.35);p.k=ph('#1b1c1e','rubberized_track',9,.55,0,.2);p.s=ph('#5c6064','metal_plate_02',4,.35,.9,.1);p.acc=p.b;p.lens=glass();p.g=p.lens
    sk=skin('#a97b58');M_=dict(skin=sk,coat=p.a,pants=p.a,boot=ph('#4a3a28',cl,6,.85),sole=mat('#17181a',.8),glove=ph('#3a372f',cl,8,.9),mask=ph('#4b4636',cl,9,.95),web=ph(COL[1]if not pat else'#4a4a34',cl,8,.92),shell=ph(COL[0],cl,8,.85,0,.3,cm+[COL[2]]if pat else None,8),net=ph(COL[1],cl,8,.95),wood=mat('#6e4526',.6))
    global patch
    def patch(f,p):pass
    globals()['patch']=patch;old=AIM.copy()
    for x,y,rz,pose,*zz in K['men']:
        a=set(S.objects);AIM.clear();AIM.update(old if pose=='aim'else LOW);rf=globals()['rifleman'];gp_=globals()['place']
        if pose!='aim':globals()['place']=lambda fn,loc,rot:gp_(fn,(-.15,-.27,1.05),(-.32,0,.72))
        rf(p,M_);globals()['place']=gp_;bpy.context.view_layer.update();e=bpy.data.objects.new('e',None);S.collection.objects.link(e)
        for o in S.objects:
            if o not in a and o.parent is None and o!=e:o.parent=e
        e.location=(x,y,zz[0]+K.get('z',0) if zz else 0);e.rotation_euler=(0,0,rz);e.scale=(1.05,)*3
    AIM.clear();AIM.update(old)
_men()
