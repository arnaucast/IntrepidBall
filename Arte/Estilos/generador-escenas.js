import * as T from 'three';
const S=new URLSearchParams(location.search).get('s')||'A', W=1080,H=2340;
// ---------- azar y ruido
let sem=S.charCodeAt(0)*77; const az=()=>{sem=(sem*1664525+1013904223)>>>0;return sem/4294967296}, r=(a,b)=>a+az()*(b-a);
const hs=(x,y)=>{let n=Math.sin(x*127.1+y*311.7)*43758.5453;return n-Math.floor(n)}, su=t=>t*t*(3-2*t);
const ns=(x,y)=>{const i=Math.floor(x),j=Math.floor(y),u=su(x-i),v=su(y-j);return (hs(i,j)*(1-u)+hs(i+1,j)*u)*(1-v)+(hs(i,j+1)*(1-u)+hs(i+1,j+1)*u)*v};
const fb=(x,y,o=4)=>{let s=0,a=.5;for(let i=0;i<o;i++){s+=a*ns(x,y);x=x*2.03+7.1;y=y*2.03+3.7;a*=.5}return s*1.06};
const cl=(x,a=0,b=1)=>Math.min(b,Math.max(a,x)), ss=(a,b,x)=>su(cl((x-a)/(b-a))), mx=(a,b,t)=>a+(b-a)*t;
const C=h=>new T.Color(h), mc=(a,b,t)=>a.clone().lerp(b,cl(t));
// ---------- estilos
const P={
 A:{fondo:'#24443a',sol:'#ffdba0',si:3.6,cielo:'#8fc3c4',suelo:'#33502e',hi:1.5,dir:[-7,11,-5],niebla:'#7fb3a0',ny:-1.2,nk:.35,borde:'#0f2a28',bk:.75},
 B:{fondo:'#0b1526',sol:'#cdd8ff',si:1.5,cielo:'#8f9fd0',suelo:'#3a2a58',hi:1.05,dir:[6,12,-6],niebla:'#2a5a78',ny:-1.0,nk:.35,borde:'#0a0e20',bk:.7},
 C:{fondo:'#0d5a66',sol:'#fff0cf',si:3.4,cielo:'#a5e0ea',suelo:'#2f7a70',hi:1.5,dir:[7,12,-4],niebla:'#59c6c0',ny:-3.6,nk:.2,borde:'#06343f',bk:.7},
 D:{fondo:'#b9d6cf',sol:'#ffd08a',si:3.5,cielo:'#c5e4ee',suelo:'#5c7a5a',hi:1.6,dir:[-8,9,-6],niebla:'#b9d6cf',ny:-1.5,nk:.55,borde:'#5e8f8d',bk:.5},
 E:{fondo:'#ecdcb8',sol:'#fff1d0',si:2.5,cielo:'#fff0d8',suelo:'#b08a5a',hi:2.0,dir:[-6,12,-3],niebla:'#ecdcb8',ny:-1.4,nk:.3,borde:'#ecdcb8',bk:1}}[S];
// ---------- trazado: x a lo ancho, v hacia arriba en pantalla
const cx=v=>1.7*Math.sin(v*.27+.4)+.5*Math.sin(v*.71);
const RIO={A:[4.6,7.2],B:[4.4,7],C:[0,0],D:[4.5,7.4],E:[4.4,7.6]}[S];
const clr=[cx(12.5),12.5,4.1];
const sd=(x,v)=>{const w=(S==='D'?2.35:2.55)+.75*Math.sin(v*.9+1)*Math.cos(v*.37);const j=(fb(x*.55+9,v*.55)-.5)*(S==='D'?.7:2)+(fb(x*2,v*2,2)-.5)*.35;
 return Math.min(Math.abs(x-cx(v))*.95-w,Math.hypot((x-clr[0])*.95,v-clr[1])-(S==='D'?3.6:clr[2]))+j};
const rio=(x,v)=>{if(S==='C')return 9;const m=(RIO[0]+RIO[1])/2+.8*Math.sin(x*.42+1)+(fb(x*.7,3)-.5),w=(RIO[1]-RIO[0])/2;return Math.abs(v-m)-w-(fb(x,v)-.5)*.7};
const AGUA=S==='C'?-.45:-.75;
function alt(x,v){const d=sd(x,v),q=rio(x,v),f=fb(x*.8,v*.8);
 if(S==='D'){const b=cl(-d/2.3);let y=d<0?-(1-Math.sqrt(1-(1-b)*(1-b)*.92))*1.25+(f-.5)*.3:-1.25-d*5;const c=ss(.35,-.5,q);return y-c*(3+Math.max(0,-q)*4)}
 if(S==='C')return -2.3+f*1.1+ss(4.2,8.5,Math.abs(x))*2.6*fb(x*.35,v*.35+4);
 let y=(f-.5)*.16+ss(.1,1.6,d)*(.55+f*.8)+ss(2,6,d)*1.3; return mx(y,-1.55+f*.3,ss(.55,-.45,q))}
// ---------- oclusión precalculada (como si fuera un lightmap)
const tapas=[];const tapa=(x,v,R,k=.6)=>tapas.push([x,v,R,k]);
const oc=(x,v)=>{let o=1;for(const t of tapas){const dx=x-t[0],dv=v-t[1],q=(dx*dx+dv*dv)/(t[2]*t[2]);if(q<1)o*=1-t[3]*(1-q)*(1-q)}return o};
// ---------- material común: niebla baja y borde de pantalla, dentro del propio material
const esc=new T.Scene();esc.background=C(P.fondo);const tris=[];
const U={nc:{value:C(P.niebla)},bc:{value:C(P.borde)},p:{value:new T.Vector4(P.ny,P.nk,P.bk,H)}};
function mat(o={},toon=false){const m=toon?new T.MeshToonMaterial({gradientMap:GR,...o}):new T.MeshLambertMaterial(o);
 m.onBeforeCompile=s=>{Object.assign(s.uniforms,{nc:U.nc,bc:U.bc,pp:U.p});
  s.vertexShader=s.vertexShader.replace('void main() {','varying vec3 vW;\nvoid main() {').replace('#include <project_vertex>','#include <project_vertex>\nvec4 wq=vec4(transformed,1.);\n#ifdef USE_INSTANCING\nwq=instanceMatrix*wq;\n#endif\nvW=(modelMatrix*wq).xyz;');
  s.fragmentShader=s.fragmentShader.replace('void main() {','varying vec3 vW;uniform vec3 nc,bc;uniform vec4 pp;\nvoid main() {').replace('#include <opaque_fragment>',`
   float nf=(1.-exp(-max(0.,pp.x-vW.y)*pp.y))*${S==='D'?'.84':'1.'};outgoingLight=mix(outgoingLight,nc,nf);
   float bx=smoothstep(4.6,8.6,abs(vW.x))*.75;outgoingLight=mix(outgoingLight,bc,bx*pp.z*(1.-nf*.6));
   #include <opaque_fragment>`)};return m}
const GR=(()=>{const t=new T.DataTexture(new Uint8Array([120,185,235,255]),4,1,T.RedFormat);t.needsUpdate=true;t.minFilter=t.magFilter=T.NearestFilter;return t})();
const TOON=S==='E';
const M4=new T.Matrix4(),Q=new T.Quaternion(),V=(x,y,z)=>new T.Vector3(x,y,z),AR=V(0,1,0);
// lotes: todo lo repetido se dibuja junto
function lote(geo,lista,o={}){if(!lista.length)return;const m=new T.InstancedMesh(geo,o.m||mat({vertexColors:!!geo.attributes.color,side:o.doble?T.DoubleSide:T.FrontSide,...o.p},TOON&&!o.sinToon),lista.length);
 lista.forEach((l,i)=>{M4.compose(l.p,l.q||Q.identity().clone(),l.s);m.setMatrixAt(i,M4);m.setColorAt(i,l.c||C('#fff'))});m.castShadow=o.sombra!==false;m.receiveShadow=o.recibe!==false;m.frustumCulled=false;esc.add(m);
 if(TOON&&o.linea){const t=new T.InstancedMesh(geo,new T.MeshBasicMaterial({color:'#3b2a2a',side:T.BackSide}),lista.length);lista.forEach((l,i)=>{M4.compose(l.p,l.q||new T.Quaternion(),l.s.clone().multiplyScalar(1).addScalar(o.linea));t.setMatrixAt(i,M4)});t.frustumCulled=false;esc.add(t)}
 return m}
