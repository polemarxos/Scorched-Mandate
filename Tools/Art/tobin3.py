# models2.js + nature.js + people2.js + rig.pkl -> models.bytes
import json,base64,struct,sys,pickle,numpy as np
M=json.loads(open('page/models2.js').read()[len('window.MODELS='):-1]);N=json.load(open('page/nature.js'));[M.pop(k,0)for k in('fir','oak','ruin','conscript','irocket','commando')];M.update(N);M.update(json.load(open('page/people2.js')));RG=pickle.load(open('page/rig.pkl','rb'))
o=bytearray(struct.pack('<i',len(M)));t=0
for k,m in M.items():
    o+=bytes([len(k)])+k.encode()+struct.pack('<fB',m['s'],len(m['p']))
    for q,p in m['p'].items():
        d={c:base64.b64decode(p[c])for c in'PNCXYF'};nv=len(d['P'])//6;w=2 if nv<65535 else 4;nf=len(d['F'])//w;r=RG.get(k,{}).get(q)
        o+=bytes([len(q)])+q.encode()+struct.pack('<fffiiBB',*p['v'],nv,nf,w,2 if'B'in p else 1 if r else 0)+d['P']+d['N']+d['C']+d['X']+d['Y']+d['F'];t+=nf//3
        if'B'in p:o+=struct.pack('<BH',p['nb'],p['nf'])+b''.join(base64.b64decode(p[c])for c in'IWB')
        elif r:o+=struct.pack('<H',len(r[1]))+r[1].tobytes()+r[0].tobytes()
open(sys.argv[1],'wb').write(o);print(len(M),'models',t,'tris',len(o)//1024,'KB')
