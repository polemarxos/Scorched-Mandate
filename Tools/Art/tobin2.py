# models2.js -> models.bytes
import json,base64,struct,sys
M=json.loads(open('page/models2.js').read()[len('window.MODELS='):-1]);N=json.load(open('page/nature.js'));[M.pop(k,0)for k in('fir','oak','ruin')];M.update(N);o=bytearray(struct.pack('<i',len(M)));t=0
for k,m in M.items():
    o+=bytes([len(k)])+k.encode()+struct.pack('<fB',m['s'],len(m['p']))
    for q,p in m['p'].items():
        d={c:base64.b64decode(p[c])for c in'PNCXYF'};nv=len(d['P'])//6;w=2 if nv<65535 else 4;nf=len(d['F'])//w
        o+=bytes([len(q)])+q.encode()+struct.pack('<fffiiB',*p['v'],nv,nf,w)+d['P']+d['N']+d['C']+d['X']+d['Y']+d['F'];t+=nf//3
open(sys.argv[1],'wb').write(o);print(len(M),'models',t,'tris',len(o)//1024,'KB')