const giro=(x,y,z)=>new T.Quaternion().setFromEuler(new T.Euler(x,y,z));
const pinta=(g,f)=>{const p=g.attributes.position,c=new Float32Array(p.count*3),n=g.attributes.normal;for(let i=0;i<p.count;i++){const k=f(p.getX(i),p.getY(i),p.getZ(i),n?n.getY(i):1);c[i*3]=k.r;c[i*3+1]=k.g;c[i*3+2]=k.b}g.setAttribute('color',new T.BufferAttribute(c,3));return g};
const une=gs=>{const a=gs.map(g=>g.index?g.toNonIndexed():g),n=a.reduce((s,g)=>s+g.attributes.position.count,0),o=new T.BufferGeometry();for(const k of['position','normal','color']){if(!a.every(g=>g.attributes[k]))continue;const f=new Float32Array(n*3);let i=0;for(const g of a){f.set(g.attributes[k].array,i);i+=g.attributes[k].array.length}o.setAttribute(k,new T.BufferAttribute(f,3))}return o};
// ---------- texturas pintadas a mano por código (512 px, se repiten)
function tex(n,f){const c=document.createElement('canvas');c.width=c.height=n;const x=c.getContext('2d'),d=x.createImageData(n,n);for(let j=0;j<n;j++)for(let i=0;i<n;i++){const k=f(i/n,j/n)*255,q=(j*n+i)*4;d.data[q]=d.data[q+1]=d.data[q+2]=k;d.data[q+3]=255}x.putImageData(d,0,0);const t=new T.CanvasTexture(c);t.wrapS=t.wrapT=T.RepeatWrapping;t.anisotropy=8;return t}
const per=(u,v,e)=>{const f=(a,b)=>fb(a*e,b*e,4);const s=su(u),t=su(v);return (f(u,v)*(1-s)+f(u-1,v)*s)*(1-t)+(f(u,v-1)*(1-s)+f(u-1,v-1)*s)*t};
const detalle=tex(512,(u,v)=>S==='D'?.55+.75*Math.abs(per(u,v,9)-.5)*2.4+.25*(per(u,v,26)-.5):S==='E'?.8+.4*(per(u,v,7)-.5)*2:.62+.75*(per(u,v,14)-.12)*.9);
// ---------- luces
esc.add(new T.HemisphereLight(P.cielo,P.suelo,P.hi));const sol=new T.DirectionalLight(P.sol,P.si);sol.position.set(...P.dir).multiplyScalar(2.5).add(V(0,0,-6));sol.target.position.set(0,0,-6);esc.add(sol,sol.target);
sol.castShadow=true;Object.assign(sol.shadow.camera,{left:-15,right:15,top:20,bottom:-20,near:1,far:70});sol.shadow.mapSize.set(2048,2048);sol.shadow.bias=-.0006;sol.shadow.normalBias=.06;sol.shadow.radius=3;
// ---------- objetos: se colocan primero para calcular su sombra de contacto
const L={roca:[],hierba:[],flor:[],helecho:[],seta:[],hojas:[],nucleo:[],losa:[],nen:[],brillo:[],vela:[]};
const roca=(()=>{const g=new T.IcosahedronGeometry(1,1),p=g.attributes.position;for(let i=0;i<p.count;i++){const v=V(p.getX(i),p.getY(i),p.getZ(i)),k=.78+.45*fb(v.x*1.3+5,v.y*1.3+v.z*1.7+5,3);p.setXYZ(i,v.x*k,v.y*k*.8,v.z*k)}{const n=g.attributes.normal;for(let i=0;i<p.count;i++){const q=V(p.getX(i),p.getY(i)*1.3,p.getZ(i)).normalize();const f=V(n.getX(i),n.getY(i),n.getZ(i));q.lerp(f,.15).normalize();n.setXYZ(i,q.x,q.y,q.z)}}
 const G={A:['#7d7a70','#6f8d3a'],B:['#5c5a74','#3f8f7a'],C:['#8d8c78','#6f9a44'],D:['#7a6a55','#7d9a45'],E:['#a89a88','#c9a060']}[S].map(C);return pinta(g,(x,y,z,n)=>mc(G[0],G[1],ss(.25,.7,n+(fb(x*3,z*3)-.5)*.9)).multiplyScalar(.55+.5*ss(-.7,.5,y)))})();
const COP={A:['#1f5a2c','#3f8a30','#8fbf3c','#d3d35a'],B:['#173a44','#1f5f62','#3a8f80','#9a7ad8'],C:['#1f6a3a','#3f9440','#94c04a','#e0d46a'],D:['#2c6a34','#5a9a38','#a8c647','#ecd766'],E:['#a83a24','#d4622a','#ee9a3a','#f6c95a']}[S].map(C);
function copa(x,y,v,R,n,tono=0){if(S==='D'&&y>-5&&Math.hypot(x-clr[0],v-clr[1]+.4)<3.5+R)x+=Math.sign(x-clr[0])*1.5;L.nucleo.push({p:V(x,y-R*.1,-v),s:V(R*.66,R*.55,R*.66),c:COP[0].clone().multiplyScalar(.6)});
 for(let i=0;i<n;i++){const a=r(0,6.283),u=Math.pow(az(),.75),t=u*1.75,d=V(Math.sin(t)*Math.cos(a),Math.cos(t),Math.sin(t)*Math.sin(a)),R2=R*r(.8,1.05);const p=V(x+d.x*R2,y+d.y*R2*.8,-v+d.z*R2);
  const q=new T.Quaternion().setFromUnitVectors(AR,d.clone().add(V(r(-.5,.5),r(-.2,.5),r(-.5,.5))).normalize()).multiply(giro(0,r(0,6.28),0));
  const luz=cl(.42+.55*(d.x*P.dir[0]+d.y*P.dir[1]+d.z*P.dir[2])/14+r(-.24,.2)+tono);const c=luz<.5?mc(COP[0],COP[1],luz*2):luz<.8?mc(COP[1],COP[2],(luz-.5)/.3):mc(COP[2],COP[3],(luz-.8)/.3);const k=mx(.2,R*.36,.55)*r(.8,1.35);L.hojas.push({p,q,s:V(k,k,k),c})}}
const troncos=[],COR={A:['#5a4230','#7f9a44'],B:['#3c3048','#3f8a78'],C:['#6a5844','#7a9a4a'],D:['#7a5638','#8a8a48'],E:['#6a4434','#c08a50']}[S].map(C);
function tubo(pts,ra,rb,n=10,l=6){const c=new T.CatmullRomCurve3(pts),g=new T.TubeGeometry(c,n,1,l,false),p=g.attributes.position,o=V(0,0,0);for(let i=0;i<=n;i++){c.getPointAt(i/n,o);const k=mx(ra,rb,i/n);for(let j=0;j<=l;j++){const q=i*(l+1)+j;const s=k*(1+.25*(fb(i*.9,j*1.7)-.5));p.setXYZ(q,o.x+(p.getX(q)-o.x)*s,o.y+(p.getY(q)-o.y)*s,o.z+(p.getZ(q)-o.z)*s)}}g.computeVertexNormals();
 troncos.push(pinta(g,(x,y,z,ny)=>mc(COR[0],COR[1],ss(.45,.95,ny+(fb(x*1.5,z*1.5)-.5)*1.1)).multiplyScalar(.7+.6*fb(x*4,z*4+y*3,3))))}
