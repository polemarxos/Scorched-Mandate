import glob,os,sys
from PIL import Image,ImageDraw,ImageFilter
import numpy as np
S=192
y,x=np.mgrid[0:S,0:S]/(S-1.)*2-1;r=np.clip(np.sqrt(x*x+(y+.15)**2)/1.35,0,1)[...,None]
bg=(np.array([74,68,54])*(1-r)+np.array([20,18,13])*r).astype('uint8')
def tile(p):
    m=Image.open(p).convert('RGBA');c=Image.fromarray(bg,'RGB').convert('RGBA');sh=Image.new('RGBA',(S,S),(0,0,0,0));sh.putalpha(m.split()[3].filter(ImageFilter.GaussianBlur(5)).point(lambda v:int(v*.6)));k=Image.new('RGBA',(S,S),(0,0,0,0));k.paste(sh,(4,7));c.alpha_composite(k);c.alpha_composite(m);return c.convert('RGB')
if __name__=='__main__':
    f=sorted(glob.glob('ico/*.png'));n=8;c=Image.new('RGB',(200*n,220*((len(f)+n-1)//n)),(35,36,34));d=ImageDraw.Draw(c)
    for i,p in enumerate(f):c.paste(tile(p),(i%n*200+4,i//n*220+4));d.text((i%n*200+8,i//n*220+200),os.path.basename(p),fill='white')
    c.save('/tmp/ico.png')
