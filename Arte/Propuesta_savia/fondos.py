# Fondos de la propuesta: recortes de la introducción, limpios de zarzas y con luz de atardecer.
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
import random
random.seed(4)
im=Image.open('../Notas/intro.jpg').convert('RGB'); print(im.size)
k=im.width/414
def ruido(w,h,c):
    a=Image.new('RGB',(w//14,h//14)); a.putdata([tuple(int(v*g) for v in c) for g in (random.gauss(1,.06) for _ in range((w//14)*(h//14)))])
    r=a.resize((w,h),Image.BICUBIC); d=ImageDraw.Draw(r)
    for _ in range(w*h//5000):
        x,y,s=random.random()*w,random.random()*h,random.random()*5+2; d.ellipse((x-s,y-s,x+s,y+s*.8),fill=(176,140,70))
    return r.filter(ImageFilter.GaussianBlur(.8))
def tapa(img,x,y,rx,ry):
    m=Image.new('L',img.size,0); ImageDraw.Draw(m).ellipse((x-rx,y-ry,x+rx,y+ry),fill=255); m=m.filter(ImageFilter.GaussianBlur(9))
    img.paste(suelo,(0,0),m)
def corta(y0): return im.crop((0,int(y0*k),im.width,int(y0*k)+728))
suelo=ruido(468,728,(190,134,62))
def tarde(i,f):
    o=Image.blend(i,Image.eval(i,lambda v:v),0); r,g,b=o.split()
    o=Image.merge('RGB',(r.point(lambda v:min(255,v*f[0])),g.point(lambda v:v*f[1]),b.point(lambda v:v*f[2])))
    return o
A=corta(830); 
for x,y,r in((270,942,26),(155,1045,20),(140,860,30),(258,1172,14),(205,925,20)): tapa(A,x*k,(y-830)*k,r*k,r*k)
for x,y,rx,ry in((203,915,22,110),(193,1180,24,70),(200,1320,24,110)): tapa(A,x*k,(y-830)*k,rx*k,ry*k)
C=corta(190); C0=C.copy()
for x,y,r in((205,530,92),(210,735,96),(130,470,26),(303,474,30),(285,415,22),(140,800,34),(140,862,30)): tapa(C,x*k,(y-190)*k,r*k,r*k)
tapa(C,205*k,(840-190)*k,28*k,30*k)
for n,i,f in(('senda',A,(1.0,.78,.6)),('claro',C,(.80,.66,.70)),('claro-zarza',C0,(.72,.55,.62)),('claro-sano',C,(1.05,1.02,.9))):
    if n=='senda': i=i.crop((55,0,385,513)).resize((468,728),Image.LANCZOS)
    tarde(i,f).save(n+'.jpg',quality=86)
h=Image.new('RGB',(468*4,728))
for q,n in enumerate(('senda','claro','claro-zarza','claro-sano')): h.paste(Image.open(n+'.jpg'),(q*468,0))
import sys; h.save(sys.argv[1])
