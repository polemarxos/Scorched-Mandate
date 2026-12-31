import json,base64,numpy as np,sys
M=json.loads(open('page/models2.js').read()[len('window.MODELS='):-1])
print(len(M),' '.join(f"{k}:{''.join(p[0] for p in m['p'])}" for k,m in M.items()))
def comps(p,s):
    P=np.frombuffer(base64.b64decode(p['P']),'<i2').reshape(-1,3);nv=len(P);b=base64.b64decode(p['F']);F=np.frombuffer(b,'<u2' if nv<65535 else '<u4').reshape(-1,3).astype(int)
    u,inv=np.unique(P,axis=0,return_inverse=True);inv=inv.reshape(-1);par=np.arange(len(u))
    from scipy.sparse import coo_matrix;from scipy.sparse.csgraph import connected_components
    G=inv[F];e=np.r_[G[:,[0,1]],G[:,[1,2]]];n,l=connected_components(coo_matrix((np.ones(len(e)),(e[:,0],e[:,1])),shape=(len(u),)*2),directed=False)
    return P*s,l[inv],n
if __name__=='__main__':
  for k in sys.argv[1:]:
    m=M[k]
    for q,p in m['p'].items():
        P,l,n=comps(p,m['s']);Y=np.frombuffer(base64.b64decode(p['Y']),'u1').reshape(-1,4)
        print(k,q,p['v'],'verts',len(P),'comps',n)
        for c in range(min(n,400)):
            w=l==c;a=P[w].min(0);b=P[w].max(0);print('  ',w.sum(),np.round((a+b)/2,2),np.round(b-a,2),np.unique(Y[w,0]))
