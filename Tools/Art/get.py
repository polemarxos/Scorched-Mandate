import json,sys,os,urllib.request,concurrent.futures as cf
def J(u):
    r=urllib.request.Request(u,headers={'User-Agent':'scorched/1'});return json.load(urllib.request.urlopen(r,timeout=60))
def D(u,p):
    if os.path.exists(p):return
    os.makedirs(os.path.dirname(p),exist_ok=True);r=urllib.request.Request(u,headers={'User-Agent':'scorched/1'});b=urllib.request.urlopen(r,timeout=120).read();open(p,'wb').write(b)
def T(n,res='1k'):
    f=J('https://api.polyhaven.com/files/'+n)
    for k,o in(('Diffuse','c'),('nor_gl','n'),('arm','a'),('Rough','r'),('Displacement','h')):
        if k in f and(o!='r' or 'arm'not in f):D(f[k][res]['jpg']['url'],f't/{n}_{o}.jpg')
    return n
def M(n,res='1k'):
    f=J('https://api.polyhaven.com/files/'+n)['gltf'][res]['gltf'];D(f['url'],f'm/{n}/{n}.gltf')
    for k,v in f['include'].items():D(v['url'],f'm/{n}/{k}')
    return n
if __name__=='__main__':
    F={'T':T,'M':M}[sys.argv[1]]
    with cf.ThreadPoolExecutor(6) as X:
        for n,q in[(n,X.submit(F,n))for n in sys.argv[2:]]:
            try:q.result()
            except Exception as e:print(n,'!',e)
