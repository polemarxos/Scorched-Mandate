// explosions as a small fluid simulation: hot gas rises, rolls up and cools to smoke. gcc -O3 -march=native -ffast-math -fopenmp sim.c -lm -o sim ; ./sim SEED KIND OUT
// every frame is ray marched with its own shadow. Output: float32 RGBA, 64 frames of S x S
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
#include <string.h>
#ifndef N
#define N 144
#endif
#define I(x,y,z) ((z)*N*N+(y)*N+(x))
#define NC (N*N*N)
#define F3 for(int z=1;z<N-1;z++)for(int y=1;y<N-1;y++)for(int x=1;x<N-1;x++)
typedef float*V;static V u,v,w,u0,v0,w0,p,q,d,h,t0,wx,wy,wz;
static unsigned sd;static float rn(){sd=sd*1664525u+1013904223u;return(sd>>8)/16777216.f;}
static inline float sm(V a,float x,float y,float z){x=x<.5f?.5f:x>N-1.5f?N-1.5f:x;y=y<.5f?.5f:y>N-1.5f?N-1.5f:y;z=z<.5f?.5f:z>N-1.5f?N-1.5f:z;int i=x,j=y,k=z;float f=x-i,g=y-j,e=z-k;int b=I(i,j,k);
 return((a[b]*(1-f)+a[b+1]*f)*(1-g)+(a[b+N]*(1-f)+a[b+N+1]*f)*g)*(1-e)+((a[b+N*N]*(1-f)+a[b+N*N+1]*f)*(1-g)+(a[b+N*N+N]*(1-f)+a[b+N*N+N+1]*f)*g)*e;}
static void adv(V a,V tmp,float dt){ // MacCormack keeps the small curls
 static V b=0;if(!b)b=calloc(NC,4);
#pragma omp parallel for
 F3{int i=I(x,y,z);tmp[i]=sm(a,x-dt*u[i],y-dt*v[i],z-dt*w[i]);}
#pragma omp parallel for
 F3{int i=I(x,y,z);b[i]=sm(tmp,x+dt*u[i],y+dt*v[i],z+dt*w[i]);}
#pragma omp parallel for
 F3{int i=I(x,y,z);float X=x-dt*u[i],Y=y-dt*v[i],Z=z-dt*w[i];float r=tmp[i]+.5f*(a[i]-b[i]);int a0=X<1?1:X>N-3?N-3:X,a1=Y<1?1:Y>N-3?N-3:Y,a2=Z<1?1:Z>N-3?N-3:Z;int j=I(a0,a1,a2);float lo=1e9,hi=-1e9;int o[8]={0,1,N,N+1,N*N,N*N+1,N*N+N,N*N+N+1};for(int k=0;k<8;k++){float c=a[j+o[k]];lo=c<lo?c:lo;hi=c>hi?c:hi;}b[i]=r<lo?lo:r>hi?hi:r;}
 memcpy(a,b,NC*4);}
static void proj(V div,int it){
#pragma omp parallel for
 F3{int i=I(x,y,z);q[i]=-.5f*(u[i+1]-u[i-1]+v[i+N]-v[i-N]+w[i+N*N]-w[i-N*N])+(div?div[i]:0);}
 for(int k=0;k<it;k++)for(int c=0;c<2;c++){
#pragma omp parallel for
  for(int z=1;z<N-1;z++)for(int y=1;y<N-1;y++)for(int x=1+((z+y+c)&1);x<N-1;x+=2){int i=I(x,y,z);float r=(q[i]+p[i-1]+p[i+1]+p[i-N]+p[i+N]+p[i-N*N]+p[i+N*N])/6;p[i]+=1.72f*(r-p[i]);}}
#pragma omp parallel for
 F3{int i=I(x,y,z);u[i]-=.5f*(p[i+1]-p[i-1]);v[i]-=.5f*(p[i+N]-p[i-N]);w[i]-=.5f*(p[i+N*N]-p[i-N*N]);}}
static void curl(float e){
#pragma omp parallel for
 F3{int i=I(x,y,z);wx[i]=.5f*(w[i+N]-w[i-N]-v[i+N*N]+v[i-N*N]);wy[i]=.5f*(u[i+N*N]-u[i-N*N]-w[i+1]+w[i-1]);wz[i]=.5f*(v[i+1]-v[i-1]-u[i+N]+u[i-N]);t0[i]=sqrtf(wx[i]*wx[i]+wy[i]*wy[i]+wz[i]*wz[i]);}
#pragma omp parallel for
 F3{int i=I(x,y,z);float a=t0[i+1]-t0[i-1],b=t0[i+N]-t0[i-N],c=t0[i+N*N]-t0[i-N*N],l=1/(sqrtf(a*a+b*b+c*c)+1e-5f);a*=l;b*=l;c*=l;u[i]+=e*(b*wz[i]-c*wy[i]);v[i]+=e*(c*wx[i]-a*wz[i]);w[i]+=e*(a*wy[i]-b*wx[i]);}}
