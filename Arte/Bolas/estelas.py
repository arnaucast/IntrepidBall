from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops, ImageEnhance
import math, random
F=lambda t,b=False: ImageFont.truetype('C:/Windows/Fonts/'+('segoeuib.ttf' if b else 'segoeui.ttf'),t)
def bola(i,s): return Image.open('b%02d.png'%i).convert('RGBA').resize((s,s),Image.LANCZOS)
plano=Image.open('../notas/nivel1.png').convert('RGB')
def suelo(w,h,z=120,osc=.74):
    # tierra del nivel 1, 26 px por metro
    y=plano.height-int((z+4)*26); x=int(11.9*26); k=3.0; c=plano.crop((x-int(w/k/2),y-int(h/k),x-int(w/k/2)+int(w/k),y)).resize((w,h),Image.LANCZOS)
    return ImageEnhance.Brightness(c).enhance(osc)
def estela(n,w=360,h=620,ib=1,z=117.5,sb=130,fondo=None):
    r=random.Random(n); g=(fondo or suelo(w,h,z)).convert('RGB'); S=2; W,H=w*S,h*S
    nor=Image.new('RGBA',(W,H),(0,0,0,0)); luz=Image.new('RGB',(W,H),(0,0,0)); dn=ImageDraw.Draw(nor); dl=ImageDraw.Draw(luz)
    by=h*.24
    def cam(t): # t 0 = bola, 1 = final
        return (w/2+math.sin(t*3.6)*w*.2*min(1,t*2.2), by+t*(h*.70))
    def punto(t,amp): x,y=cam(t); return (x+r.gauss(0,1)*amp*(.35+t),y+r.gauss(0,1)*amp*.5)
    def P(d,pts,c): d.polygon([(x*S,y*S) for x,y in pts],fill=c)
    def O(d,x,y,q,c): d.ellipse([(x-q)*S,(y-q)*S,(x+q)*S,(y+q)*S],fill=c)
    def forma(pts,x,y,s,a): ca,sa=math.cos(a),math.sin(a); return [(x+s*(p*ca-q*sa),y+s*(p*sa+q*ca)) for p,q in pts]
    def cinta(c,an,d=dl):
        for i in range(150):
            t=i/150; x,y=cam(t); k=(1-t); O(d,x,y,an*k+.5,tuple(int(v*k) for v in c))
    HO=[(0,-1),(.42,-.45),(.5,.1),(.25,.7),(0,1),(-.25,.7),(-.5,.1),(-.42,-.45)]
    if n==1:
        for i in range(44): t=r.random()**1.1; x,y=punto(t,26); s=r.uniform(12,21)*(1-.4*t); a=r.uniform(0,6.3); c=r.choice([(143,191,60),(211,211,90),(232,150,50),(200,90,40),(63,138,48)]); f=forma([(p*.85,q) for p,q in HO],x,y,s,a); P(dn,f,c+(int(255*(1-t*.6)),)); e=forma([(0,-1),(0,1)],x,y,s*.9,a); dn.line([(p*S,q*S) for p,q in e],fill=(255,245,190,150),width=2)
    if n==2:
        cinta((40,46,8),16)
        for i in range(34): t=r.random(); x,y=punto(t,34); q=r.uniform(1.8,4); O(dl,x,y,q*4,(46,56,6)); O(dl,x,y,q*2,(130,150,30)); O(dl,x,y,q,(255,255,190))
    if n==3:
        for i in range(20):
            t=r.random(); x,y=punto(t,28); s=r.uniform(16,27)*(1-.4*t); a=r.uniform(0,6.3); c=r.choice([(74,144,226),(120,190,245),(240,246,252),(40,90,170)]); L=[(0,1.25),(.02,.8)]+[(.28*math.sin(math.pi*(k/9)**.8)+.02,.8-1.8*k/9) for k in range(10)]+[(-.2*math.sin(math.pi*(k/9)**.8)-.02,.8-1.8*k/9) for k in range(9,-1,-1)]
            P(dn,forma(L,x,y,s,a),c+(int(250*(1-t*.5)),)); e=forma([(0,-1),(0,1.25)],x,y,s,a); dn.line([(p*S,q*S) for p,q in e],fill=(255,255,255,220),width=2)
    if n==4:
        cinta((22,60,84),24)
        for i in range(60):
            t=r.random(); x,y=punto(t,24); s=r.uniform(4,11)*(1-.4*t); a=r.uniform(0,1)
            for k in range(3): e=forma([(-1,0),(1,0)],x,y,s,a+k*math.pi/3); dl.line([(p*S,q*S) for p,q in e],fill=(150,215,255),width=3)
            O(dl,x,y,1.6,(255,255,255))
    if n==5:
        for i in range(420): t=r.random()**.8; x,y=cam(t); b=r.uniform(0,6.3); q=(10+46*t)*r.uniform(.6,1); x+=math.cos(b+t*9)*q; y+=math.sin(b+t*9)*q*.45; c=r.choice([(246,214,150),(230,180,104),(255,236,190),(200,140,80)]); O(dn,x,y,r.uniform(.8,2.6),c+(int(240*(1-t*.7)),))
        for k in range(5):
            t=.12+k*.17; x,y=cam(t); q=16+44*t; dn.arc([(x-q)*S,(y-q*.45)*S,(x+q)*S,(y+q*.45)*S],r.uniform(0,120),r.uniform(200,340),fill=(255,232,180,int(170*(1-t))),width=5)
    if n==6:
        cinta((8,54,46),12); GL=[[(0,-1,0,1),(0,-1,.6,-.4),(0,0,.6,.5)],[(-.5,-1,-.5,1),(.5,-1,.5,1),(-.5,-.5,.5,.4)],[(0,-1,0,1),(-.6,-.3,.6,.3)],[(0,-1,.6,0),(.6,0,0,1),(0,1,-.6,0),(-.6,0,0,-1)],[(0,1,0,-1),(0,-1,.5,-.5),(0,-1,-.5,-.5)]]
        for i in range(12):
            t=(i+.5)/12; x,y=cam(t); s=17*(1-.35*t); a=r.uniform(-.4,.4); k=1-t*.75; x+=(-1)**i*15
            for (p,q,u,v) in GL[i%5]: e=forma([(p,q),(u,v)],x,y,s,a); dl.line([(m*S,o*S) for m,o in e],fill=(int(110*k),int(255*k),int(215*k)),width=7)
    if n==7:
        cs=[(255,60,90),(255,150,40),(250,230,60),(60,230,120),(60,170,255),(170,90,255)]
        for i in range(260):
            t=i/260; x,y=cam(t)
            for j,c in enumerate(cs): O(dl,x+(j-2.5)*(3+9*t),y,(3.4+3*t),tuple(int(v*.75*(1-t)**1.2) for v in c))
        for i in range(24): t=r.random(); x,y=punto(t,30); s=r.uniform(5,12); P(dn,forma([(0,-1.3),(.5,0),(0,1.3),(-.5,0)],x,y,s,r.uniform(0,3)),r.choice(cs)+(170,)); P(dn,forma([(0,-1.3),(.5,0),(0,0)],x,y,s,0),(255,255,255,120))
    if n==8:
        cinta((120,34,4),26); cinta((160,80,16),11)
        for i in range(90): t=r.random()**1.2; x,y=punto(t,26); q=r.uniform(1,3.6)*(1-.5*t); k=1-t*.6; O(dl,x,y,q*2.6,(int(110*k),int(34*k),4)); O(dl,x,y,q,(255,int(210*k),int(110*k)))
        for i in range(16): t=.4+.6*r.random(); x,y=punto(t,22); O(dn,x,y,r.uniform(5,12),(30,24,24,60))
    if n==9:
        for i in range(17):
            t=(i+r.random())/17; x,y=punto(t,30); s=r.uniform(10,17)*(1-.3*t); a=r.uniform(-.9,.9); c=r.choice([(255,196,60),(255,140,60),(255,235,170),(90,200,220)]); ab=r.uniform(.45,1)
            for l in (1,-1): P(dn,forma([(0,0),(l*.9*ab,-.95),(l*1.15*ab,-.4),(l*.8*ab,.05)],x,y,s,a),c+(245,)); P(dn,forma([(0,0),(l*.8*ab,.15),(l*.7*ab,.8),(l*.2*ab,.6)],x,y,s,a),tuple(int(v*.82) for v in c)+(245,))
            e=forma([(0,-.5),(0,.6)],x,y,s,a); dn.line([(p*S,q*S) for p,q in e],fill=(50,30,20,255),width=5)
    if n==10:
        cinta((30,40,110),34); cinta((90,110,220),16); cinta((230,240,255),6)
        for i in range(46):
            t=r.random(); x,y=punto(t,34); s=r.uniform(3,13)*(1-.4*t); c=r.choice([(255,255,255),(255,226,140),(170,200,255)])
            P(dl,forma([(math.cos(k*math.pi/4)*(1 if k%2==0 else .22),math.sin(k*math.pi/4)*(1 if k%2==0 else .22)) for k in range(8)],x,y,s,0),c)
    nor=nor.resize((w,h),Image.LANCZOS); luz=luz.resize((w,h),Image.LANCZOS)
    g.paste(nor,(0,0),nor); g=ImageChops.add(g,luz.filter(ImageFilter.GaussianBlur(9))); g=ImageChops.screen(g,luz.filter(ImageFilter.GaussianBlur(3))); g=ImageChops.screen(g,luz)
    if ib:
        so=Image.new('L',(w,h),0); ImageDraw.Draw(so).ellipse([w/2-sb*.36,by-sb*.22,w/2+sb*.46,by+sb*.46],fill=150); g.paste((10,8,6),(0,0),so.filter(ImageFilter.GaussianBlur(9)))
        b=bola(ib,sb); g.paste(b,(int(w/2-sb/2),int(by-sb/2)),b)
    return g
EST=[('Hojas al viento','Las tres estrellas en los tres niveles del Bosque',3),('Luciérnagas','Todas las luces del nivel 1',1),('Plumas','Cruza la bandada sin que te toquen',2),('Escarcha','Pasa un nivel de Nieve sin frenar nunca',7),('Remolino de arena','Encuentra el oasis escondido del Desierto',10),('Runas','Resuelve el puzzle oculto de las Ruinas',15),('Prisma','Une los siete rayos en Cristal',18),('Brasas','Abre la puerta de fuego con 10 gemas',20),('Mariposas','Libera al ciervo sin perder el escudo',4),('Cometa','Diez estrellas rubí',12)]
def parte(t,f,an):
    l=['']
    for p in t.split():
        if f.getlength(l[-1]+' '+p)>an: l.append(p)
        else: l[-1]=(l[-1]+' '+p).strip()
    return l
