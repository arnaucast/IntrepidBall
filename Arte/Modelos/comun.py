"""Piezas comunes: fundir formas, pintar por vértice, aligerar y pasar color, sombra y relieve a una textura.
Aquí delante es +Y, arriba +Z y 1 = 1 metro del juego."""
import bpy, bmesh, math, os, numpy as np
from mathutils import Vector as V, Matrix, Euler
HECHOS_DIR = os.path.join(RAIZ, 'Arte', 'Modelos', 'hechos'); os.makedirs(HECHOS_DIR, exist_ok=True)
tau = 2 * math.pi
def lin(h): return np.array([((c / 12.92) if c <= .04045 else ((c + .055) / 1.055) ** 2.4) for c in (int(h[i:i+2], 16) / 255 for i in (0, 2, 4))])
def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def mez(a, b, t): t = np.asarray(t)[..., None]; return a * (1 - t) + b * t
def _h(i, s): x = np.sin(i[..., 0] * 127.1 + i[..., 1] * 311.7 + i[..., 2] * 74.7 + s * 19.3) * 43758.5453; return x - np.floor(x)
def ruido(P, e, s=0):
    p = P * e; i = np.floor(p); f = p - i; f = f * f * (3 - 2 * f); r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): r = r + _h(i + np.array([a, b, c]), s) * (f[..., 0] if a else 1 - f[..., 0]) * (f[..., 1] if b else 1 - f[..., 1]) * (f[..., 2] if c else 1 - f[..., 2])
    return r
def fb(P, e, s=0): return (ruido(P, e, s) + .5 * ruido(P, e * 2.1, s + 1) + .25 * ruido(P, e * 4.3, s + 2)) / 1.75
def ctx():
    w = bpy.context.window_manager.windows[0]; a = next(a for a in w.screen.areas if a.type == 'VIEW_3D'); return dict(window=w, area=a, region=next(r for r in a.regions if r.type == 'WINDOW'))
def limpia(col='Trabajo'):
    c = bpy.data.collections.get(col)
    if c:
        for o in list(c.objects): bpy.data.objects.remove(o)
def pon(d, n, col='Trabajo'):
    c = bpy.data.collections.get(col) or bpy.data.collections.new(col)
    if c.name not in bpy.context.scene.collection.children: bpy.context.scene.collection.children.link(c)
    o = bpy.data.objects.new(n, d); c.objects.link(o); return o
def malla(v, f, n='m', liso=True):
    d = bpy.data.meshes.new(n); d.from_pydata([tuple(x) for x in v], [], f); d.update()
    if liso: d.polygons.foreach_set('use_smooth', [True] * len(d.polygons))
    return d
class Suma:
    def __init__(s): s.v = []; s.f = []
    def bola(s, c, r, giro=(0, 0, 0), seg=20, an=12):
        R = Euler(giro).to_matrix(); r = V((r,) * 3) if isinstance(r, (int, float)) else V(r); b = len(s.v); c = V(c)
        for j in range(an + 1):
            for i in range(seg): a = i / seg * tau; t = j / an * math.pi; s.v.append(c + R @ V((r.x * math.sin(t) * math.cos(a), r.y * math.sin(t) * math.sin(a), r.z * math.cos(t))))
        for j in range(an):
            for i in range(seg): k = (i + 1) % seg; s.f.append((b + j * seg + i, b + (j + 1) * seg + i, b + (j + 1) * seg + k, b + j * seg + k))
        return s
    def tubo(s, ps, rs, lados=10, punta=False):
        ps = [V(p) for p in ps]; b = len(s.v); n = len(ps); u = None
        for i, p in enumerate(ps):
            t = (ps[min(i + 1, n - 1)] - ps[max(i - 1, 0)]).normalized()
            if u is None: u = t.cross(V((0, 0, 1)) if abs(t.z) < .9 else V((1, 0, 0))).normalized()
            u = (u - t * u.dot(t)).normalized(); w = t.cross(u)
            for k in range(lados): a = k / lados * tau; s.v.append(p + (u * math.cos(a) + w * math.sin(a)) * rs[i])
        for i in range(n - 1):
            for k in range(lados): q = (k + 1) % lados; s.f.append((b + i * lados + k, b + i * lados + q, b + (i + 1) * lados + q, b + (i + 1) * lados + k))
        if punta: # sin tapa abajo y acabado en un punto: la mitad de triángulos
            e = b + (n - 1) * lados; s.f = s.f[:-lados]; del s.v[e:]; s.v.append(ps[-1])
            for k in range(lados): s.f.append((e - lados + k, e - lados + (k + 1) % lados, e))
            return s
        s.v.append(ps[0]); c0 = len(s.v) - 1; s.v.append(ps[-1]); c1 = len(s.v) - 1; e = b + (n - 1) * lados
        for k in range(lados): q = (k + 1) % lados; s.f.append((c0, b + q, b + k)); s.f.append((c1, e + k, e + q))
        return s
    def hecha(s, n='m'): 
        d = malla(s.v, s.f, n); bm = bmesh.new(); bm.from_mesh(d); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bm.to_mesh(d); bm.free(); return d
