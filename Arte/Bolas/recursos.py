import sys; sys.argv=['x']
from estelas import *; from lam2 import sil
import numpy as np, wave
R='C:/Users/Arnau/IntrepidBall/Assets/_Juego/Resources/Coleccion/'
S=200
for nom,f in (('bolas',bola),('siluetas',sil)):
    o=Image.new('RGBA',(S*5,S*4),(0,0,0,0))
    for i in range(20): b=f(i+1,S-8); o.paste(b,(i%5*S+4,i//5*S+4),b)
    o.save(R+nom+'.png')
w,h=256,176; o=Image.new('RGB',(w*5,h*4))
for i,(n,t,ib) in enumerate(EST):
    g=estela(i+1,w*2,int(h*2),0,sb=150).crop((0,int(h*.42),w*2,int(h*.42)+int(h*1.375)))
    g=estela(i+1,w,h*2,0,sb=0).crop((0,int(h*.5),w,int(h*1.5)))
    o.paste(g,(i%5*w,i//5*h)); k=ImageEnhance.Brightness(g.convert('L').convert('RGB')).enhance(.42).filter(ImageFilter.GaussianBlur(3)); o.paste(k,(i%5*w,(i//5+2)*h))
o.save(R+'estelas.png')
# Atlas de particulas 4x4: blanco/gris con alfa; el color lo pone cada particula
C=128; Z=4; A=Image.new('RGBA',(C*4,C*4),(255,255,255,0))
def celda(k,f):
    im=Image.new('RGBA',(C*Z,C*Z),(255,255,255,0)); f(ImageDraw.Draw(im),lambda pts:[((x*.46+.5)*C*Z,(-y*.46+.5)*C*Z) for x,y in pts]); im=im.resize((C,C),Image.LANCZOS)
    a=np.array(im); a[...,:3]=np.where(a[...,3:]==0,255,a[...,:3]); A.paste(Image.fromarray(a),(k%4*C,k//4*C))
def hoja(d,q):
    d.polygon(q([(0,1),(.38,.45),(.46,-.05),(.25,-.65),(0,-1),(-.25,-.65),(-.46,-.05),(-.38,.45)]),fill=(255,255,255,255)); d.polygon(q([(0,1),(-.38,.45),(-.46,-.05),(-.25,-.65),(0,-1)]),fill=(205,205,205,255)); d.line(q([(0,.9),(0,-1)]),fill=(245,245,230,255),width=14)
def suave(p,m=1):
    y,x=np.mgrid[0:C,0:C]; r=np.hypot(x-C/2+.5,y-C/2+.5)/(C/2); a=np.clip(1-r,0,1)**p; return np.dstack([np.full((C,C,3),255),(a*255*m)]).astype('uint8')
def pluma(d,q):
    n=14; L=[(.26*math.sin(math.pi*(k/(n-1))**.8),.95-1.7*k/(n-1)) for k in range(n)]; d.polygon(q(L+[(-x,y) for x,y in reversed(L)]),fill=(255,255,255,255)); d.polygon(q([(-x,y) for x,y in L]+[(0,-.75)]),fill=(214,214,220,255)); d.line(q([(0,.9),(0,-1)]),fill=(255,255,255,255),width=12)
    for k in (3,6,9): d.line(q([(.03,L[k][1]-.1),(.3,L[k][1]+.08)]),fill=(255,255,255,0),width=8)
def copo(d,q):
    for k in range(6):
        a=k*math.pi/3; c,s=math.cos(a),math.sin(a); d.line(q([(0,0),(c*.95,s*.95)]),fill='white',width=22)
        for g in (1,-1): b=a+g*.8; d.line(q([(c*.55,s*.55),(c*.55+.3*math.cos(b),s*.55+.3*math.sin(b))]),fill='white',width=18)
def estr(d,q): d.polygon(q([(math.cos(k*math.pi/4)*(1 if k%2==0 else .16),math.sin(k*math.pi/4)*(1 if k%2==0 else .16)) for k in range(8)]),fill='white')
def rombo(d,q): d.polygon(q([(0,1),(.45,0),(0,-1),(-.45,0)]),fill=(235,235,235,255)); d.polygon(q([(0,1),(.45,0),(0,0)]),fill='white'); d.polygon(q([(0,-1),(-.45,0),(0,0)]),fill=(190,190,190,255))
def mari(ab):
    def f(d,q):
        for l in (1,-1): d.polygon(q([(0,.05),(l*.85*ab,.95),(l*1.0*ab,.5),(l*.8*ab,0)]),fill=(255,255,255,255)); d.polygon(q([(0,.05),(l*.75*ab,-.1),(l*.65*ab,-.75),(l*.2*ab,-.6)]),fill=(205,205,205,255))
        d.line(q([(0,.5),(0,-.6)]),fill=(60,40,30,255),width=26)
    return f
GL=[[(0,-1,0,1),(0,1,.6,.4),(0,0,.6,-.5)],[(-.5,-1,-.5,1),(.5,-1,.5,1),(-.5,.5,.5,-.4)],[(0,-1,0,1),(-.6,.3,.6,-.3)],[(0,1,.6,0),(.6,0,0,-1),(0,-1,-.6,0),(-.6,0,0,1)]]
def runa(k): return lambda d,q:[d.line(q([(a*.85,b*.85),(c*.85,e*.85)]),fill='white',width=46) for a,b,c,e in GL[k]]
for k,f in enumerate([hoja,None,None,pluma,copo,estr,rombo,None,mari(1),mari(.62),mari(.25),mari(.62)]+[runa(i) for i in range(4)]):
    if f: celda(k,f)
A.paste(Image.fromarray(suave(2.2)),(C,0)); A.paste(Image.fromarray(suave(.35)),(2*C,0))
y,x=np.mgrid[0:C,0:C]; r=np.hypot(x-C/2+.5,y-C/2+.5)/(C/2); an=np.arctan2(y-C/2,x-C/2); a=np.exp(-((r-.75)/.09)**2)*np.clip((an+math.pi)/(2*math.pi),0,1); A.paste(Image.fromarray(np.dstack([np.full((C,C,3),255),a*255]).astype('uint8')),(3*C,C))
A.save(R+'particulas.png')
# Seis maneras de sonar al rodar, en bucle sin corte
FS=22050; n=FS*2; rg=np.random.default_rng(4); t=np.arange(n)/FS
def banda(lo,hi,q=1):
    f=np.fft.rfftfreq(n,1/FS); s=np.fft.rfft(rg.standard_normal(n)); s*=np.exp(-((np.log(np.maximum(f,1))-math.log((lo*hi)**.5))/(math.log(hi/lo)/2*q))**2); x=np.fft.irfft(s,n); return x/np.abs(x).max()
def toques(cu,fr,de,am=1,par=((1,1),)):
    x=np.zeros(n)
    for _ in range(cu):
        p=rg.integers(n); L=int(FS*de*7); k=np.arange(L)/FS; f=rg.uniform(*fr); g=sum(v*np.sin(2*np.pi*f*m*k) for m,v in par)*np.exp(-k/de)*rg.uniform(.25,1); x[(p+np.arange(L))%n]+=g
    return x/np.abs(x).max()*am
SO=dict(ramas=banda(500,2600)*.18+toques(110,(500,1700),.006,.9),metal=banda(1500,5000)*.08+toques(30,(1700,3200),.09,.7,((1,1),(2.76,.5),(5.4,.25))),cascabel=toques(26,(3300,5200),.12,.8,((1,1),(1.47,.6),(2.1,.4)))+banda(3000,7000)*.05,cristal=toques(26,(2100,4200),.07,.7,((1,1),(2.3,.35)))+banda(2500,7000)*.07,lana=banda(150,700)*.75,piedra=banda(120,600)*.55+toques(70,(180,520),.012,.8))
for k,x in SO.items():
    x=x/np.abs(x).max()*.8; f=wave.open('C:/Users/Arnau/IntrepidBall/Assets/_Juego/Resources/Coleccion/rueda_'+k+'.wav','wb'); f.setnchannels(1); f.setsampwidth(2); f.setframerate(FS); f.writeframes((x*32767).astype('<i2').tobytes()); f.close()
