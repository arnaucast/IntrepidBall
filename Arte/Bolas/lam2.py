from estelas import *

FO=(12,32,31); CA=(24,56,52); GR=(166,196,189); OR=(255,214,89); W,H=590,1280
def sil(i,s):
    b=bola(i,s); a=b.split()[3]; o=Image.new('RGBA',(s,s),(0,0,0,0)); br=a.filter(ImageFilter.GaussianBlur(5)); o.paste((92,168,150),(0,0),br.point(lambda v:int(v*.55))); o.paste((7,22,22),(0,0),a); 
    # un filo de luz para intuir la forma
    des=Image.new('L',(s,s),0); des.paste(a,(3,4)); filo=ImageChops.subtract(a,des); o.paste((120,205,184),(0,0),filo.point(lambda v:int(v*.6)))
    B=Image.open('b%02d.png'%i).convert('RGBA'); f=Image.new('RGB',B.size,(110,110,110)); f.paste(B,(0,0),B); e=f.convert('L').filter(ImageFilter.GaussianBlur(3)).filter(ImageFilter.FIND_EDGES).point(lambda v:min(255,v*5)).filter(ImageFilter.GaussianBlur(2)).resize((s,s),Image.LANCZOS)
    o.paste((104,186,166),(0,0),ImageChops.multiply(e,a).point(lambda v:int(v*.95))); return o
def movil():
    g=Image.new('RGB',(W,H),FO); d=ImageDraw.Draw(g)
    for y in range(H): k=y/H; d.line([(0,y),(W,y)],fill=(int(20-8*k),int(56-26*k),int(52-22*k)))
    return g,d
def cab(g,d,sel):
    s=Image.open('b22.png').convert('RGBA').resize((190,190),Image.LANCZOS); g.paste(s,(W//2-95,0),s)
    d.text((28,48),'‹ Mapa',font=F(25,True),fill='white'); d.text((W-28,48),'6 / 20' if sel==0 else '3 / 10',font=F(25,True),fill=OR,anchor='ra')
    d.rounded_rectangle([30,186,W-30,246],30,fill=(9,26,25)); x=34 if sel==0 else W//2+2; d.rounded_rectangle([x,190,x+W//2-36,242],26,fill=OR)
    for k,t in enumerate(('Bolas','Estelas')): d.text((W//4+8+k*(W//2-16),216),t,font=F(27,True),fill=(20,40,34) if k==sel else GR,anchor='mm')
def redondo(im,r): m=Image.new('L',im.size,0); ImageDraw.Draw(m).rounded_rectangle([0,0,im.width-1,im.height-1],r,fill=255); return m
def bolas():
    g,d=movil(); cab(g,d,0); tiene={1,2,3,5,6,9}; pos=0
    for i in range(20):
        x=28+i%4*136; y=264+i//4*146; s=(i==9); d.rounded_rectangle([x,y,x+126,y+136],20,fill=CA if i+1 in tiene else (14,38,36),outline=OR if s else None,width=4)
        b=(bola if i+1 in tiene else sil)(i+1,116); g.paste(b,(x+5,y+10),b)
    d.rounded_rectangle([20,1010,W-20,1256],28,fill=(8,24,24)); b=sil(10,190); g.paste(b,(30,1036),b)
    d.text((232,1040),'¿?',font=F(40,True),fill='white'); d.text((232,1094),'Desierto, nivel 2',font=F(23),fill=OR)
    for k,l in enumerate(parte('«Bebe una vez al año y aun así florece.»',F(24),320)): d.text((232,1132+k*32),l,font=F(24),fill=GR)
    return g
def detalle():
    g,d=movil(); d.text((28,48),'‹ Bolas',font=F(25,True),fill='white')
    e=estela(1,W-60,640,3,117.5,250); g.paste(e,(30,110),redondo(e,34)); d.text((W/2,722),'Gira y rueda: la ves antes de elegirla',font=F(21),fill='white',anchor='mm')
    d.text((W/2,810),'Nido',font=F(56,True),fill='white',anchor='mm'); d.text((W/2,866),'Bosque, nivel 3',font=F(25),fill=OR,anchor='mm')
    for k,l in enumerate(parte('Ramas trenzadas y un huevo dentro. Suena a madera seca al rodar.',F(26),480)): d.text((W/2,916+k*36),l,font=F(26),fill=GR,anchor='mm')
    d.rounded_rectangle([40,1010,W-40,1086],26,fill=CA); d.text((64,1048),'Estela: Hojas al viento',font=F(26),fill='white',anchor='lm'); d.text((W-64,1048),'Cambiar',font=F(26,True),fill=OR,anchor='rm')
    d.rounded_rectangle([40,1116,W-40,1216],30,fill=OR); d.text((W/2,1166),'Usar esta bola',font=F(34,True),fill=(20,40,34),anchor='mm'); return g
def estelas():
    g,d=movil(); cab(g,d,1); tiene={1,2,3}
    for i in range(6):
        x=28+i%2*272; y=266+i//2*330; e=estela(i+1,262,214,None,117.5); e=estela(i+1,262,400,3,117.5,96).crop((0,40,262,254)); t=i+1 in tiene
        if not t: e=ImageEnhance.Brightness(ImageEnhance.Color(e).enhance(0)).enhance(.36)
        d.rounded_rectangle([x,y,x+262,y+318],22,fill=CA if t else (14,38,36),outline=OR if i==0 else None,width=4); g.paste(e,(x+6,y+6),None) if False else g.paste(e.crop((6,6,256,214)),(x+6,y+6),redondo(e.crop((6,6,256,214)),18))
        d.text((x+16,y+220),EST[i][0] if t else '¿?',font=F(23,True),fill='white')
        for k,l in enumerate(parte('Conseguida' if t else EST[i][1],F(18),236)[:2]): d.text((x+16,y+254+k*24),l,font=F(18),fill=OR if t else GR)
    return g
def marco(g): m=Image.new('RGB',(W+24,H+24),(4,10,10)); m.paste(g,(12,12),redondo(g,40)); return m
P=[('Bolas: ocultas, pero se intuye la forma',bolas()),('Al tocar una que ya tienes',detalle()),('Estelas: el reto se lee, el dibujo no',estelas())]
o=Image.new('RGB',(3*(W+70)+50,H+180),(232,226,208)); d=ImageDraw.Draw(o)
for k,(t,g) in enumerate(P): x=50+k*(W+70); m=marco(g); o.paste(m,(x,110),redondo(m,50)); d.text((x+W/2+12,60),t,font=F(30,True),fill=(24,50,44),anchor='mm')
o.save('3_menu.png')
# ---- etapa de pájaros, sobre una captura real del nivel 2
b=Image.open('../n29.png').convert('RGB'); b.save('fondo.png'); K=2; b=b.resize((b.width*K,b.height*K),Image.LANCZOS); b.save('fondo2.png')
