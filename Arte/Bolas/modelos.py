import bpy, sys, math, random
from mathutils import Vector as V, Matrix, Quaternion, noise
pi=math.pi; tau=2*pi
def limpia():
    bpy.ops.wm.read_factory_settings(use_empty=True)
def hexa(h): 
    c=[int(h[i:i+2],16)/255 for i in (0,2,4)]; return tuple(x/12.92 if x<.04045 else ((x+.055)/1.055)**2.4 for x in c)+(1,)
def mat(col='FFFFFF',rug=.5,metal=0,emi=0,trans=0,coat=0,attr=False,sub=0,ecol=None,ior=1.45,film=0):
    m=bpy.data.materials.new('m'); 
    try: m.use_nodes=True
    except Exception: pass
    b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'); I=b.inputs
    I['Base Color'].default_value=hexa(col); I['Roughness'].default_value=rug; I['Metallic'].default_value=metal; I['IOR'].default_value=ior
    I['Transmission Weight'].default_value=trans; I['Coat Weight'].default_value=coat; I['Subsurface Weight'].default_value=sub
    if emi: I['Emission Color'].default_value=hexa(ecol or col); I['Emission Strength'].default_value=emi
    if film and 'Thin Film Thickness' in I: I['Thin Film Thickness'].default_value=film; I['Thin Film IOR'].default_value=1.8
    if attr:
        a=m.node_tree.nodes.new('ShaderNodeAttribute'); a.attribute_name='Col'; m.node_tree.links.new(a.outputs['Color'],I['Base Color'])
    return m
def obj(d,m=None):
    o=bpy.data.objects.new('o',d); bpy.context.scene.collection.objects.link(o)
    if m: d.materials.clear(); d.materials.append(m)
    return o
def malla(v,f,m,liso=True,col=None,grosor=0,off=-1):
    d=bpy.data.meshes.new('d'); d.from_pydata([tuple(x) for x in v],[],f); d.validate(); d.update()
    if col:
        a=d.color_attributes.new('Col','FLOAT_COLOR','POINT')
        for i,c in enumerate(col): a.data[i].color=c
    if liso: d.polygons.foreach_set('use_smooth',[True]*len(d.polygons))
    o=obj(d,m)
    if grosor: s=o.modifiers.new('s','SOLIDIFY'); s.thickness=grosor; s.offset=off
    return o
def bola(p,r,m,seg=32,esc=None,q=None):
    import bmesh
    b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=seg,v_segments=seg//2,radius=r); d=bpy.data.meshes.new('b'); b.to_mesh(d); b.free()
    d.polygons.foreach_set('use_smooth',[True]*len(d.polygons)); o=obj(d,m); o.location=p
    if esc: o.scale=esc
    if q: o.rotation_mode='QUATERNION'; o.rotation_quaternion=q
    return o
def bolas(ps,r,m,seg=16):
    o=bola(ps[0],r,m,seg)
    for p in ps[1:]: k=bpy.data.objects.new('o',o.data); k.location=p; bpy.context.scene.collection.objects.link(k)
def tubos(ls,r,m,res=2,cerrado=False,suave=True):
    """ls: listas de (punto, radio relativo)"""
    c=bpy.data.curves.new('c','CURVE'); c.dimensions='3D'; c.bevel_depth=r; c.bevel_resolution=res; c.use_fill_caps=True
    for l in ls:
        s=c.splines.new('POLY'); s.points.add(len(l)-1); s.use_cyclic_u=cerrado
        for q,(p,k) in zip(s.points,l): q.co=(p[0],p[1],p[2],1); q.radius=k
        s.use_smooth=suave
    return obj(c,m)
def fib(n):
    g=pi*(3-5**.5); o=[]
    for i in range(n): z=1-2*(i+.5)/n; r=math.sqrt(1-z*z); o.append(V((r*math.cos(i*g),r*math.sin(i*g),z)))
    return o
def base(n):
    a=n.cross(V((0,0,1)) if abs(n.z)<.9 else V((1,0,0))).normalized(); return a,n.cross(a)
def circ(n,r,k=0,N=96,f=None):
    a,b=base(n); s=math.sqrt(max(0,r*r-k*k)); o=[]
    for i in range(N):
        t=i/N*tau; p=(a*math.cos(t)+b*math.sin(t))*s+n*k
        o.append((p*(f(t) if f else 1),1))
    return o
