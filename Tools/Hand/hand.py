# plays with a real mouse and keyboard on a virtual screen
import sys,time,subprocess,os,glob
from Xlib import display,X,XK
from Xlib.ext import xtest
D=display.Display();W,H=960,540
def mv(x,y): xtest.fake_input(D,X.MotionNotify,x=int(x),y=int(y));D.sync()
def bt(b,dn): xtest.fake_input(D,X.ButtonPress if dn else X.ButtonRelease,b);D.sync()
def click(x,y,b=1): mv(x,y);time.sleep(P);bt(b,1);time.sleep(P);bt(b,0);time.sleep(P)
def drag(a,b): mv(*a);time.sleep(P);bt(1,1);time.sleep(P);mv((a[0]+b[0])/2,(a[1]+b[1])/2);time.sleep(P);mv(*b);time.sleep(P);bt(1,0);time.sleep(P)
def key(k):
    c=D.keysym_to_keycode(XK.string_to_keysym(k));xtest.fake_input(D,X.KeyPress,c);D.sync();time.sleep(P);xtest.fake_input(D,X.KeyRelease,c);D.sync();time.sleep(P)
def shot(n): subprocess.run(['import','-window','root',OUT+'/'+n+'.png'],check=False)
def focus():
    for w in D.screen().root.query_tree().children:
        g=w.get_geometry()
        if g.width>=900: w.set_input_focus(X.RevertToParent,X.CurrentTime);D.sync();print('focus',w.get_wm_name())
OUT=sys.argv[1];P=float(sys.argv[2]);exec(open(sys.argv[3]).read())