def aplica(o):
    dg = bpy.context.evaluated_depsgraph_get(); d = bpy.data.meshes.new_from_object(o.evaluated_get(dg), depsgraph=dg); o.modifiers.clear(); o.data = d; return o
def funde(d, n, voxel=.02, suave=6):
    o = pon(d, n); m = o.modifiers.new('r', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = voxel; m.use_smooth_shade = True
    s = o.modifiers.new('s', 'SMOOTH'); s.factor = .5; s.iterations = suave; bpy.context.view_layer.update(); return aplica(o)
def datos(d): 
    n = len(d.vertices); P = np.empty(n * 3); N = np.empty(n * 3); d.vertices.foreach_get('co', P); d.vertices.foreach_get('normal', N); return P.reshape(-1, 3), N.reshape(-1, 3)
def mueve(d, P): d.vertices.foreach_set('co', P.ravel()); d.update()
def pinta(d, C, E=None):
    """C: color lineal por vértice; E: cuánto brilla (0-1)."""
    n = len(d.vertices); q = np.ones((n, 4)); q[:, :3] = np.clip(C, 0, 1); a = d.color_attributes.get('Col') or d.color_attributes.new('Col', 'FLOAT_COLOR', 'POINT'); a.data.foreach_set('color', q.ravel())
    e = np.ones((n, 4)); e[:, :3] = (np.zeros(n) if E is None else np.broadcast_to(E, n))[:, None]; b = d.color_attributes.get('Emi') or d.color_attributes.new('Emi', 'FLOAT_COLOR', 'POINT'); b.data.foreach_set('color', e.ravel())
def aligera(o, tris, n, col='Trabajo', simetria=True):
    k = pon(o.data.copy(), n, col); d = k.modifiers.new('d', 'DECIMATE'); o.data.calc_loop_triangles(); d.ratio = min(1, tris / len(o.data.loop_triangles)); d.use_symmetry = simetria; d.symmetry_axis = 'X'; d.use_collapse_triangulate = True
    bpy.context.view_layer.update(); return aplica(k)
def junta(obs, n, col='Trabajo'):
    bm = bmesh.new()
    for o in obs: t = o.data.copy(); t.transform(o.matrix_world); bm.from_mesh(t)
    d = bpy.data.meshes.new(n); bm.to_mesh(d); bm.free(); d.color_attributes.active_color_name = 'Col'; d.polygons.foreach_set('use_smooth', [True] * len(d.polygons)); return pon(d, n, col)
def tris(o): o.data.calc_loop_triangles(); return len(o.data.loop_triangles)
def mat_attr(nombre='Attr', cual='Col'):
    m = bpy.data.materials.get(nombre) or bpy.data.materials.new(nombre); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = cual; e = t.nodes.new('ShaderNodeEmission'); o = t.nodes.new('ShaderNodeOutputMaterial'); t.links.new(a.outputs['Color'], e.inputs[0]); t.links.new(e.outputs[0], o.inputs[0]); return m
def mat_final(n, alb, nor):
    m = bpy.data.materials.get(n) or bpy.data.materials.new(n); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); L = t.links.new
    o = t.nodes.new('ShaderNodeOutputMaterial'); b = t.nodes.new('ShaderNodeBsdfPrincipled'); L(b.outputs[0], o.inputs[0]); b.inputs['Roughness'].default_value = .62
    a = t.nodes.new('ShaderNodeTexImage'); a.image = alb; L(a.outputs[0], b.inputs['Base Color']); L(a.outputs[0], b.inputs['Emission Color'])
    k = t.nodes.new('ShaderNodeMath'); k.operation = 'MULTIPLY'; k.inputs[1].default_value = 2.5; q = t.nodes.new('ShaderNodeMath'); q.operation = 'SUBTRACT'; q.inputs[0].default_value = 1; L(a.outputs[1], q.inputs[1]); L(q.outputs[0], k.inputs[0]); L(k.outputs[0], b.inputs['Emission Strength'])
    i = t.nodes.new('ShaderNodeTexImage'); i.image = nor; N = t.nodes.new('ShaderNodeNormalMap'); L(i.outputs[0], N.inputs[1]); L(N.outputs[0], b.inputs['Normal']); return m