def campo(f,m,res=6,quita=None,grosor=0,liso=True):
    """esfera con altura y color por dirección"""
    import bmesh
    b=bmesh.new(); bmesh.ops.create_icosphere(b,subdivisions=res,radius=1); b.verts.ensure_lookup_table(); b.faces.ensure_lookup_table()
    v=[];c=[]
    for q in b.verts:
        r,k=f(q.co.normalized()); v.append(q.co.normalized()*r); c.append(k)
    fs=[[x.index for x in g.verts] for g in b.faces if not(quita and any(quita(x.co.normalized()) for x in g.verts))]; b.free()
    return malla(v,fs,m,liso,c,grosor)
def mez(a,b,t): t=max(0,min(1,t)); return tuple(a[i]*(1-t)+b[i]*t for i in range(4))
def ss(a,b,x): t=max(0,min(1,(x-a)/(b-a))); return t*t*(3-2*t)
FI=(1+5**.5)/2
ICO=[V(p).normalized() for s in (1,-1) for t in (1,-1) for p in ((0,s,t*FI),(s,t*FI,0),(t*FI,0,s))]
def dodec():
    o=[]
    for i in range(12):
        for j in range(i):
            for k in range(j):
                if all(x.dot(y)>.4 for x,y in ((ICO[i],ICO[j]),(ICO[i],ICO[k]),(ICO[j],ICO[k]))): o.append((ICO[i]+ICO[j]+ICO[k]).normalized())
    return o
def agujereada(r,dirs,ang,m,grosor=.05,res=6):
    import bmesh
    b=bmesh.new(); bmesh.ops.create_icosphere(b,subdivisions=res,radius=1); d=1.4/2**res*.75; fuera=[]
    for q in b.verts:
        n=q.co.normalized(); w=max(dirs,key=lambda x:x.dot(n)); a=n.angle(w)
        if a<ang-d: fuera.append(q)
        elif a<ang+d: t=(n-w*n.dot(w)).normalized(); q.co=w*math.cos(ang)+t*math.sin(ang)
    bmesh.ops.delete(b,geom=fuera,context='VERTS'); d=bpy.data.meshes.new('a'); 
    for q in b.verts: q.co*=r
    b.to_mesh(d); b.free(); d.polygons.foreach_set('use_smooth',[True]*len(d.polygons)); o=obj(d,m)
    s=o.modifiers.new('s','SOLIDIFY'); s.thickness=grosor; e=o.modifiers.new('e','BEVEL'); e.width=.012; e.segments=2; return o
R=random.Random(7)
ab=V((.35,-.8,.55)).normalized()  # hacia la cámara

def castana():
    q=lambda n:n.angle(ab)<.62+.12*noise.noise(n*5)
    campo(lambda n:(.74,mez(hexa('8A9A3C'),hexa('E9E2B4'),0)),mat(attr=True,rug=.8),6,q,.09)
    bola((0,0,0),.6,mat('5A2411',.18,coat=.8),64)
    bola(ab*.13+V((0,0,.02)),.5,mat('6E2E14',.2,coat=.8),64)
    l=[]
    for n in fib(1500):
        if q(n): continue
        d=(n+V((R.uniform(-1,1),R.uniform(-1,1),R.uniform(-1,1)))*.3).normalized(); l.append([(n*.72,1),(n*.72+d*R.uniform(.2,.3),.12)])
    tubos(l,.013,mat('A9BC4A',.6),1)
def diente():
    bola((0,0,0),.13,mat('6B5632',.8)); t=[];h=[];s=[]
    for n in fib(150):
        t.append([(n*.12,1),(n*.72,.8)]); s.append([(n*.12,1),(n*.24,.4)]); a,b=base(n)
        for i in range(13):
            w=i/13*tau; d=(n*.75+(a*math.cos(w)+b*math.sin(w))).normalized(); h.append([(n*.72,1),(n*.72+d*.25,.5)])
    tubos(t,.005,mat('F4EFD8',.6)); tubos(h,.0048,mat('FFFFFF',.5,emi=.4),1); tubos(s,.018,mat('8A6A3A',.7))
def nido():
    ms=[mat(c,.85) for c in ('6B4526','8E6238','B08650')]
    for k in range(3):
        l=[]
        for i in range(15):
            n=V((R.gauss(0,1),R.gauss(0,1),R.gauss(0,1))).normalized(); a=R.uniform(0,tau); r=R.uniform(.86,.95); s=R.uniform(0,9); c=circ(n,r,R.uniform(-.35,.35),70); j=int(a/tau*70); c=(c[j:]+c[:j])[:R.randint(40,66)]
            l.append([(p*(1+.05*noise.noise(p*3+V((s,0,0)))),.5+.5*math.sin(pi*(i+1)/(len(c)+1))) for i,(p,_) in enumerate(c)])
        tubos(l,.034,ms[k])
    h=V((.1,-.1,.0)); o=bola(h,.4,mat('7FD6D0',.3,coat=.4),48,(.85,.85,1.12)); o.rotation_euler=(.5,.4,0)
    bolas([h+n*.395 for n in fib(60) if R.random()<.5],.018,mat('3A5A58',.6),8)