function arbol(x,v,h,R,n=3){const y=Math.max(alt(x,v),-1.5),lx=Math.sign(x)*r(-.2,.4);tubo([V(x,y-.4,-v),V(x+lx*.3,y+h*.45,-v+r(-.3,.3)),V(x+lx,y+h,-v)],.55*R/2,.22*R/2,7,7);
 for(let i=0;i<5;i++){const a=i*1.257+r(-.3,.3),l=r(1.3,2.8);const pt=[];for(let k=0;k<4;k++){const t=k/3,X=x+Math.cos(a+t*.5)*l*t,Z=v+Math.sin(a+t*.5)*l*t;pt.push(V(X,Math.max(alt(X,Z),AGUA-.3)+(1-t)*.38+.02,-Z))}tubo(pt,.26,.06,6,5)}
 tapa(x,v,R*1.5,.6);for(let i=0;i<n;i++){const a=i/n*6.28+r(0,1),d=i?R*.75:0;copa(x+lx+Math.cos(a)*d,y+h+r(-.5,.6)-(i?.6:-.4),v+Math.sin(a)*d,R*r(.62,.85),Math.round(150*DENS),r(-.12,.12))}}
const DENS=S==='D'?.8:1;
const libre=(x,v)=>sd(x,v)>.15&&rio(x,v)>.5;
const jug={x:cx(-1.2)+.2,v:-1.2}, salt={x:cx(3)+.9,v:2.7};
// árboles
if(S!=='D')for(let v=-9;v<25;v+=3.1)for(const l of[-1,1]){const vv=v+r(-.9,.9);let x=l*r(5.2,6.3);while(sd(x,vv)<1.5&&Math.abs(x)<8.5)x+=l*.25;if(rio(x,vv)<1&&S!=='C')continue;if(S==='C'&&az()<.35)continue;arbol(x,vv,r(1.9,3),r(1.15,1.65));}
if(S==='D'){ // ramas laterales con hojas, y el dosel del bosque muy abajo
 for(let v=-8;v<24;v+=2.5)for(const l of[-1,1]){if(az()<.12)continue;const vv=v+r(-.8,.8),c=cx(vv),x0=c+l*1.6;if(rio(x0,vv)<.6)continue;const L2=r(2.6,4.4),y0=alt(x0,vv);tubo([V(x0-l*.75,y0-.75,-vv),V(x0+l*.3,y0-.05,-vv),V(x0+l*L2*.5,y0+.5,-vv-r(-.6,.9)),V(x0+l*L2,y0+r(.2,1.2),-vv-r(-.6,1.6))],.36,.1,7,6);for(let i=0;i<3;i++)copa(x0+l*(L2*(.6+i*.22))+r(-.3,.3),y0+r(.3,1.1),vv+r(-.4,1.6),r(.6,1.1),92,r(-.05,.18))}
 for(let i=0;i<46;i++){copa(r(-22,22),r(-19,-14),r(-22,34),r(2.6,4.2),30,.2)}
}
// rocas de borde, orgánicas
for(let i=0;i<190;i++){const x=r(-7.5,7.5),v=r(-9,24),d=sd(x,v);if(S==='D'?d>-.25||d<-.8||i%3:d<.05||d>1.5)continue;if(S==='C'&&d<.9)continue;const s=S==='D'?r(.1,.22):r(.14,.62)*(d>.5?1:.6),y=alt(x,v);if(rio(x,v)<-.1&&S==='D')continue;L.roca.push({p:V(x,y+s*.25,-v),q:giro(r(-.3,.3),r(0,6),r(-.3,.3)),s:V(s*r(.9,1.4),s,s*r(.9,1.3)),c:C('#fff').multiplyScalar(r(.8,1.15))});tapa(x,v,s*2.2,.55)}
// piedras para cruzar
if(S==='A'||S==='B')for(let i=0;i<3;i++){const v=mx(RIO[0]+.15,RIO[1]+.35,i/2),x=cx(v)+[.75,-.35,.5][i],s=[.78,.72,.8][i];L.roca.push({p:V(x,-.62,-v),q:giro(0,r(0,6),0),s:V(s*1.15,.72,s),c:C(S==='B'?'#c8d4ff':'#fff6e4').multiplyScalar(1.25)});tapa(x,v,1.3,.35)}
// setas saltadoras
let setaT;
const setaG=(()=>{const p=[[0,.62],[.45,.57],[.8,.38],[1,.06],[.92,-.03],[.3,.03]].map(a=>new T.Vector2(...a)).reverse();const g=new T.LatheGeometry(p,20);const a=C('#fff'),b=C({A:'#e8483a',B:'#35e0ff',C:'#f08ab0',D:'#f0a030',E:'#e05a4a'}[S]);
 const pts=[[0,0,.2],[.5,.2,.15],[-.42,.38,.13],[-.3,-.5,.16],[.35,-.52,.12],[.72,-.2,.09],[-.75,-.1,.1],[.1,.72,.1]];
 const cap=pinta(g,(x,y,z)=>{return C('#fff').multiplyScalar(.6+.65*y)});const t=pinta(new T.CylinderGeometry(.2,.3,.9,8).translate(0,-.4,0),()=>C('#e9dcc0'));const g2=une([cap,t]),q=g2.attributes.position,uv=[];for(let i=0;i<q.count;i++)uv.push(q.getX(i)/2.1+.5,q.getZ(i)/2.1+.5);g2.setAttribute('uv',new T.Float32BufferAttribute(uv,2));{const c=document.createElement('canvas');c.width=c.height=256;const x=c.getContext('2d'),gr=x.createRadialGradient(118,112,10,128,128,128);gr.addColorStop(0,'#'+b.clone().lerp(C('#ffd9a0'),S==='B'?0:.35).getHexString());gr.addColorStop(.6,'#'+b.getHexString());gr.addColorStop(1,'#'+b.clone().multiplyScalar(.45).getHexString());x.fillStyle=gr;x.fillRect(0,0,256,256);x.fillStyle=S==='B'?'#d8fbff':'#fff4e2';for(const p of pts){x.beginPath();for(let k=0;k<=16;k++){const w=k/16*6.283,R=p[2]*122*(1+.16*Math.sin(w*3+p[0]*9));x.lineTo((p[0]/2.1+.5)*256+Math.cos(w)*R,(p[1]/2.1+.5)*256+Math.sin(w)*R*.92)}x.fill()}setaT=new T.CanvasTexture(c);setaT.colorSpace=T.SRGBColorSpace}return g2})();
