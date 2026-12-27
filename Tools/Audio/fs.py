import re,sys,json,urllib.request,urllib.parse,html,concurrent.futures as cf,time
UA={'User-Agent':'Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 Chrome/126 Safari/537.36'}
def get(u):return urllib.request.urlopen(urllib.request.Request(u,headers=UA),timeout=40).read()
def S(q,dmin,dmax):
    f=f'license:"Creative Commons 0" duration:[{dmin} TO {dmax}]';u='https://freesound.org/search/?'+urllib.parse.urlencode({'q':q,'f':f,'s':'Downloads (most first)'})
    t=get(u).decode('utf8','ignore');o=[]
    for m in re.finditer(r'<div[^>]*class="bw-player"[^>]*>|data-sound-id="(\d+)"[^>]*',t):
        s=t[max(0,m.start()-50):m.start()+1500];g=lambda k:(re.search(k+r'="([^"]*)"',s)or[0,''])[1];i=g('data-sound-id')
        if i and i not in[x[0]for x in o]:o.append((i,html.unescape(g('data-title')),g('data-duration')[:6],g('data-mp3'),g('data-num-downloads')))
    return o
Q=json.load(open('q.json'))
def one(k):
    q,a,b=Q[k]
    try:return k,S(q,a,b)
    except Exception as e:return k,str(e)
if __name__=='__main__':
    R=json.load(open('r.json'))if len(sys.argv)>1 else{}
    with cf.ThreadPoolExecutor(3)as X:
        for k,r in X.map(one,[k for k in Q if len(sys.argv)<2 or k in sys.argv[1:]]):
            R[k]=r;print('##',k,'' if isinstance(r,list)else r)
            for x in(r[:9]if isinstance(r,list)else[]):print('  ',x[0],x[2],x[1][:70])
    json.dump(R,open('r.json','w'))