def cochinilla():
    ax=V((1,0,0)); 
    def f(n):
        t=(math.atan2(n.z,-n.y)/tau+.06)%1*13; k=t%1; e=abs(n.x)
        r=.80+.15*k*(1-.5*e**3)-.05*ss(.62,.7,e)*ss(.8,.72,e); c=mez(hexa('2E3946'),hexa('6F8696'),k**3); c=mez(c,hexa('C9D6D8'),ss(.93,.99,k)); c=mez(c,hexa('C48A4A'),.5*ss(.1,0,abs(e-.55)) )
        return r,c
    campo(f,mat(attr=True,rug=.5,coat=.15),7)
    m=mat('C48A4A',.5)
    for s in (1,-1):
        l=[(V((s*(.28+.5*t),-.72-.16*t-.18*t*t,.52+.42*t-.1*t*t)),1-.7*t) for t in [i/12 for i in range(13)]]; tubos([l],.03,m)
    bolas([V((.3,-.78,.44)),V((-.3,-.78,.44))],.06,mat('0A0A0C',.1,coat=1),16)
def copo():
    m=mat('CFEFFF',.12,trans=.55,emi=.25,ecol='7FC8FF'); l=[]
    for a,b in ((V((1,0,0)),V((0,0,1))),(V((0,1,0)),V((0,0,1))),(V((1,0,0)),V((0,1,0)))):
        for i in range(6):
            w=i/6*tau+(.0 if a.x else .0); d=a*math.cos(w)+b*math.sin(w); e=b*math.cos(w)-a*math.sin(w); l.append([(d*0,1.4),(d*.98,.9)])
            for r,s in ((.36,.2),(.58,.27),(.79,.15)):
                for g in (1,-1): l.append([(d*r,1),(d*r+(d*.6+e*g).normalized()*s,.6)])
    q=Quaternion(V((.6,.5,.35)).normalized(),.75); l=[[(q@p,k) for p,k in g] for g in l]
    tubos(l,.04,m,3); bola((0,0,0),.17,m)
def cascabel():
    import bmesh
    m=mat('FFB02E',.24,1)
    v=[];f=[];N=160;K=80
    esf=bpy.data.meshes.new('x'); b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=128,v_segments=64,radius=.95); b.to_mesh(esf); b.free(); esf.polygons.foreach_set('use_smooth',[True]*len(esf.polygons)); o=obj(esf,m)
    s=o.modifiers.new('s','SOLIDIFY'); s.thickness=.07
    q=ab.to_track_quat('Z','Y')
    def corta(tam,p,cil=False):
        b=bmesh.new()
        if cil: bmesh.ops.create_cone(b,cap_ends=True,segments=40,radius1=tam,radius2=tam,depth=1)
        else: bmesh.ops.create_cube(b,size=1); [setattr(x,'co',V((x.co.x*tam[0],x.co.y*tam[1],x.co.z*tam[2]))) for x in b.verts]
        d=bpy.data.meshes.new('k'); b.to_mesh(d); b.free(); c=obj(d); c.matrix_world=Matrix.Translation(q@V(p))@q.to_matrix().to_4x4(); c.hide_render=True
        t=o.modifiers.new('b','BOOLEAN'); t.object=c; t.operation='DIFFERENCE'
    corta((1.0,.13,1),(0,0,.9)); corta(.17,(.52,0,.8),True); corta(.17,(-.52,0,.8),True)
    n=q@V((0,1,0)); tubos([circ(n,.975,.40,128)],.03,m,3,True); tubos([circ(n,.975,-.40,128)],.03,m,3,True)
    bola(q@V((.1,0,.45)),.3,mat('7A2B22',.3,.6))
