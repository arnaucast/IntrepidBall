import sys
from PIL import Image
o,c=sys.argv[1],int(sys.argv[2]); fs=sys.argv[3:]; w=min(420,1770//c); h=int(w*1280/590); im=Image.new('RGB',(w*c,h*(-(-len(fs)//c))))
for i,f in enumerate(fs): im.paste(Image.open(f).resize((w,h)),(i%c*w,i//c*h))
im.save(o,quality=88)
