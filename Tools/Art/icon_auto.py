# the button for automatic purchases: the ammunition truck inside two green arrows that chase each other
from PIL import Image,ImageDraw,ImageFilter;import math,sys
D='/home/claude/scorched-mandate/Assets/Scorched/Resources/Icons/';S=640
b=Image.open(D+sys.argv[1]).convert('RGBA').resize((S,S),3);v=Image.new('RGBA',(S,S),(0,0,0,70));v.putalpha(v.split()[3]);b=Image.alpha_composite(b,v)
def arrows(col,w,d=0):
    L=Image.new('RGBA',(S,S),(0,0,0,0));g=ImageDraw.Draw(L);R=236;c=S/2+d
    for k in(0,180):
        g.arc((c-R,c-R,c+R,c+R),k+200,k+330,fill=col,width=w);a=math.radians(k+334);x=c+(R-w/2)*math.cos(a);y=c+(R-w/2)*math.sin(a);t=a+math.pi/2;h=w*1.45
        g.polygon([(x+math.cos(t)*h*1.25,y+math.sin(t)*h*1.25),(x+math.cos(a)*h,y+math.sin(a)*h),(x-math.cos(a)*h,y-math.sin(a)*h)],fill=col)
    return L
b=Image.alpha_composite(b,arrows((0,0,0,230),62,5).filter(ImageFilter.GaussianBlur(9)));b=Image.alpha_composite(b,arrows((120,225,90,255),42));b.resize((160,160),3).save(D+'abuy.png')