const seta=(x,v,s,y=alt(x,v))=>{L.seta.push({c:S==='B'&&s<.5&&az()<.4?C('#ff70ff'):C('#fff'),p:V(x,y+s*.62,-v),q:giro(r(-.12,.12),r(0,6),r(-.12,.12)),s:V(s,s,s)});tapa(x,v,s*1.5,.6)};
if(S!=='C')seta(salt.x,salt.v,1.05);
for(let i=0;i<(S==='B'?120:S==='D'?34:40);i++){const x=r(-6.8,6.8),v=r(-8,23),d=sd(x,v);if(S==='D'?(d>-.15||d<-.75||rio(x,v)<.3):(d<.1||d>(S==='B'?1.3:2.2)||rio(x,v)<.6)||S==='C')continue;const n=1+(az()*3|0);for(let k=0;k<n;k++){const X=x+r(-.35,.35),Z=v+r(-.35,.35),s=S==='B'?r(.14,.42):r(.1,.3);seta(X,Z,s);if(S==='B')L.brillo.push({p:V(X,alt(X,Z)+s*.7,-Z),k:s*9,c:az()<.6?'#20d0e0':'#e050e8',a:.8})}}
// ---------- ruinas (C): losas irregulares, columnas y mosaico
if(S==='C'){for(let v=-10;v<25;v+=1.18)for(let x=-6;x<6;x+=1.22){const X=x+((v/1.18|0)%2)*.55+r(-.1,.1),Z=v+r(-.1,.1);if(Math.hypot(X-clr[0],Z-clr[1])<3.5)continue;const d=sd(X,Z);if(d>.05+r(-.3,.25))continue;const bor=d>-.7;if(bor&&az()<.14)continue;L.losa.push({p:V(X,-.2-(bor?r(0,.16):r(0,.04)),-Z),q:giro(bor?r(-.09,.09):0,r(-.09,.09)+(az()*4|0)*1.5708,bor?r(-.09,.09):0),s:V(r(.95,1.02),1,r(.95,1.02)),c:mc(az()<.25?C('#b8a98a'):C('#d6caa6'),C('#86a052'),bor?r(.15,.9):r(0,.35)).multiplyScalar(r(.78,1.1))});tapa(X,Z,1.1,.25);if(az()<.3)for(let k=0;k<3;k++){const a=r(0,6.28);L.hierba.push({p:V(X+Math.cos(a)*.62,-.2,-Z+Math.sin(a)*.62),q:giro(0,a,0),s:V(.5,.45,.5),c:mc(C('#4f9a40'),C('#c0d858'),az())})}}
 for(let k=0;k<3;k++){const n=[9,15,20][k],R=[.95,2.05,3.1][k];for(let i=0;i<n;i++){const a=i/n*6.283+k*.2;L.nen.push({R,k,a,n})}}
 for(const[x,v,h]of[[-3.6,4.2,2.2],[4.6,5,1],[-5,9.4,2.6],[5.6,10.6,2.8],[-4.6,16.6,1.3],[4.3,17.4,2.4],[4.4,-3.6,1.6],[-4.4,-5,2.3]]){const c=C('#d8ccaa'),m=C('#86a052');const cu=new T.CylinderGeometry(.5,.56,h+1.4,20,1),cp=cu.attributes.position;for(let i=0;i<cp.count;i++){const X=cp.getX(i),Z=cp.getZ(i),R0=Math.hypot(X,Z);if(R0>.1){const a=Math.atan2(Z,X),k=Math.round(a/6.283*20)%2?.9:1.04;cp.setX(i,X*k);cp.setZ(i,Z*k);if(cp.getY(i)>0)cp.setY(i,cp.getY(i)+.32*Math.sin(a+x)-.1)}}cu.computeVertexNormals();const g=une([cu.translate(0,(h+1.4)/2-1.4,0),new T.CylinderGeometry(.82,.9,.24,10).translate(0,-.1,0),new T.CylinderGeometry(.66,.78,.18,10).translate(0,.1,0)]);pinta(g,(X,Y,Z,n)=>mc(c,m,ss(.2,.8,n*.6+fb(X*2+x,Z*2+v)*.8-.2)).multiplyScalar(.6+.45*ss(-1,1.4,Y)));g.rotateZ(r(-.05,.05)).rotateY(r(0,1)).translate(x,0,-v);troncos.push(g);tapa(x,v,1.8,.5)}}
// ---------- huellas de una civilización: losas hundidas y monolitos
const runas=[];
if('ABE'.includes(S)){const col=S==='B'?'#9a98b4':S==='E'?'#b89c80':'#b9ab8c';
 for(let i=0;i<150&&L.losa.length<34;i++){const x=r(-4,4),v=r(-9,22),d=sd(x,v);if(d>-.55||rio(x,v)<.9||Math.hypot(x-salt.x,v-salt.v)<1.7||Math.hypot(x-clr[0],v-clr[1])<3||fb(x*.4+8,v*.4)<.47)continue;if(L.losa.some(o=>Math.hypot(o.p.x-x,-o.p.z-v)<1.02))continue;const k=r(.62,1);L.losa.push({p:V(x,alt(x,v)-.09,-v),q:giro(r(-.05,.05),r(0,6.28),r(-.05,.05)),s:V(k,.6,k),c:mc(C(col),COR[1],r(0,.4)).multiplyScalar(r(.85,1.05))});tapa(x,v,k*.95,.3)}
 for(let k=0;k<2;k++){const n=[7,13][k],R=[1.0,2.05][k];for(let i=0;i<n;i++)if(hs(i,k+2)>.16)L.nen.push({R,k,a:i/n*6.283+k*.2,n})}
 for(const[x,v,h]of[[clr[0]-4.1,10.6,1.9],[clr[0]+4.3,11.7,2.3],[clr[0]-3.5,15.6,1.6],[-4.4,1.2,1.5],[4.2,-3.6,1.7]]){const g=new T.CylinderGeometry(.42,.62,h,5,3).toNonIndexed(),p=g.attributes.position;for(let i=0;i<p.count;i++){const k=.85+.4*fb(p.getX(i)*2+x,p.getY(i)*1.5+p.getZ(i)*2+v,2);p.setX(i,p.getX(i)*k*1.15);p.setZ(i,p.getZ(i)*k*.8);if(p.getY(i)>h*.45)p.setY(i,p.getY(i)+p.getX(i)*.5)}g.computeVertexNormals();const y=alt(x,v);pinta(g,(X,Y,Z,n)=>mc(C(col).multiplyScalar(.9),COR[1],ss(.35,.9,n*.7+fb(X*3,Z*3+Y)*.5)).multiplyScalar(.55+.5*ss(-h/2,h/2,Y)));g.rotateX(.24).rotateZ(r(-.1,.1)).translate(x,y+h/2-.15,-v);troncos.push(g);tapa(x,v,1.7,.6);runas.push([x,y+h*.62,v-.62])}}
// ---------- hierba, helechos y flores
const hoja1=(n,w,l,cur,c0,c1)=>{const g=new T.BufferGeometry(),p=[],c=[];for(let i=0;i<n;i++){const a=i/n*6.283+hs(i,3),L1=l*(.7+.6*hs(i,1)),e=cur*(.6+.8*hs(i,7)),dx=Math.cos(a),dz=Math.sin(a),px=-dz*w,pz=dx*w;const b=[0,0,0],m=[dx*e*.45,L1*.62,dz*e*.45],t=[dx*e*1.15,L1*.85,dz*e*1.15];const q=[[b[0]-px,0,b[2]-pz,c0],[b[0]+px,0,b[2]+pz,c0],[m[0]+px*.8,m[1],m[2]+pz*.8,.5],[b[0]-px,0,b[2]-pz,c0],[m[0]+px*.8,m[1],m[2]+pz*.8,.5],[m[0]-px*.8,m[1],m[2]-pz*.8,.5],[m[0]-px*.8,m[1],m[2]-pz*.8,.5],[m[0]+px*.8,m[1],m[2]+pz*.8,.5],[t[0],t[1],t[2],c1]];for(const v of q){p.push(v[0],v[1],v[2]);const k=v[3]===.5?(c0+c1)/2:v[3];c.push(k,k,k)}}
 g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('color',new T.Float32BufferAttribute(c,3));const nn=new Float32Array(p.length);for(let i=1;i<nn.length;i+=3)nn[i]=1;g.setAttribute('normal',new T.BufferAttribute(nn,3));return g};