def despliega(o, margen=.012):
    vl = bpy.context.view_layer
    with bpy.context.temp_override(**ctx()):
        vl.update(); [k.select_set(False) for k in list(vl.objects) if k]
        o.select_set(True); vl.objects.active = o; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=1.15, island_margin=margen, area_weight=.3); bpy.ops.object.mode_set(mode='OBJECT')
def hornea(low, high, n, lado=512, sale=.03, muestras=24, sombra=.7):
    """Del modelo detallado al ligero: <n>_c.png (color con sombra; la transparencia es 1 - brillo) y <n>_n.png (relieve)."""
    sc = bpy.context.scene; sc.render.engine = 'CYCLES'; sc.cycles.samples = muestras; sc.cycles.device = 'CPU'; vl = bpy.context.view_layer
    if not low.data.uv_layers: despliega(low)
    m = bpy.data.materials.new('tmp'); m.use_nodes = True; nodo = m.node_tree.nodes.new('ShaderNodeTexImage'); m.node_tree.nodes.active = nodo; low.data.materials.clear(); low.data.materials.append(m)
    ocultos = [o for o in sc.objects if o not in (low, high) and not o.hide_render]
    for o in ocultos: o.hide_render = True
    im = {}
    for paso, tipo, mt in (('col', 'EMIT', mat_attr('Attr', 'Col')), ('emi', 'EMIT', mat_attr('AttrE', 'Emi')), ('nor', 'NORMAL', None), ('ao', 'AO', None)):
        i = bpy.data.images.new(n + paso, lado, lado, alpha=False, float_buffer=False); i.colorspace_settings.name = 'sRGB' if paso == 'col' else 'Non-Color'; nodo.image = i
        if mt: high.data.materials.clear(); high.data.materials.append(mt)
        with bpy.context.temp_override(**ctx()):
            vl.update(); [k.select_set(False) for k in list(vl.objects) if k]
            high.hide_set(False); low.hide_set(False); high.select_set(True); low.select_set(True); vl.objects.active = low
            bpy.ops.object.bake(type=tipo, use_selected_to_active=True, cage_extrusion=sale, max_ray_distance=sale * 2.5, margin=6, use_clear=True)
        im[paso] = np.array(i.pixels[:]).reshape(-1, 4)
    for o in ocultos: o.hide_render = False
    ao = im['ao'][:, :1]; q = np.ones((lado * lado, 4)); q[:, :3] = im['col'][:, :3] * (1 - sombra + sombra * ao); q[:, 3] = 1 - .98 * im['emi'][:, 0]
    r = []
    for suf, px, cs in (('_c', q, 'sRGB'), ('_n', im['nor'], 'Non-Color')):
        v = bpy.data.images.get(n + suf)
        if v: bpy.data.images.remove(v)
        i = bpy.data.images.new(n + suf, lado, lado, alpha=True); i.alpha_mode = 'CHANNEL_PACKED'; i.colorspace_settings.name = cs; i.pixels = px.ravel(); i.filepath_raw = os.path.join(HECHOS_DIR, n + suf + '.png'); i.file_format = 'PNG'; i.save(); r.append(i)
    for p in im: bpy.data.images.remove(bpy.data.images[n + p])
    low.data.materials.clear(); low.data.materials.append(mat_final(n, *r)); bpy.data.materials.remove(m); return low
def mira_a(c=(0, 0, .4), d=2.6, giro=(60, 0, 150), modo='MATERIAL'):
    a = ctx()['area']; s = a.spaces.active; s.shading.type = modo; s.overlay.show_floor = False; r = s.region_3d; r.view_perspective = 'PERSP'; r.view_location = c; r.view_distance = d; r.view_rotation = Euler([math.radians(x) for x in giro]).to_quaternion()
def ver_colores(): s = ctx()['area'].spaces.active; s.shading.type = 'SOLID'; s.shading.color_type = 'VERTEX'; s.shading.light = 'STUDIO'
def foto(n='vista'):
    c = ctx(); bpy.ops.wm.redraw_timer(type='DRAW_WIN_SWAP', iterations=1)
    with bpy.context.temp_override(window=c['window'], area=c['area'], region=c['region']): bpy.ops.screen.screenshot_area(filepath=os.path.join(RAIZ, 'Herramientas', 'salida', n + '.png'))
def ensena(*ns):
    for o in bpy.data.objects: o.hide_set(o.name not in ns); o.select_set(False)