def ovillo():
    cs=['D9483B','E8604C','F2E6CF']; bola((0,0,0),.86,mat('A8332A',.9),48); L=[[],[],[]]
    for i in range(20):
        n=V((R.gauss(0,1),R.gauss(0,1),R.gauss(0,1))).normalized(); k0=R.uniform(-.35,.35); c=0 if i<9 else (1 if i<16 else 2)
        for j in range(8): L[c].append(circ(n,.885+.0045*i,k0+(j-3.5)*.05,80))
    for c in range(3): tubos(L[c],.027,mat(cs[c],.95),2,True)
    tubos([[(V((.62+.3*t,-.62+.12*math.sin(t*5),-.62-.32*t+.25*t*t)),1) for t in [i/24 for i in range(25)]]],.027,mat(cs[1],.95))
def rosa():
    def hoja(p,q,s,m):
        v=[];f=[];N=36
        for a,z in ((0,1),(.7,.75),(1,0)):
            for i in range(N): w=i/N*tau; k=a*(1+.07*math.sin(5*w+s*9)); v.append(V((k*math.cos(w),k*math.sin(w),z*.1)))
        for r in range(2):
            for i in range(N): f.append([r*N+i,r*N+(i+1)%N,(r+1)*N+(i+1)%N,(r+1)*N+i])
        n=len(v); v+=[V((x.x,x.y,-x.z)) for x in v]; f+=[[n+i for i in reversed(g)] for g in f]
        M=Matrix.Translation(p)@q.to_matrix().to_4x4()@Matrix.Scale(s,4); malla([M@x for x in v],f,m,False)
    ms=[mat(c,.75,coat=.15) for c in ('D9A877','E8C39A','C48B5E','F0D8B8')]
    for i,n in enumerate(fib(38)):
        a,b=base(n); w=R.uniform(0,tau); e=(a*math.cos(w)+b*math.sin(w)+n*R.uniform(-.35,.35)).normalized(); s=R.uniform(.34,.5); hoja(n*(.94-s),e.to_track_quat('Z','Y'),s,ms[i%4])
def cactus():
    ej=V((.18,-.28,.94)).normalized(); a,b=base(ej); K=15
    def f(n):
        w=math.atan2(n.dot(b),n.dot(a)); h=n.dot(ej); c=abs(math.cos(w*K/2)); s=math.sqrt(max(0,1-h*h)); r=.72+.19*(c**1.0)*ss(0,.45,s)-.1*ss(.88,1,h)
        return r,mez(hexa('1F5A3C'),hexa('6FB45A'),c**2)
    campo(f,mat(attr=True,rug=.55),7); l=[];p=[]
    for i in range(K):
        w=(i+.0)*tau/K
        for j in range(1,11):
            t=j/11*pi; n=(ej*math.cos(t)+(a*math.cos(w)+b*math.sin(w))*math.sin(t)).normalized(); q=n*(f(n)[0]); p.append(q); x,y=base(n)
            for g in range(7): z=g/7*tau; l.append([(q,1),(q+(n*.6+(x*math.cos(z)+y*math.sin(z))).normalized()*.13,.2)])
    tubos(l,.0075,mat('F6E9BE',.5),1); bolas(p,.022,mat('EFE3C0',.9),8)
    for anillo,(N,le,op,c) in enumerate(((12,.36,.95,'F0509A'),(10,.3,.6,'FF7DB6'),(7,.22,.3,'FFB0D2'))):
        m=mat(c,.5,sub=.2,emi=.08)
        for i in range(N):
            w=(i+.5*anillo)/N*tau; d=(a*math.cos(w)+b*math.sin(w)); u=(ej*math.cos(op)+d*math.sin(op)); lado=ej.cross(d); v=[]; fs=[]
            for j in range(9):
                t=j/8; an=.075*math.sin(pi*min(1,t*.86+.1))**.7; c0=ej*.72+u*le*t+ej*.07*t*t
                v+=[c0-lado*an,c0-u.cross(lado)*.015,c0+lado*an]
            for j in range(8):
                for g in range(2): fs.append([j*3+g,j*3+g+1,j*3+g+4,j*3+g+3])
            malla(v,fs,m,True,None,.008)
    bolas([ej*.8+(a*math.cos(i)+b*math.sin(i))*.05+ej*.04*(i%3) for i in range(9)],.022,mat('FFD94A',.5,emi=.3),8)