static unsigned h3(int x,int y,int z){unsigned h=x*374761393u+y*668265263u+z*2147483647u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}
static float hv(int x,int y,int z){return(h3(x,y,z)&65535)/32767.5f-1;}
static float nz(float x,float y,float z){int i=floorf(x),j=floorf(y),k=floorf(z);float a=x-i,b=y-j,c=z-k;a=a*a*(3-2*a);b=b*b*(3-2*b);c=c*c*(3-2*c);float r=0;for(int q=0;q<8;q++)r+=(q&1?a:1-a)*(q&2?b:1-b)*(q&4?c:1-c)*hv(i+(q&1),j+((q>>1)&1),k+(q>>2));return r;}
static void bb(float T,float*c){ // glowing soot: dark red to yellow white
 float t=T<0?0:T;c[0]=15*powf(t,2.3f);c[1]=6.6f*powf(t,3.15f);c[2]=1.9f*powf(t,5.2f);}
int main(int ac,char**av){sd=atoi(av[1])*7919+13;int kind=atoi(av[2]);int S=atoi(av[4]),FR=64;float s0=atoi(av[1])*13.7f;V*A[]={&u,&v,&w,&u0,&v0,&w0,&p,&q,&d,&h,&t0,&wx,&wy,&wz};for(int i=0;i<14;i++)*A[i]=calloc(NC,4);V div=calloc(NC,4);FILE*fp=fopen(av[3],"wb");
 // a handful of blobs of fuel, pushed apart
 int B=kind?7:11;float bx[16],by[16],bz[16],br[16];for(int i=0;i<B;i++){float sc=N/112.f,a=rn()*6.283f,r=(i?4+rn()*9:0)*sc;bx[i]=N/2+cosf(a)*r;bz[i]=N/2+sinf(a)*r;by[i]=N*.27f+rn()*11*sc;br[i]=(i?4.5f+rn()*4.5f:9)*sc;if(kind==3){br[i]*=1.25f;by[i]+=N*.08f;}if(kind==2){by[i]=N*.20f+rn()*3;bx[i]=N/2+cosf(a)*r*.6f;bz[i]=N/2+sinf(a)*r*.6f;}}
#pragma omp parallel for
 F3{int i=I(x,y,z);float s=0;for(int b=0;b<B;b++){float X=x-bx[b],Y=y-by[b],Z=z-bz[b];float r=sqrtf(X*X+Y*Y+Z*Z)+1.6f*sinf(x*.9f+b)*sinf(y*.8f+b*2)*sinf(z*1.1f+b*3);float g=1-r/br[b];if(g>0)s=fmaxf(s,fminf(1,g*3));}d[i]=s*1.5f;h[i]=kind>1?0:s;if(kind==2&&s>0){float a=atan2f(z-N/2,x-N/2),j=.5f+.5f*sinf(a*5+sd%9);j=j*j*(.5f+.8f*fabsf(hv((int)((a+4)*3),sd%50,1)));float r=sqrtf((x-N/2)*(x-N/2)+(z-N/2)*(z-N/2))/(N*.1f);v[i]=(4.5f+6.5f*j)*(1.15f-r*.3f)*N/112;u[i]=cosf(a)*(.6f+1.9f*j)*r*1.9f;w[i]=sinf(a)*(.6f+1.9f*j)*r*1.9f;d[i]*=2.2f;}}
 float*im=malloc(S*S*16);V sh=calloc(NC,4);float cy=N*.42f;
 for(int f=0;f<FR;f++){int sub=f<8?4:3;for(int k=0;k<sub;k++){float tt=(f+k/(float)sub)/FR,dt=.55f;
   // the blast: gas expands where it is hot, only at the start
   float ex=kind>1?0:tt<.10f?.25f*(1-tt/.10f):0;float qs=k+f*4;
#pragma omp parallel for
   F3{int i=I(x,y,z);float n1=nz(x*.16f+s0,y*.16f,z*.16f+qs*.03f),n2=nz(x*.16f+40+s0,y*.16f,z*.16f+qs*.03f),n3=nz(x*.16f+80+s0,y*.16f,z*.16f+qs*.03f),n4=nz(x*.33f+s0,y*.33f+7,z*.33f);div[i]=ex*(h[i]>.15f?h[i]:0)*fmaxf(0,1+2.6f*n4+1.6f*n1);d[i]*=1-fminf(.5f,div[i]*dt*.55f);float fo=dt*(tt<.35f?1:.45f)*fminf(1,d[i]*2)*1.5f;u[i]+=fo*n1;w[i]+=fo*n3;v[i]+=fo*n2*.8f+dt*(h[i]*.20f+(kind==3?.010f*d[i]:kind==2?-.060f*fminf(1,d[i]*3):-.006f*d[i]));float y0=N*.16f;if(y<y0){v[i]*=.0f;u[i]*=.96f;w[i]*=.96f;}}
   curl(tt<.5f?.42f:.25f);proj(div,26);memcpy(u0,u,NC*4);memcpy(v0,v,NC*4);memcpy(w0,w,NC*4);
   // the flow carries itself and everything else
   {static V n1=0,n2=0,n3=0;if(!n1){n1=calloc(NC,4);n2=calloc(NC,4);n3=calloc(NC,4);}
#pragma omp parallel for
    F3{int i=I(x,y,z);float X=x-dt*u0[i],Y=y-dt*v0[i],Z=z-dt*w0[i];n1[i]=sm(u0,X,Y,Z);n2[i]=sm(v0,X,Y,Z);n3[i]=sm(w0,X,Y,Z);}
    adv(d,t0,dt);adv(h,t0,dt);memcpy(u,n1,NC*4);memcpy(v,n2,NC*4);memcpy(w,n3,NC*4);}
   float cool=kind?.056f:.042f;
#pragma omp parallel for
   for(int i=0;i<NC;i++){float H=h[i];h[i]=H-dt*cool*(.10f+H*H*.9f);if(h[i]<0)h[i]=0;float dd=(kind==2?.002f+.014f*tt*tt:kind==3?.003f+.010f*tt*tt:.0022f+.015f*tt*tt*tt);d[i]-=dt*dd*(.25f+d[i]);if(d[i]<0)d[i]=0;{float X=i%N-N*.5f,Y=(i/N)%N-N*.45f,Z=i/(N*N)-N*.5f,r=sqrtf(X*X+Y*Y*.9f+Z*Z)/N;if(r>.36f){float k=1-dt*.9f*fminf(1,(r-.36f)/.09f)*(.15f+(r-.36f)*4);d[i]*=k<0?0:k;u[i]*=.97f;v[i]*=.97f;w[i]*=.97f;}}u[i]*=.994f;v[i]*=.994f;w[i]*=.994f;}}
  // light from above left, a little towards the camera: one sweep through the grid
  float lx=-.50f,ly=.74f,lz=.45f;
#pragma omp parallel for
  F3{float s=0;for(int k=1;k<22;k++){float e=k*1.9f*N/112;s+=sm(d,x+lx*e,y+ly*e,z+lz*e);}sh[I(x,y,z)]=expf(-s*1.9f*.34f*112/N);}
  // the camera looks down on the battlefield at a steep angle
  float ca=cosf(.55f),sa=sinf(.55f);float ext=N*.47f;
#pragma omp parallel for schedule(dynamic)
  for(int j=0;j<S;j++)for(int i=0;i<S;i++){float X=((i+.5f)/S-.5f)*2*ext,Y=-((j+.5f)/S-.5f)*2*ext,T=1,L[3]={0};for(int s=0;s<170&&T>.008f;s++){float Z=ext*1.15f-s*ext*2.3f/170;float gx=N/2+X,gy=cy+Y*ca+Z*sa,gz=N/2-Y*sa+Z*ca;if(gx<2||gy<2||gz<2||gx>N-3||gy>N-3||gz>N-3)continue;float D=sm(d,gx,gy,gz);if(D<.012f)continue;D=fminf(D*1.3f,1.8f);float H=sm(h,gx,gy,gz),li=sm(sh,gx,gy,gz);float ex=1-expf(-D*ext*2.3f/170*.95f*112/N);float am=.11f+.10f*(gy-cy)/ext;float c[3],b[3];bb(H*1.12f,b);float g=kind==3?.60f:kind==2?.34f:.080f,g1=kind==2?.78f:1,g2=kind==2?.55f:1;c[0]=g*(li*1.25f+am)+b[0];c[1]=g*g1*(li*1.14f+am*1.04f)+b[1];c[2]=g*g2*(li*1.0f+am*1.14f)+b[2];for(int k=0;k<3;k++)L[k]+=T*ex*c[k];T*=1-ex;}
   float a=1-T,e=fmaxf(fabsf(X),fabsf(Y))/ext;e=e>.9f?(1-e)/.1f:1;float*o=im+4*(j*S+i);for(int k=0;k<3;k++)o[k]=a>1e-3f?L[k]/a:0;o[3]=a*e;}
  fwrite(im,16,S*S,fp);fflush(fp);float mx=0,md=0;for(int i=0;i<NC;i++){mx=fmaxf(mx,h[i]);md+=d[i];}if(f%8==0)printf("%d heat %.2f mass %.0f\n",f,mx,md),fflush(stdout);}
}