const HI={A:['#2f6a26','#7fae35','#cdd45a'],B:['#1c4a4e','#2f7f74','#7ac8a0'],C:['#2f7a40','#74b048','#d0d860'],D:['#3f7a2e','#86ac3c','#dcd45e'],E:['#6f8048','#b0a048','#e6b050']}[S].map(C);
for(let i=0;i<(S==='C'?5200:S==='D'?5200:6800)*2&&L.hierba.length<(S==='A'?2900:S==='E'?1700:2500);i++){const x=r(-7.6,7.6),v=r(-9.5,25),d=sd(x,v),q=rio(x,v),y=alt(x,v);let ok;if(S==='D')ok=d<-.02&&d>-1.0&&q>.25&&fb(x*.7+3,v*.7)>.45&&az()<.85;else if(S==='C')ok=y>AGUA+.08;else ok=q>.35&&(d>-.12||(d>-.8&&az()<.16*ss(-.8,-.1,d)));if(!ok)continue;const k=(S==='D'?r(.4,.8):r(.65,1.25)*(d<.3?.7:1));const t=fb(x*.5+20,v*.5)+r(-.2,.2);L.hierba.push({p:V(x,y-.03,-v),q:giro(0,r(0,6.28),0),s:V(k,k*.9,k),c:(t<.5?mc(HI[0],HI[1],t*2):mc(HI[1],HI[2],(t-.5)*2.4)).multiplyScalar(.45+.75*oc(x,v))})}
for(let i=0;i<150;i++){const x=r(-7,7),v=r(-9,24),d=sd(x,v),y=alt(x,v);if(S==='D'?(d>-.1||d<-.6||i%3||rio(x,v)<.4):S==='C'?(y<AGUA+.05):(d<.35||rio(x,v)<.6))continue;const k=r(.55,1.1)*(S==='D'?.6:1);L.helecho.push({p:V(x,y,-v),q:giro(r(-.1,.1),r(0,6),0),s:V(k,k,k),c:mc(HI[0],HI[1],r(.1,.9)).multiplyScalar(.95)});tapa(x,v,k,.3)}
const florG=(()=>{const a=[];for(let i=0;i<5;i++){const g=new T.CircleGeometry(.5,4).scale(.62,1,1).translate(0,.62,0).rotateX(-1.25).rotateY(i*1.2566);a.push(pinta(g,()=>C('#fff')))}a.push(pinta(new T.SphereGeometry(.26,4,3).translate(0,.12,0),()=>C('#ffcf40')));return une(a)})();
const FL={A:['#ffffff','#ffd9ec','#ffe27a','#c9b2ff'],B:['#7fe8ff','#b48cff','#ff8cf0'],C:['#ffffff','#ff9ec0','#ffe07a'],D:['#fff3d0','#ffc0a0','#ffffff'],E:['#fff3da','#c8506a','#7a86c0']}[S];
for(let g=0;g<46;g++){const X=r(-6,6),Z=r(-8,23),c=FL[az()*FL.length|0];for(let i=0;i<9;i++){const x=X+r(-.8,.8),v=Z+r(-.8,.8),d=sd(x,v),y=alt(x,v);if(S==='D'?(d>-.1||d<-.9||rio(x,v)<.4):S==='C'?y<AGUA+.1:(d<.02||rio(x,v)<.5))continue;const k=r(.09,.17);L.flor.push({p:V(x,y+r(.2,.42),-v),q:giro(r(-.35,.35),r(0,6),r(-.35,.35)),s:V(k,k,k),c:C(c)})}}
{const g=[],h=[];for(let i=0;i<420;i++){const x=r(-5,5),v=r(-9.5,22),d=sd(x,v);if(d>.1||rio(x,v)<.35||S==='C'||S==='D')continue;if(d<-.7&&az()<.6)continue;const k=r(.05,.15);g.push({p:V(x,alt(x,v)+k*.25,-v),q:giro(0,r(0,6),0),s:V(k*1.3,k*.7,k),c:C({A:'#b8a888',B:'#a8a4c0',E:'#cbb490'}[S]).multiplyScalar(r(.7,1.15))})}
 for(let i=0;i<170;i++){const x=r(-5.5,5.5),v=r(-9.5,22);if(sd(x,v)>.2||rio(x,v)<.4)continue;const k=r(.13,.24);h.push({p:V(x,(S==='C'?-.12:alt(x,v))+.05,-v),q:giro(r(-.3,.3),r(0,6),r(-.3,.3)),s:V(k,k,k),c:mc(COP[1],COP[3],az())})}
 L.guij=g;L.caidas=h}
// ---------- suelo
{const nx=S==='D'?110:84,nv=S==='D'?200:170,x0=-11.5,x1=11.5,v0=-13,v1=30,p=[],c=[],uv=[],ix=[];
 const K={A:['#8a6a42','#b8925c','#3f7030','#234a24','#5a4a34'],B:['#5a5878','#8f8aa6','#26584f','#173a40','#3a3450'],C:['#5f8a78','#8fb08c','#4f8a48','#2f7a78','#a89c78'],D:['#6e4e36','#a47c52','#82a03e','#4a3626','#3a2a20'],E:['#c79a68','#e2bf8c','#a39a50','#8a7a40','#8a5a40']}[S].map(C);
 for(let j=0;j<=nv;j++)for(let i=0;i<=nx;i++){const x=mx(x0,x1,i/nx),v=mx(v0,v1,j/nv),y=alt(x,v),d=sd(x,v),q=rio(x,v);p.push(x,y,-v);uv.push(S==='D'?x*.42:x*.24,S==='D'?v*.09:v*.24);
  const e=x=>x,h=.12,ex=(alt(x+h,v)-alt(x-h,v))/(2*h),ev=(alt(x,v+h)-alt(x,v-h))/(2*h),pend=Math.hypot(ex,ev);let k;
  if(S==='D'){k=mc(K[0],K[1],fb(x*2.6,v*.45)*1.5-.25);k=mc(k,K[2],ss(.52,.68,fb(x*.7+3,v*.7))*ss(-1.7,-.5,d)*.9);k=mc(k,K[3],ss(-.25,.3,d));if(q<.3)k=mc(k,C('#d9b27c'),ss(.4,-.1,q)*ss(.1,-.3,d))}
  else if(S==='C'){k=mc(K[3],K[4],fb(x*.6,v*.6)*1.1-.1);k=mc(k,K[2],ss(AGUA-.1,AGUA+.25,y))}
  else{k=mc(K[0],K[1],fb(x*1.1,v*1.1)*1.6-.3);if(S==='B')k=mc(k,C('#5fe8c8'),ss(.55,.72,fb(x*1.7+40,v*1.7))*.4);const bo=ss(-.45,.25,d+(fb(x*2.5,v*2.5)-.5)*.9);k=mc(k,mc(K[3],K[2],fb(x*.9,v*.9)*1.5-.2),bo);k=mc(k,K[4],ss(.7,1.5,pend)*.7+ss(.35,-.1,q)*.8)}
  k.multiplyScalar(.35+.75*oc(x,v));if(S!=='D'&&S!=='C')k.multiplyScalar(.82+.18*ss(.0,-.9,d)+ss(.2,1,d)*.12);c.push(k.r,k.g,k.b)}
 for(let j=0;j<nv;j++)for(let i=0;i<nx;i++){const a=j*(nx+1)+i,b=a+1,d=a+nx+1,e=d+1;if(S==='D'&&Math.max(p[a*3+1],p[b*3+1],p[d*3+1],p[e*3+1])<-5.5)continue;ix.push(a,b,e,a,e,d)}
 const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('color',new T.Float32BufferAttribute(c,3));g.setAttribute('uv',new T.Float32BufferAttribute(uv,2));g.setIndex(ix);g.computeVertexNormals();
 const m=new T.Mesh(g,mat({vertexColors:true,map:detalle},TOON));m.receiveShadow=true;m.castShadow=S==='D';esc.add(m)}
