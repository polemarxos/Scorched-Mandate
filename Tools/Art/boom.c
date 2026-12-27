// εκρήξεις και καπνός: ομίχλη από θόρυβο, με φως από πάνω αριστερά. gcc -O3 -march=native -ffast-math -fopenmp boom.c -lm
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
#include <string.h>
static unsigned h3(int x,int y,int z){unsigned h=x*374761393u+y*668265263u+z*2147483647u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}
static inline float gr(unsigned h,float x,float y,float z){h&=15;float u=h<8?x:y,v=h<4?y:(h==12||h==14)?x:z;return((h&1)?-u:u)+((h&2)?-v:v);}
static float vn(float x,float y,float z){int i=floorf(x),j=floorf(y),k=floorf(z);float a=x-i,b=y-j,c=z-k;float A=a*a*a*(a*(a*6-15)+10),B=b*b*b*(b*(b*6-15)+10),C=c*c*c*(c*(c*6-15)+10);float r=0;for(int q=0;q<8;q++){int p=q&1,l=(q>>1)&1,m=q>>2;r+=(p?A:1-A)*(l?B:1-B)*(m?C:1-C)*gr(h3(i+p,j+l,k+m),a-p,b-l,c-m);}return r;}
static float fbm(float x,float y,float z,int o){float r=0,a=.5,t=0;for(int i=0;i<o;i++){float n=vn(x,y,z);r+=a*(1-1.7f*fabsf(n));t+=a;a*=.52;float X=.36f*x+.48f*y-.8f*z,Y=-.8f*x+.6f*y,Z=.48f*x+.64f*y+.6f*z;x=X*2.07f+1.7f;y=Y*2.07f+9.2f;z=Z*2.07f+3.1f;}return r/t;}
typedef struct{float R,sd,rise,thr,fr;int oct,kind;float heat;}Q;
static float den(Q*q,float x,float y,float z,int o){float yy=y-q->rise;float r=sqrtf(x*x+yy*yy*1.05f+z*z)/q->R;if(r>1.25f)return 0;float n=fbm(x*q->fr+q->sd,yy*q->fr-q->sd*.7f-q->rise*.8f,z*q->fr+q->sd*1.3f,o);float d=(1-r)*1.25f+(n-.70f)*2.5f-q->thr;return d<0?0:d>.35f?1:d/.35f;}
static void tile(float*im,int W,int ox,int oy,int S,Q q,int steps){
#pragma omp parallel for schedule(dynamic)
 for(int j=0;j<S;j++)for(int i=0;i<S;i++){float x=((i+.5f)/S-.5f)*2,y=-((j+.5f)/S-.5f)*2,T=1,L[3]={0},ds=2.f/steps;for(int s=0;s<steps&&T>.01f;s++){float z=1-(s+.5f)*ds;float d=den(&q,x,y,z,q.oct);if(d<=0)continue;float sh=0;for(int k=1;k<=6;k++){float u=k*.075f;sh+=den(&q,x-.45f*u,y+.8f*u,z+.4f*u,3)*.075f;}
   float lit=expf(-sh*7.5f),am=.5f+.5f*(y-q.rise)/q.R;float ex=1-expf(-d*ds*17);float c[3];float g=q.kind==1?.13f:.62f;float a0=.16f+.2f*am;c[0]=g*(lit*1.05f+a0);c[1]=g*(lit*.98f+a0*1.02f);c[2]=g*(lit*.9f+a0*1.1f);
   if(q.heat>0){float r=sqrtf(x*x+(y-q.rise)*(y-q.rise)+z*z)/q.R;float n=fbm(x*q.fr*1.3f+5+q.sd,y*q.fr*1.3f-q.rise*2,z*q.fr*1.3f,4);float t=q.heat*1.55f-r*.55f*(1.2f-q.heat*.4f)+(.66f-n)*2.1f*(1.15f-q.heat*.5f)+(d<.5f?.1f:-.05f);t=t<0?0:t>1.25f?1.25f:t;c[0]+=7.5f*powf(t,1.6f);c[1]+=4.1f*powf(t,2.9f);c[2]+=1.7f*powf(t,5.f);}
   for(int k=0;k<3;k++)L[k]+=T*ex*c[k];T*=1-ex;}
  float a=1-T,e=fmaxf(fabsf(x),fabsf(y));e=e>.9f?(1-e)/.1f:1;float*p=im+4*((oy+j)*W+ox+i);for(int k=0;k<3;k++)p[k]=a>1e-3f?L[k]/a:0;p[3]=a*e;}}
int main(int c,char**v){int W=2048;float*im=calloc(W*W*4,4);
 for(int f=0;f<64;f++){float t=f/63.f;Q q;q.R=.30f+.52f*(1-powf(1-t,2.6f));q.sd=11.3f;q.rise=-.08f+.2f*t;q.thr=.04f+.62f*powf(t,2.1f);q.fr=2.6f-.5f*t;q.oct=5;q.kind=1;q.heat=t<.62f?powf(1-t/.62f,.85f):0;tile(im,W,(f%8)*128,(f/8)*128,128,q,56);}
 for(int f=0;f<64;f++){float t=f/63.f;Q q;q.R=.26f+.55f*(1-powf(1-t,2.2f));q.sd=47.9f;q.rise=-.1f+.24f*t;q.thr=.06f+.6f*powf(t,2.f);q.fr=3.1f-.7f*t;q.oct=5;q.kind=1;q.heat=t<.5f?powf(1-t/.5f,.8f):0;tile(im,W,1024+(f%8)*128,(f/8)*128,128,q,56);}
 for(int f=0;f<8;f++){Q q={.82f,f*13.7f+2,0,.1f,2.1f,5,0,0};tile(im,W,(f%4)*256,1024+(f/4)*256,256,q,80);}
 for(int f=0;f<8;f++){Q q={.86f,f*9.1f+70,0,.34f,2.5f,5,1,.66f};tile(im,W,1024+(f%4)*256,1024+(f/4)*256,256,q,80);}
 unsigned char*o=malloc(W*W*4);for(int i=0;i<W*W;i++){float m=((i/W)<1024||(i%W)>=1024)?8:1.2f;for(int k=0;k<3;k++){float x=im[i*4+k]/m;x=x>1?1:x;o[i*4+k]=powf(x,1/2.2f)*255+.5f;}float a=im[i*4+3];o[i*4+3]=(a<0?0:a>1?1:a)*255+.5f;}
 FILE*fp=fopen(v[1],"wb");fwrite(o,1,W*W*4,fp);fclose(fp);}
