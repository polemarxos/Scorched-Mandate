# the photographs of the powers, ready for the interface: 192 x 192, round corners, a little more contrast. python3 pwpack.py IN OUT
import sys,glob,os
from PIL import Image,ImageDraw,ImageEnhance,ImageFilter
m=Image.new('L',(768,768),0);ImageDraw.Draw(m).rounded_rectangle((0,0,767,767),90,fill=255);m=m.resize((192,192),Image.LANCZOS)
for f in sorted(glob.glob(sys.argv[1]+'/*.png')):
    a=Image.open(f).convert('RGB');a=ImageEnhance.Color(ImageEnhance.Contrast(ImageEnhance.Brightness(a).enhance(1.06)).enhance(1.10)).enhance(1.12).resize((192,192),Image.LANCZOS).filter(ImageFilter.UnsharpMask(1.2,60,2));a.putalpha(m);a.save(f'{sys.argv[2]}/pw_{os.path.basename(f)}',optimize=True)