lote(new T.IcosahedronGeometry(1,0),L.guij,{sombra:false});setTimeout(()=>0);
// ---------- agua: transparencia y espuma según la profundidad, precalculadas en los vértices
if(S!=='D'){const nx=S==='C'?80:84,nv=S==='C'?150:32,v0=S==='C'?-13:RIO[0]-3,v1=S==='C'?30:RIO[1]+3,p=[],c=[],ix=[],uv=[];const K={A:['#7fd0b8','#1d6a6c'],B:['#58e0e0','#143a6a'],C:['#7ff0d8','#0b8a98'],E:['#a8d8d0','#5a9ab0']}[S].map(C);
 for(let j=0;j<=nv;j++)for(let i=0;i<=nx;i++){const x=mx(-11.5,11.5,i/nx),v=mx(v0,v1,j/nv);const h=AGUA-alt(x,v);let k=mc(K[0],K[1],ss(.05,S==='C'?1.7:.8,h));let a=S==='C'?mx(.35,.74,ss(0,1.6,h)):mx(.45,.85,ss(0,.7,h));const f=ss(.16,.02,h); k=mc(k,C(S==='B'?'#a8f4ff':'#ffffff'),f*.8);a=cl(a+f*.4);p.push(x,AGUA,-v);c.push(k.r,k.g,k.b,a);uv.push(x*.2,v*.2)}
 for(let j=0;j<nv;j++)for(let i=0;i<nx;i++){const a=j*(nx+1)+i;ix.push(a,a+1,a+nx+2,a,a+nx+2,a+nx+1)}
 const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute(p,3));g.setAttribute('color',new T.Float32BufferAttribute(c,4));g.setAttribute('uv',new T.Float32BufferAttribute(uv,2));g.setIndex(ix);g.computeVertexNormals();
 const m=new T.Mesh(g,mat({vertexColors:true,transparent:true,depthWrite:false}));m.receiveShadow=true;m.renderOrder=1;esc.add(m);
 {const n=512,N=5,P2=[];for(let j=0;j<N;j++)for(let i=0;i<N;i++)P2.push([(i+hs(i,j+50))/N,(j+hs(i+50,j))/N]);const c=document.createElement('canvas');c.width=c.height=n;const q=c.getContext('2d'),d=q.createImageData(n,n);for(let j=0;j<n;j++)for(let i=0;i<n;i++){const u=i/n+.02*Math.sin(j/n*12.566),w=j/n+.02*Math.sin(i/n*12.566);let a=9,b=9;for(const o of P2){let X=Math.abs(u-o[0]),Y=Math.abs(w-o[1]);X=Math.min(X,1-X);Y=Math.min(Y,1-Y);const e=Math.sqrt(X*X+Y*Y);if(e<a){b=a;a=e}else if(e<b)b=e}const k=Math.pow(ss(.05,0,b-a),1.6)*(.25+.75*(.5+.25*Math.sin(i/n*12.566+1.7*Math.sin(j/n*6.283))+.25*Math.sin(j/n*12.566+1.3*Math.sin(i/n*6.283))))*255,z=(j*n+i)*4;d.data[z]=d.data[z+1]=d.data[z+2]=k;d.data[z+3]=255}q.putImageData(d,0,0);const t=new T.CanvasTexture(c);t.wrapS=t.wrapT=T.RepeatWrapping;t.repeat.set(1.15,1.15);t.anisotropy=8;const k=new T.Mesh(g.clone(),new T.MeshBasicMaterial({map:t,color:S==='B'?'#2a7f90':S==='E'?'#6a7a78':'#5f8f88',transparent:true,opacity:S==='B'?.55:S==='E'?.6:.42,blending:T.AdditiveBlending,depthWrite:false}));k.position.y=.01;k.renderOrder=2;esc.add(k)}
 // destellos sobre el agua
 const de=[];for(let i=0;i<(S==='C'?420:90);i++){const x=r(-8,8),v=r(v0,v1);if(AGUA-alt(x,v)<.15||(S==='C'&&sd(x,v)<.4))continue;const k=r(.05,.2);de.push({p:V(x,AGUA+.02,-v),q:giro(-1.5708,0,r(-.3,.3)),s:V(k*3,k*.35,1),c:C(S==='B'?'#bfefff':'#ffffff')})}
 lote(new T.CircleGeometry(1,8),de,{m:new T.MeshBasicMaterial({transparent:true,opacity:.42,depthWrite:false}),sombra:false})}
// ---------- dibujar los lotes
const hojaG=(()=>{const g=new T.BufferGeometry();g.setAttribute('position',new T.Float32BufferAttribute([0,0,-.62, 0,-.02,.62, .3,.1,-.05, 0,0,-.62, -.3,.1,-.05, 0,-.02,.62],3));g.computeVertexNormals();const n=g.attributes.normal;for(let i=0;i<n.count;i++)n.setXYZ(i,0,1,0);return g})();
{const t=une(troncos.filter(g=>g.attributes.color));const m=new T.Mesh(t,mat({vertexColors:true},TOON));m.castShadow=m.receiveShadow=true;esc.add(m);if(TOON){const g=t.clone(),p=g.attributes.position,n=g.attributes.normal;for(let i=0;i<p.count;i++)p.setXYZ(i,p.getX(i)+n.getX(i)*.05,p.getY(i)+n.getY(i)*.05,p.getZ(i)+n.getZ(i)*.05);esc.add(new T.Mesh(g,new T.MeshBasicMaterial({color:'#3b2a2a',side:T.BackSide})))}}
lote(roca,L.roca,{linea:.05});lote(new T.IcosahedronGeometry(1,1),L.nucleo,{linea:.12});lote(hojaG,L.hojas.concat(L.caidas),{doble:true});
lote(hoja1(6,.045,.42,.36,.42,1.15),L.hierba,{doble:true,sombra:false});
lote((()=>{const a=[];for(let i=0;i<8;i++){const g=hoja1(1,.13,.42,.95,.5,1.2);g.rotateY(i*.785+hs(i,9)*.3-hs(0,3));a.push(g)}return une(a)})(),L.helecho,{doble:true});
lote(florG,L.flor,{doble:true,sombra:false});lote(setaG,L.seta,{linea:.05,p:{map:setaT,...(S==='B'?{emissive:'#ffffff',emissiveMap:setaT,emissiveIntensity:.55}:{})}});
if(S!=='D'){const g=(()=>{const s=new T.Shape(),q=[[-.5,-.44],[-.1,-.52],[.46,-.47],[.52,.1],[.47,.48],[-.05,.52],[-.5,.46],[-.53,0]];q.forEach((a,i)=>i?s.lineTo(a[0],a[1]):s.moveTo(a[0],a[1]));const e=new T.ExtrudeGeometry(s,{depth:.34,bevelEnabled:true,bevelSize:.05,bevelThickness:.05,bevelSegments:1});e.rotateX(-1.5708).translate(0,-.18,0);return pinta(e,(x,y,z,n)=>C('#fff').multiplyScalar((.45+.55*ss(-.2,.15,y))*(.88+.2*fb(x*5,z*5))))})();lote(g,L.losa);
 const an=L.nen.map(o=>{const s=new T.Shape(),w=[.85,1,.95][o.k]/1,da=6.283/o.n*.485,R0=o.R-w/2+.03,R1=o.R+w/2-.03;s.absarc(0,0,R1,-da,da,false);s.absarc(0,0,R0,da,-da,true);const e=new T.ExtrudeGeometry(s,{depth:.3,bevelEnabled:true,bevelSize:.02,bevelThickness:.03,bevelSegments:1,curveSegments:3});const c=mc(C(S==='B'?(o.k?'#8f8cae':'#6f6a94'):S==='E'?(o.k?'#b8987a':'#b86a50'):o.k===1?(o.a*10|0)%2?'#4f9aa0':'#d8cba4':'#cfc19a'),C('#8fa060'),r(0,.4)).multiplyScalar(r(.88,1.08));pinta(e,(x,y,z)=>c.clone().multiplyScalar(.5+.5*ss(0,.3,z)));return e.rotateZ(o.a).rotateX(-1.5708).translate(clr[0],(S==='C'?-.36:-.24+alt(clr[0],clr[1]))+r(-.03,.03),-clr[1])});const e=new T.CylinderGeometry(.48,.5,.34,24);pinta(e,()=>C('#e9b84a'));e.translate(clr[0],S==='C'?-.18:alt(clr[0],clr[1])-.1,-clr[1]);an.push(e);const m=new T.Mesh(une(an),mat({vertexColors:true}));m.castShadow=m.receiveShadow=true;esc.add(m);if(S==='C'){
 // nenúfares y carpas
 const ne=[],s=new T.Shape();s.moveTo(0,0);s.absarc(0,0,1,.28,6.0,false);s.lineTo(0,0);const ng=new T.ShapeGeometry(s,10);ng.rotateX(-1.5708);pinta(ng,(x,y,z)=>C('#fff').multiplyScalar(.75+.3*Math.hypot(x,z)));for(let i=0;i<120;i++){const x=r(-7,7),v=r(-9,24);if(sd(x,v)<.75||alt(x,v)>AGUA-.3)continue;const k=r(.22,.62);ne.push({p:V(x,AGUA+.03,-v),q:giro(0,r(0,6),0),s:V(k,1,k),c:mc(C('#3f9a4a'),C('#a8c850'),az())});if(az()<.35)L.flor.push({p:V(x,AGUA+.12,-v),q:giro(0,r(0,6),0),s:V(k*.45,k*.45,k*.45),c:C('#ffb0d0')})}
 {const lo=[];for(const[n,R,y,c]of[[8,1.25,.05,'#ff7fae'],[7,.95,.16,'#ffa8c8'],[6,.62,.28,'#ffe0ea']])lo.push({p:V(salt.x,y,-salt.v),q:giro(0,n,0),s:V(R,R,R),c:C(c)},{p:V(salt.x,y+.03,-salt.v),q:giro(0,n+.6,0),s:V(R*.93,R,R*.93),c:C(c)});lote(florG,lo,{doble:true})}lote(ng,ne);lote(florG,L.flor.slice(-40),{doble:true});
 const pz=[];for(const[x,v,a]of[[-4.2,-1.5,.5],[-4.9,-.2,.9],[5.1,7.6,2.4],[4.3,1,-.6],[-4.4,13,3.4]])pz.push({p:V(x,AGUA-.06,-v),q:giro(0,a,0),s:V(.16,.12,.55),c:C(az()<.6?'#ff7a30':'#fff4e0')});lote(new T.SphereGeometry(1,8,6),pz,{sombra:false})}}
