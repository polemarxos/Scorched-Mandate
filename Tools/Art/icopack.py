# βάζει τα εικονίδια στο παιχνίδι: πλακάκια για δυνάμεις και εντολές, ανάγλυφα σύμβολα για τα στοιχεία
from icosheet import tile;from PIL import Image,ImageFilter;import glob,os,io,numpy as np
D='/home/claude/scorched-mandate/Assets/Scorched/Resources/Icons/'
for p in glob.glob('ico/*.png'):tile(p).resize((160,160),3).convert('RGBA').save(D+os.path.basename(p))
import subprocess;subprocess.run(['python3','/home/claude/scorched-mandate/Tools/Art/icons_stats.py'])
for p in glob.glob(D+'s_*.png'):
    a=Image.open(p).convert('RGBA').split()[3];s=Image.new('L',(112,112));s.paste(a.resize((92,92),3),(10,10));A=np.asarray(s)/255.;h=np.asarray(s.filter(ImageFilter.GaussianBlur(3)))/255.;gy,gx=np.gradient(h);l=np.clip(.80-(gy*1.0+gx*.6)*-5.5*1,.42,1.0)*(1.0-.18*np.linspace(0,1,112)[:,None])
    o=np.asarray(s.filter(ImageFilter.MaxFilter(7)).filter(ImageFilter.GaussianBlur(1.6)))/255.;al=np.maximum(A,o*.85);c=(l*A+.02*(1-A))*255;Image.fromarray(np.dstack([c,c,c,al*255]).astype('uint8'),'RGBA').save(p)