def amonite():
    n=V((.42,-.78,.46)).normalized(); a,b=base(n); CE=(a*math.cos(3.6*tau)+b*math.sin(3.6*tau))*.2; v=[];f=[];c=[]; N=520;K=22; T=3.6*tau
    for i in range(N+1):
        t=i/N*T; g=math.exp(.125*(t-T)); r=.86*g; s=.30*g; d=a*math.cos(t)+b*math.sin(t); cos=abs(math.sin(t*9.5)); 
        for j in range(K):
            w=j/K*tau; rr=s*(1+.1*cos*(1 if abs(math.sin(w))>.05 else .3)); v.append(d*(r+rr*math.cos(w))+n*(rr*1.05*math.sin(w))-CE)
            h=(math.cos(w)*.5+.5); k=mez(hexa('E9C46A'),hexa('E76F51'),h); k=mez(k,hexa('2A9D8F'),ss(.3,.9,.5+.5*math.sin(t*1.3+w))); k=mez(k,hexa('5A3A2A'),.65*(1-cos)**3); c.append(k)
    for i in range(N):
        for j in range(K): f.append([i*K+j,i*K+(j+1)%K,(i+1)*K+(j+1)%K,(i+1)*K+j])
    malla(v,f,mat(attr=True,rug=.2,metal=.35,coat=.8),True,c)
    t=T; d=a*math.cos(t)+b*math.sin(t); bola(d*.86-CE,.28,mat('2A1C18',.8),24)
def armilar():
    m=mat('D8A64A',.25,1); e=V((.35,-.15,.92)).normalized(); x,y=base(e)
    def aro(n,r,an,gr,k=0,mm=None):
        p,q=base(n); v=[];f=[];N=128; s=math.sqrt(r*r-k*k)
        for i in range(N):
            w=i/N*tau; d=p*math.cos(w)+q*math.sin(w)
            for dr,dz in ((0,-an),(0,an),(-gr,an),(-gr,-an)): v.append(d*(s+dr)+n*(k+dz))
        for i in range(N):
            for j in range(4): f.append([i*4+j,i*4+(j+1)%4,(i+1)%N*4+(j+1)%4,(i+1)%N*4+j])
        malla(v,f,mm or m,False)
    aro(e,.98,.05,.04); aro(x,.93,.03,.04); aro(y,.93,.03,.04); aro(e,.93,.022,.04,.42); aro(e,.93,.022,.04,-.42)
    aro((e*math.cos(.41)+x*math.sin(.41)).normalized(),.88,.085,.025,0,mat('3E7C74',.35,.9)); aro((x+y*.4).normalized(),1.0,.035,.04)
    tubos([[(e*-1.0,1),(e*1.0,1)]],.018,m); 
    def f(n):
        k=noise.noise(n*1.9+V((3,1,5)))+.5*noise.noise(n*4); return .3+(.012 if k>.05 else 0),hexa('E2C27A') if k>.05 else hexa('1E6C8C')
    campo(f,mat(attr=True,rug=.35,coat=.6),6)
def marfil():
    d=[*ICO]; m=mat('F3E6CC',.35,sub=.15,coat=.3); D=dodec(); d=ICO
    agujereada(.96,d,.36,m,.07); 
    for w in (D,): pass
    q=Quaternion(V((1,2,3)).normalized(),.5); agujereada(.7,[q@x for x in d],.36,mat('E3B08A',.4,coat=.3),.05); q=Quaternion(V((3,-1,1)).normalized(),.9); agujereada(.47,[q@x for x in d],.36,mat('C4604A',.4,coat=.3),.045,5); bola((0,0,0),.24,mat('FFD27A',.3,emi=2.5,ecol='FFB84A'))
    l=[]; 
    for x in d:
        a,b=base(x)
        l.append([(( x*math.cos(.41)+(a*math.cos(t)+b*math.sin(t))*math.sin(.41))*.965,1) for t in [i/64*tau for i in range(64)]])
    tubos(l,.013,mat('CDB088',.5),2,True)
def romano():
    D=dodec(); m=mat('7E8F5C',.45,.75,attr=False); br=mat('B0803E',.35,1); q=Quaternion(V((1,.3,.2)).normalized(),.35); rs=[.2,.34,.26,.4,.3,.22,.36,.28,.42,.24,.32,.38]
    for i,n in enumerate(ICO):
        vs=sorted([p for p in D if p.dot(n)>.7],key=lambda p:0); a,b=base(n); vs.sort(key=lambda p:math.atan2(p.dot(b),p.dot(a))); cen=sum(vs,V())/5; k=.86; out=[];ins=[];N=100; ri=rs[i]
        for j in range(N):
            t=j/N*5; e=int(t); p=vs[e].lerp(vs[(e+1)%5],t-e); d=(p-cen).normalized(); out.append(q@(p*k)); ins.append(q@(cen*k+d*ri*.95))
        malla(out+ins,[[j,(j+1)%N,N+(j+1)%N,N+j] for j in range(N)],m,False,None,.07)
        tubos([[(x*1.0,1) for x in ins]],.02,br,2,True)
        if i%2: tubos([[((q@(cen*k))+(x-(q@(cen*k)))*1.22,1) for x in ins]],.009,br,1,True)
    bolas([q@(p*.91) for p in D],.095,br,24)
