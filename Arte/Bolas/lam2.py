from estelas import *

FO=(12,32,31); CA=(24,56,52); GR=(166,196,189); OR=(255,214,89); W,H=590,1280
def sil(i,s):
    b=bola(i,s); a=b.split()[3]; o=Image.new('RGBA',(s,s),(0,0,0,0)); br=a.filter(ImageFilter.GaussianBlur(5)); o.paste((92,168,150),(0,0),br.point(lambda v:int(v*.55))); o.paste((7,22,22),(0,0),a); 
    # un filo de luz para intuir la forma
    des=Image.new('L',(s,s),0); des.paste(a,(3,4)); filo=ImageChops.subtract(a,des); o.paste((120,205,184),(0,0),filo.point(lambda v:int(v*.6)))
    B=Image.open('b%02d.png'%i).convert('RGBA'); f=Image.new('RGB',B.size,(110,110,110)); f.paste(B,(0,0),B); e=f.convert('L').filter(ImageFilter.GaussianBlur(3)).filter(ImageFilter.FIND_EDGES).point(lambda v:min(255,v*5)).filter(ImageFilter.GaussianBlur(2)).resize((s,s),Image.LANCZOS)
    o.paste((104,186,166),(0,0),ImageChops.multiply(e,a).point(lambda v:int(v*.95))); return o