if(S==='D'||S==='E'){ // puente de tablas atadas
 const ta=[],n=11,y0=S==='D'?-.05:.02;for(let i=0;i<n;i++){const t=i/(n-1),v=mx(RIO[0]-(S==='D'?.5:.7),RIO[1]+(S==='D'?1.1:1.2),t);if(i===7)continue;ta.push({p:V(cx(v)*.75+.25,y0+.2-Math.sin(t*3.14)*.4,-v),q:giro(0,r(-.09,.09),r(-.05,.05)),s:V(r(2.1,2.5),.11,.36),c:C(S==='D'?'#c89a62':'#c58a52').multiplyScalar(r(.75,1.15))})}lote(pinta(new T.BoxGeometry(1,1,1),()=>C('#fff')),ta,{linea:.05});
 for(const l of[-1,1]){const pt=[];for(let i=0;i<=6;i++){const t=i/6,v=mx(RIO[0]-.7,RIO[1]+1.2,t);pt.push(V(cx(v)*.75+.25+l*1.2,.55-Math.sin(t*3.14)*.45,-v))}const g=new T.Mesh(new T.TubeGeometry(new T.CatmullRomCurve3(pt),16,.05,5),mat({color:'#e0c890'},TOON));g.castShadow=true;esc.add(g)}}
// ---------- criaturas, bola y luz
const suelo=(x,v)=>S==='C'?0:Math.max(alt(x,v),S==='D'?-.4:-.2);
function bicho(x,v,a){const G=new T.Group(),k={A:['#5f9a3a','#b8d858'],B:['#6a58b8','#8ff8e0'],C:['#3f9a70','#ffe08a'],D:['#a8622e','#f0c860'],E:['#7a5a8a','#f0c0a0']}[S],b=mat({color:k[0]},TOON),n=mat({color:k[1],...(S==='B'?{emissive:k[1],emissiveIntensity:.7}:{})},TOON),ne=new T.MeshBasicMaterial({color:'#141018'}),bl=new T.MeshBasicMaterial({color:'#fffbe8'});const gs=[];const es=(R,m,p,q)=>{const g=new T.SphereGeometry(R,m===b?12:9,m===b?9:6);g.scale(...q);g.translate(...p);const c=m.color;pinta(g,(x,y)=>c.clone().multiplyScalar(m===b?.7+.4*ss(0,1,y):1));gs.push(g)};
 es(.62,b,[0,.42,0],[1.08,.85,1]);es(.4,n,[0,.3,.36],[1.1,.75,.7]);for(const l of[-1,1]){es(.23,b,[l*.33,.86,.3],[1,1,1]);es(.17,bl,[l*.34,.95,.4],[1,1,1]);es(.085,ne,[l*.34,1.03,.52],[1,1,1]);es(.25,b,[l*.56,.14,.38],[1.1,.5,1.3])}
 for(let i=0;i<4;i++){const g=hojaG.clone().scale(.62,.62,.52).translate(0,0,.32).rotateX(-.3).rotateY([-.95,.95,2.5,-2.5][i]+3.14159).translate(0,1.02,-.12);const c=i%2?COP[2]:COP[1];pinta(g,()=>c);gs.push(g)}
 const u=une(gs),cu=new T.Mesh(u,mat({vertexColors:true,side:T.DoubleSide,...(S==='B'?{emissive:'#4030a0',emissiveIntensity:.35}:{})},TOON));cu.castShadow=true;G.add(cu);
 if(TOON){const g=une(gs.slice(0,2).concat(gs.slice(2,3),gs.slice(5,6),gs.slice(6,7),gs.slice(9,10))),p=g.attributes.position,n=g.attributes.normal;for(let i=0;i<p.count;i++)p.setXYZ(i,p.getX(i)+n.getX(i)*.05,p.getY(i)+n.getY(i)*.05,p.getZ(i)+n.getZ(i)*.05);G.add(new T.Mesh(g,new T.MeshBasicMaterial({color:'#3b2a2a',side:T.BackSide})))}
 G.position.set(x,suelo(x,v),-v);G.rotation.y=a;esc.add(G)}
bicho(clr[0]-1.7,11.4,-.5+.9);bicho(clr[0]+1.6,13.4,-.35);
const bx=jug.x,bv=jug.v,by=suelo(bx,bv)+.5;
{const c=document.createElement('canvas');c.width=512;c.height=256;const g=c.getContext('2d');const base={A:'#f3ead2',B:'#e6f2ff',C:'#fbf3e0',D:'#f7e7c6',E:'#fff6e2'}[S],oro=S==='B'?'#48e6ff':'#e2a63a';g.fillStyle=base;g.fillRect(0,0,512,256);g.strokeStyle=oro;g.lineWidth=13;for(let k=0;k<4;k++){g.beginPath();for(let i=0;i<=512;i+=4){const y=128+Math.sin(i/512*6.283*2+k*1.57)*78;i?g.lineTo(i,y):g.moveTo(i,y)}g.stroke()}g.fillStyle=oro;for(let i=0;i<8;i++){g.beginPath();g.arc(i*64+32,128,13,0,7);g.fill()}const t=new T.CanvasTexture(c);t.colorSpace=T.SRGBColorSpace;
 const m=new T.Mesh(new T.SphereGeometry(.5,32,22),S==='E'?mat({map:t},true):new T.MeshPhongMaterial({map:t,shininess:90,specular:'#8a8068',...(S==='B'?{emissive:'#2a6aa0',emissiveIntensity:.5}:{})}));m.position.set(bx,by,-bv);m.rotation.set(.5,.8,.5);m.castShadow=true;esc.add(m);if(TOON){const o=new T.Mesh(new T.SphereGeometry(.56,24,16),new T.MeshBasicMaterial({color:'#3b2a2a',side:T.BackSide}));o.position.copy(m.position);esc.add(o)}}