def takraw():
    cs=['D8A25A','EBC07E','B97C3C']
    ax=[n for n in ICO if n.z>0 or(n.z==0 and n.y>0)][:6]
    for i,n in enumerate(ax):
        for j in range(4):
            tubos([circ(n,.94,(j-1.5)*.075,120,lambda t,i=i:1+.035*math.cos(5*t+(i%2)*pi))],.036,mat(cs[(j+i)%3],.55,coat=.25),2,True)
def geoda():
    def q(n): return n.angle(ab)<.98+.1*noise.noise(n*4)
    def f(n):
        k=noise.noise(n*2.5)*.05+noise.noise(n*7)*.03; return .95+k,mez(hexa('5B5148'),hexa('A08C76'),.5+noise.noise(n*9)*.8)
    campo(f,mat(attr=True,rug=.95),6,q)
    campo(lambda n:(.93,hexa('EDE3F2')),mat(attr=True,rug=.3,coat=.5),6,q,.09); campo(lambda n:(.84,hexa('6A3FA0')),mat('6A3FA0',.4,emi=.15),6,q,.05)
    # borde de ágata
    a,b=base(ab); 
    for r,c in ((.945,'8C7A68'),(.9,'F4EAF6'),(.86,'C9A8E0'),(.82,'8D5CC2')):
        l=[]
        for i in range(160):
            t=i/160*tau; an=.98
            for _ in range(4): n=ab*math.cos(an)+(a*math.cos(t)+b*math.sin(t))*math.sin(an); an=.98+.1*noise.noise(n*4)
            l.append((n*r,1))
        tubos([l],.03,mat(c,.35,coat=.5),2,True)
    ms=[mat(c,.08,trans=.35,emi=e,ecol='9A4DFF') for c,e in (('8E4FE0',.35),('B68CFF',.3),('6A2FC0',.45))]; ls=[[],[],[]]
    for n in fib(420):
        if n.angle(ab)<1.0: continue
        d=(-n+V((R.uniform(-1,1),R.uniform(-1,1),R.uniform(-1,1)))*.3).normalized(); L=R.uniform(.16,.42); w=R.uniform(.7,1.5); ls[R.randint(0,2)].append([(n*.82,w),(n*.82+d*L*.7,w),(n*.82+d*L,.02)])
    for i in range(3): o=tubos(ls[i],.045,ms[i],1,False,False)
def fulereno():
    P=[]
    for i in range(12):
        for j in range(12):
            if i!=j and ICO[i].dot(ICO[j])>.4: P.append((ICO[i]*2+ICO[j])/3)
    k=.9/P[0].length; P=[p*k for p in P]; L=min((p-P[0]).length for p in P[1:])
    bolas(P,.088,mat('59E0FF',.12,trans=.3,emi=.35,ecol='20B8FF',coat=1),24); tubos([[(P[i],1),(P[j],1)] for i in range(60) for j in range(i) if (P[i]-P[j]).length<L*1.05],.034,mat('E6F6FF',.25,.6),3)
    bola((0,0,0),.2,mat('FFFFFF',.3,emi=1.6,ecol='6FE0FF'))
def disco():
    ms=[mat(c,.06,1) for c in ('F4F6FF','FFB3E6','9FE8FF','FFE08A','C9B0FF')]; bola((0,0,0),.92,mat('20222C',.4,.5),48); M=[([],[]) for _ in ms]
    e=V((.25,-.2,.95)).normalized(); a,b=base(e); K=22
    for i in range(K):
        t0=(i+.06)/K*pi; t1=(i+.94)/K*pi; N=max(3,round(2*K*math.sin((t0+t1)/2)))
        for j in range(N):
            v,f=M[0 if R.random()<.55 else R.randint(1,4)]; p=[]
            for t,w in ((t0,j+.05),(t1,j+.05),(t1,j+.95),(t0,j+.95)): w=w/N*tau; p.append(e*math.cos(t)+(a*math.cos(w)+b*math.sin(w))*math.sin(t))
            n=sum(p,V()).normalized(); j2=V((R.uniform(-1,1),R.uniform(-1,1),R.uniform(-1,1)))*.02; q=[x*.97+j2*(x-n).dot(j2)*30 for x in p]; f.append([len(v)+g for g in range(4)]); v+=q
    for (v,f),m in zip(M,ms): malla(v,f,m,False,None,.03)
