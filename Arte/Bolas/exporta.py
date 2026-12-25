# Saca las bolas como mallas ligeras: posicion, normal, color (raiz) con oclusion, y brillo/metal/luz por vertice.
import sys,os,struct
D='C:/Users/Arnau/AppData/Local/Temp/claude/s/538218284094/scratchpad/bolas/'
src=open(D+'modelos.py',encoding='utf8').read(); corte=src.index('def semilla'); exec(compile(src[:corte],'m','exec'))
from mathutils.bvhtree import BVHTree
import bmesh
PAR={}; _mat=mat
def mat(col='FFFFFF',rug=.5,metal=0,emi=0,trans=0,coat=0,attr=False,sub=0,ecol=None,ior=1.45,film=0):
    m=_mat(col,rug,metal,emi,trans,coat,attr,sub,ecol,ior,film); PAR[m.name]=(None if attr else hexa(col),max(1-rug,coat*.8,trans*1.2),metal,emi,hexa(ecol or col)); return m
_tub=tubos; ACT=0
def tubos(ls,r,m,res=2,cerrado=False,suave=True):
    o=[]
    if NOM=='ovillo' and len(ls)>1: ls=ls[::2]; r=.047
    for l in ls:
        n=len(l); M=(34 if NOM=='ovillo' else 44) if cerrado else 26
        if n>M: k=n/M; l=[l[int(i*k)] for i in range(M)]+([] if cerrado else [l[-1]])
        o.append(l)
    c=_tub(o,max(r,.0125),m,1 if r>.024 else 0,cerrado,suave); c.data.use_fill_caps=False; return c
_fib=fib
def fib(n): return _fib({1500:620,150:84,420:210}.get(n,n))
_bola=bola
def bola(p,r,m,seg=32,esc=None,q=None): return _bola(p,r,m,min(seg,32 if r>.5 else 18 if r>.25 else 10 if r>.1 else 8 if r>.05 else 6),esc,q)
def bolas(ps,r,m,seg=16):
    for p in ps: bola(p,r,m,seg)
_campo=campo; CAL={'cochinilla':(6,7000),'cactus':(6,7000),'geoda':(5,9),'lava':(6,7000),'castana':(5,9),'saturno':(5,9),'armilar':(4,9)}
def campo(f,m,res=6,quita=None,grosor=0,liso=True):
    r,b=CAL.get(NOM,(5,9999)); return _campo(f,m,min(res,r),quita,grosor,liso)
_ag=agujereada
def agujereada(r,dirs,ang,m,grosor=.05,res=6):
    o=_ag(r,dirs,ang,m,grosor,4 if r>.6 else 3); o.modifiers.remove(o.modifiers['e']); return o
FN=[castana,diente,nido,cochinilla,copo,cascabel,ovillo,rodamiento,rosa,cactus,amonite,saturno,armilar,marfil,romano,takraw,geoda,fulereno,disco,lava]
MAX=12000
for i in [int(x) for x in sys.argv[sys.argv.index('--')+1:]]:
    limpia(); PAR.clear(); R.seed(7); NOM=FN[i-1].__name__; FN[i-1]()
    sc=bpy.context.scene; bpy.context.view_layer.update(); obs=[o for o in sc.collection.objects if not o.hide_render]
    def lee(fac):
        for o in obs:
            if fac<1 and o.type=='MESH': d=o.modifiers.new('dec','DECIMATE'); d.ratio=fac
        dg=bpy.context.evaluated_depsgraph_get(); out=[]
        for o in obs:
            e=o.evaluated_get(dg); me=bpy.data.meshes.new_from_object(e,depsgraph=dg)
            if fac<1 and o.type!='MESH':
                t=bpy.data.objects.new('t',me); sc.collection.objects.link(t); d=t.modifiers.new('dec','DECIMATE'); d.ratio=max(fac,.4); dg2=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(t.evaluated_get(dg2),depsgraph=dg2); bpy.data.objects.remove(t)
            me.calc_loop_triangles(); out.append((o,me))
        return out
    ms=lee(1); n=sum(len(m.loop_triangles) for _,m in ms)
    if n>MAX: ms=lee(MAX/n); 
    n2=sum(len(m.loop_triangles) for _,m in ms)
    vs=[];ts=[];key={};pos=[]
    for o,me in ms:
        W=o.matrix_world; N3=W.to_3x3().inverted().transposed(); nm=(me.materials[0] or o.data.materials[0]).name; col,gl,met,emi,ec=PAR[nm]
        at=me.color_attributes.get('Col'); cn=me.corner_normals; flip=W.determinant()<0; base0=len(pos)
        for v in me.vertices: pos.append(W@v.co)
        for t in me.loop_triangles:
            tri=[]
            for l in t.loops:
                vi=me.loops[l].vertex_index; nn=(N3@V(cn[l].vector)).normalized(); c=col or tuple(at.data[vi if at.domain=='POINT' else l].color)
                e=min(1,emi/1.2) if emi>.5 else emi*.5
                if e>.45: c=ec
                k=(base0+vi,round(nn.x,1),round(nn.y,1),round(nn.z,1),nm)
                if k not in key: key[k]=len(vs); vs.append((base0+vi,nn,c,gl,met,e))
                tri.append(key[k])
            if len(set(tri))==3: ts.append(tri[::-1] if flip else tri)
    bv=BVHTree.FromPolygons(pos,[[vs[a][0] for a in t] for t in ts]); dirs=_fib(28); ao={}
    rs=sorted(p.length for p in pos); esc=.5/max(rs[int(len(rs)*.97)],.9)*1.02
    b=bytearray(struct.pack('<ii',len(vs),len(ts)))
    for p,nn,c,gl,met,e in vs:
        kk=(p,round(nn.x),round(nn.y),round(nn.z)); a=ao.get(kk)
        if a is None:
            P=pos[p]+nn*.012; tot=hit=0
            for d in dirs:
                w=d.dot(nn)
                if w<=.08: continue
                tot+=w; h=bv.ray_cast(P,d,.7)
                if h[0] is not None: hit+=w*(1-.6*h[3]/.7)
            a=ao[kk]=1-hit/max(tot,.01)
        k=1 if e>.45 else .3+.7*a**.9; q=pos[p]*esc
        b+=struct.pack('<6f',q.x,q.z,q.y,nn.x,nn.z,nn.y)+bytes(int(255*min(1,max(0,x*k))**.5) for x in c[:3])+bytes([255])+struct.pack('<3f',min(1,gl),met,e)
    for t in ts: b+=struct.pack('<3H',t[0],t[2],t[1]) if len(vs)<65536 else b''
    open(D+'m%02d.bin'%i,'wb').write(b); print('HECHA',i,NOM,n,'->',len(ts),'tri',len(vs),'vert')