// ---------- brillos y rayos: láminas transparentes, sin efectos de pantalla
const gl=(()=>{const c=document.createElement('canvas');c.width=c.height=128;const g=c.getContext('2d'),q=g.createRadialGradient(64,64,0,64,64,64);q.addColorStop(0,'rgba(255,255,255,1)');q.addColorStop(.18,'rgba(255,255,255,.5)');q.addColorStop(.5,'rgba(255,255,255,.13)');q.addColorStop(1,'rgba(255,255,255,0)');g.fillStyle=q;g.fillRect(0,0,128,128);return new T.CanvasTexture(c)})();
const lum=(x,y,v,k,c,a=1)=>L.vela.push({x,y,v,k,c,a});
const lx=bx+.95,lv=bv+.55;{const e=new T.Mesh(new T.SphereGeometry(.17,12,8),new T.MeshBasicMaterial({color:S==='E'?'#ffb020':'#fff8dc',toneMapped:false}));e.position.set(lx,by+.2,-lv);esc.add(e);lum(lx,by+.25,lv,1.5,'#ffc850',1);lum(lx,by+.25,lv,4,'#ff9a30',.35);for(let i=1;i<9;i++){const a=.52-i*.16;lum(bx+Math.cos(a)*1.08,by+.15,bv+Math.sin(a)*1.08,.75-i*.07,'#ffb840',.42-i*.04)}}
for(const[x,v]of[[cx(1)-1.3,1],[cx(9)-.2,8.7],[clr[0],12.5],[cx(17),17],[cx(-4.5)+1,-4.3],[cx(20),20]]){const y=suelo(x,v)+.55;if(S==='E'){lum(x,y,v,1.5,'#ff9010');lum(x,y,v,.7,'#fff0a0')}else{lum(x,y,v,.42,'#fff3b0',1);lum(x,y,v,1.4,S==='B'?'#ffb030':'#ffcf50',S==='B'?1:.75)}}
for(let i=0;i<(S==='B'?110:55);i++)lum(r(-6.5,6.5),r(.6,3),r(-8,22),r(.08,.2),S==='B'?(az()<.5?'#8ff8ff':'#ffe890'):'#fff2c0',r(.4,.9));
for(const b of L.brillo)L.vela.push({x:b.p.x,y:b.p.y,v:-b.p.z,k:b.k,c:b.c,a:b.a*.75});
if(S==='B'){lum(salt.x,1,salt.v,5.5,'#20b8d8',.5);for(let i=0;i<9;i++)lum(r(-6,6),-.4,r(RIO[0],RIO[1]),r(1.5,3),'#1890ff',.25)}
for(const q of runas){lum(q[0],q[1]+.5,q[2]+.3,.95,{A:'#58ffd0',B:'#50f0ff',E:'#40b0a0'}[S],S==='B'?.9:.5)}
if('ABE'.includes(S))lum(clr[0],.3,clr[1],3.4,{A:'#ffd060',B:'#40e8ff',E:'#ffc860'}[S],S==='B'?.7:.28);
if(S!=='E')for(const o of[0]){const g=new T.PlaneGeometry(1,1);g.rotateX(-1.5708);const m=new T.InstancedMesh(g,new T.MeshBasicMaterial({map:gl,transparent:true,blending:T.AdditiveBlending,depthWrite:false}),L.vela.length);L.vela.forEach((l,i)=>{M4.compose(V(l.x,l.y,-l.v),giro(.17,0,0),V(l.k,1,l.k));m.setMatrixAt(i,M4);m.setColorAt(i,C(l.c).multiplyScalar(l.a))});m.frustumCulled=false;m.renderOrder=5;esc.add(m)}
else{const m=new T.InstancedMesh(new T.PlaneGeometry(1,1).rotateX(-1.5708),new T.MeshBasicMaterial({map:gl,transparent:true,depthWrite:false}),L.vela.length);L.vela.forEach((l,i)=>{M4.compose(V(l.x,l.y,-l.v),giro(.17,0,0),V(l.k,1,l.k));m.setMatrixAt(i,M4);m.setColorAt(i,C(l.c))});m.renderOrder=5;m.frustumCulled=false;esc.add(m)}
if('AD'.includes(S)||S==='C'){const c=document.createElement('canvas');c.width=128;c.height=256;const g=c.getContext('2d'),d=g.createImageData(128,256);for(let j=0;j<256;j++)for(let i=0;i<128;i++){const a=Math.sin(i/127*3.1416)**2*Math.sin(j/255*3.1416)*(.4+.6*fb(i*.07,2));const q=(j*128+i)*4;d.data[q]=d.data[q+1]=d.data[q+2]=255;d.data[q+3]=a*255}g.putImageData(d,0,0);const t=new T.CanvasTexture(c);
 for(const[x,v,w,l,o]of[[-3.6,17,2.6,17,.3],[.2,14,1.8,18,.24],[3.8,9,2.8,17,.26],[-4.6,3,2.2,14,.24]]){const m=new T.Mesh(new T.PlaneGeometry(w,l).rotateX(-1.5708),new T.MeshBasicMaterial({map:t,color:P.sol,transparent:true,opacity:o*(S==='C'?.55:1),blending:T.AdditiveBlending,depthWrite:false}));m.position.set(x,4.2,-v);m.rotation.y=(P.dir[0]<0?.5:-.5);m.renderOrder=6;esc.add(m)}}
if(S==='D'){const n=document.createElement('canvas');n.width=n.height=256;const g=n.getContext('2d'),d=g.createImageData(256,256);for(let j=0;j<256;j++)for(let i=0;i<256;i++){const q=(j*256+i)*4,k=Math.hypot(i-128,j-128)/128;d.data[q]=d.data[q+1]=d.data[q+2]=255;d.data[q+3]=255*cl((fb(i*.02,j*.02)-.3)*1.8)*ss(1,.3,k)}g.putImageData(d,0,0);const t=new T.CanvasTexture(n);for(let i=0;i<13;i++){const m=new T.Mesh(new T.PlaneGeometry(1,1).rotateX(-1.5708),new T.MeshBasicMaterial({map:t,color:'#f6fbf2',transparent:true,opacity:.55,depthWrite:false}));m.scale.set(r(12,20),1,r(8,14));m.position.set(r(-13,13),r(-12,-6),-r(-14,28));m.renderOrder=2;esc.add(m)}}
// ---------- cámara del juego: casi cenital, 12,5 m de ancho
const cam=new T.PerspectiveCamera(2*Math.atan(12.5/(W/H)/2/19)*57.2958,W/H,.5,90),inc=80*Math.PI/180,foco=V(0,0,-3.6);cam.position.copy(foco).add(V(0,Math.sin(inc)*19,Math.cos(inc)*19));cam.lookAt(foco);
const ren=new T.WebGLRenderer({antialias:true,preserveDrawingBuffer:true});ren.setPixelRatio(1);ren.setSize(W,H,false);ren.shadowMap.enabled=true;ren.shadowMap.type=T.PCFShadowMap;ren.toneMapping=T.ACESFilmicToneMapping;ren.toneMappingExposure={A:1.05,B:1.35,C:.98,D:1,E:1.0}[S];document.body.appendChild(ren.domElement);
try{ren.render(esc,cam);ren.shadowMap.autoUpdate=false;ren.render(esc,cam);const i=ren.info.render;window.info={s:S,tris:i.triangles,llamadas:i.calls,texturas:ren.info.memory.textures,hojas:L.hojas.length,hierba:L.hierba.length};
 const b=await new Promise(k=>ren.domElement.toBlob(k,'image/png'));await fetch('/estilo-'+S,{method:'POST',body:b});window.listo=true}catch(e){window.fallo=e.message}