def lava():
    pts=[(n+V((R.uniform(-1,1),R.uniform(-1,1),R.uniform(-1,1)))*.22).normalized() for n in fib(30)]
    def f(n):
        w=(n+V((noise.noise(n*4),noise.noise(n*4+V((9,0,0))),noise.noise(n*4+V((0,9,0)))))*.09).normalized(); d=sorted(w.angle(p) for p in pts)[:2]; g=d[1]-d[0]
        k=ss(.03,.13,g); return .84+.13*k+.025*noise.noise(n*8)*k,mez(hexa('140C0C'),hexa('4A3C3A'),k*(.5+.7*noise.noise(n*6)))
    campo(f,mat(attr=True,rug=.75),7); bola((0,0,0),.885,mat('FF4A00',.6,emi=1.7,ecol='FF3A00'),64)
def saturno():
    e=V((.32,-.42,.85)).normalized(); a,b=base(e); cs=[hexa(c) for c in ('F2D39B','E3A95F','F7E4C0','C98544','EFC583','D9975A')]
    def f(n):
        h=n.dot(e)+.02*noise.noise(n*3); t=(h+1)*5.5; i=int(t); return .56,mez(cs[i%6],cs[(i*5+3)%6],ss(.35,.65,t-i))
    campo(f,mat(attr=True,rug=.45,coat=.2),6)
    for r0,r1,c in ((.68,.74,'9C7A56'),(.75,.86,'F0D6A4'),(.87,.89,'8A6844'),(.92,1.0,'D8B07A')):
        v=[];N=160
        for r in (r0,r1): v+=[(a*math.cos(i/N*tau)+b*math.sin(i/N*tau))*r for i in range(N)]
        malla(v,[[i,(i+1)%N,N+(i+1)%N,N+i] for i in range(N)],mat(c,.4,emi=.12),False,None,.022,0)
def rodamiento():
    n=V((.45,-.75,.48)).normalized(); a,b=base(n); st=mat('C9D2DA',.18,1); N=160
    def anillo(perfil,m):
        v=[];f=[];K=len(perfil)
        for i in range(N): d=a*math.cos(i/N*tau)+b*math.sin(i/N*tau); v+=[d*r+n*z for r,z in perfil]
        for i in range(N):
            for j in range(K): f.append([i*K+j,i*K+(j+1)%K,(i+1)%N*K+(j+1)%K,(i+1)%N*K+j])
        o=malla(v,f,m,False); o.data.polygons.foreach_set('use_smooth',[True]*len(f)); s=o.modifiers.new('w','EDGE_SPLIT'); s.split_angle=.5
    h=.3; g=[(.80+.05*math.cos(t),.19*math.sin(t)) for t in [-1.4+i*.35 for i in range(9)]]
    anillo([(.97,-h),(1.0,-h+.03),(1.0,h-.03),(.97,h),(.8,h),(.8,.19)]+[(r+.03,z) for r,z in reversed(g)]+[(.8,-.19),(.8,-h)],st)
    anillo([(.3,-h),(.27,-h+.03),(.27,h-.03),(.3,h),(.46,h),(.46,-h)],st)
    bolas([(a*math.cos(i/9*tau)+b*math.sin(i/9*tau))*.635 for i in range(9)],.172,mat('4FC4FF',.2,.4,emi=.7,ecol='1E90FF'),32)
    for z in (.2,-.2): anillo([(.67,z-.012),(.67,z+.012),(.60,z+.012),(.60,z-.012)],mat('8A6A3A',.3,1))
def semilla(ang):
    """El menú: una semilla de madera tallada con aro de oro, que se abre."""
    oro=mat('FFB02E',.25,1); mad=mat(attr=True,rug=.55,coat=.3); den=mat('123B34',.6); bis=Quaternion(V((1,0,0)),-ang)
    P=V((0,.96,0))
    for up in (1,-1):
        g=(lambda p:(bis@(p-P)+P)) if up==1 else (lambda p:p)
        def f(n):
            w=math.atan2(n.y,n.x); h=abs(n.z); k=abs(math.sin(w*4+h*3.2*up)); surco=ss(.0,.16,k); return .93+.045*surco,mez(hexa('3A2212'),mez(hexa('7A4A24'),hexa('B87C42'),.5+noise.noise(V((n.x*9,n.y*9,n.z*2)))),surco)
        o=campo(f,mad,7,lambda n:n.z*up<.03,.06); o2=campo(lambda n:(.86,(1,1,1,1)),den,6,lambda n:n.z*up<.03,.02)
        aros=[[(V((math.cos(i/128*tau),math.sin(i/128*tau),.05*up))*.97,1) for i in range(128)]]; t=tubos(aros,.045,oro,3,True)
        c=tubos([[(V((math.cos(i/64*tau)*.2,math.sin(i/64*tau)*.2,.955*up)),1) for i in range(64)]],.03,oro,3,True)
        extra=[t,c]
        if up==1: extra.append(bola((0,0,.93),.13,mat('7CFF9A',.15,emi=.8,ecol='3BE07A'),32))
        if up==1:
            M=Matrix.Translation(P)@bis.to_matrix().to_4x4()@Matrix.Translation(-P)
            for x in [o,o2]+extra: x.matrix_world=M@x.matrix_world
    if ang>0: bola((0,0,-.35),.42,mat('BFFFD0',.4,emi=2.2,ecol='6BFFA0'),48)
    else: bola((0,-.98,0),.12,mat('7CFF9A',.15,emi=.8,ecol='3BE07A'),32)
def cerrada(): semilla(0)
def abierta(): semilla(1.15)
TODAS=[castana,diente,nido,cochinilla,copo,cascabel,ovillo,rodamiento,rosa,cactus,amonite,saturno,armilar,marfil,romano,takraw,geoda,fulereno,disco,lava,cerrada,abierta]

def escena(tam,muestras):
    s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.samples=muestras; s.cycles.use_denoising=True; s.cycles.max_bounces=6; s.render.resolution_x=s.render.resolution_y=tam; s.render.film_transparent=True; s.render.threads_mode='FIXED'; s.render.threads=max(2,(__import__('os').cpu_count() or 8)//2-1)
    s.view_settings.view_transform='AgX'; s.view_settings.look='AgX - Medium High Contrast'; s.view_settings.exposure=.55
    w=bpy.data.worlds.new('w'); s.world=w
    try: w.use_nodes=True
    except Exception: pass
    bg=next(n for n in w.node_tree.nodes if n.type=='BACKGROUND'); nt=w.node_tree; g=nt.nodes.new('ShaderNodeTexGradient'); t=nt.nodes.new('ShaderNodeTexCoord'); r=nt.nodes.new('ShaderNodeValToRGB'); sep=nt.nodes.new('ShaderNodeSeparateXYZ'); mp=nt.nodes.new('ShaderNodeMapRange'); mp.inputs[1].default_value=-1
    nt.links.new(t.outputs['Generated'],sep.inputs[0]); nt.links.new(sep.outputs[2],mp.inputs[0]); nt.links.new(mp.outputs[0],r.inputs[0]); nt.links.new(r.outputs[0],bg.inputs[0]); r.color_ramp.elements[0].color=hexa('1C3A34'); r.color_ramp.elements[1].color=hexa('CFE8F4'); bg.inputs[1].default_value=.6
    def luz(p,e,tam,c):
        l=bpy.data.lights.new('l','AREA'); l.energy=e; l.size=tam; l.color=hexa(c)[:3]; o=bpy.data.objects.new('l',l); o.location=p; o.rotation_euler=(-V(p)).to_track_quat('-Z','Y').to_euler(); s.collection.objects.link(o)
    luz((-3,-3.4,4.5),330,2,'FFF0D0'); luz((4,-1.5,1),90,2.5,'A8D8FF'); luz((1.5,4,3),320,2,'FFD9A0')
    c=bpy.data.cameras.new('c'); c.lens=85; o=bpy.data.objects.new('c',c); p=V((0,-5.0,3.6)); o.location=p; o.rotation_euler=(-p).to_track_quat('-Z','Y').to_euler(); s.collection.objects.link(o); s.camera=o
if __name__=='__main__':
    a=sys.argv[sys.argv.index('--')+1:]; tam=int(a[0]); mu=int(a[1])
    for i in [int(x) for x in a[2:]]:
        limpia(); R.seed(7+i); escena(tam,mu)
        try:
            TODAS[i-1](); s=bpy.context.scene; s.camera.data.lens=58 if i==22 else 85; s.camera.data.shift_y=.12 if i==22 else 0; s.render.filepath=__file__.replace('modelos.py','b%02d.png'%i); bpy.ops.render.render(write_still=True); print('HECHA',i,TODAS[i-1].__name__)
        except Exception as e: import traceback; print('MAL',i); traceback.print_exc()
