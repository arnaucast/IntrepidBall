"""Pasa los modelos de Blender al juego: mallas en hechos/juego/*.bin y texturas juntas (atlas) en Assets/_Juego/Texturas.
Formato .bin: nº vértices, nº triángulos, nº huesos | por vértice 3f posición, 3f normal, 2f uv, 1f viento, 4i huesos, 4f pesos | 3i por triángulo | por hueso: padre (i), 3f posición."""
import struct
JUEGO = os.path.join(HECHOS_DIR, 'juego'); os.makedirs(JUEGO, exist_ok=True); TEX = os.path.join(RAIZ, 'Assets', '_Juego', 'Texturas')
def pasa(o, n, caja=(0, 0, 1), viento=None, huesos=None, mueve_a=(0, 0, 0)):
    """caja: x, y, lado dentro del atlas (0-1)."""
    d = o.data; d.calc_loop_triangles(); uv = d.uv_layers.active.data; P, N = datos(d); P = P - np.array(mueve_a); w = np.zeros(len(P)) if viento is None else np.clip(viento(P), 0, 1); clave = {}; V_ = []; T = []; nom = list(huesos) if huesos else []
    gr = {g.index: nom.index(g.name) for g in o.vertex_groups if g.name in nom}
    for t in d.loop_triangles:
        q = []
        for l in t.loops:
            vi = d.loops[l].vertex_index; u = uv[l].uv; k = (vi, round(u.x, 5), round(u.y, 5))
            if k not in clave:
                clave[k] = len(V_); pes = sorted(((g.weight, gr[g.group]) for g in d.vertices[vi].groups if g.group in gr), reverse=True)[:4]; s = sum(x for x, _ in pes) or 1; pes = [(x / s, b) for x, b in pes] + [(0, 0)] * (4 - len(pes))
                V_.append(struct.pack('<9f4i4f', P[vi][0], P[vi][2], P[vi][1], N[vi][0], N[vi][2], N[vi][1], caja[0] + u.x * caja[2], caja[1] + u.y * caja[2], w[vi], *[b for _, b in pes], *[x for x, _ in pes]))
            q.append(clave[k])
        T.append(struct.pack('<3i', q[0], q[2], q[1]))
    b = struct.pack('<3i', len(V_), len(T), len(nom)) + b''.join(V_) + b''.join(T)
    for h in nom: pa, p = huesos[h]; b += struct.pack('<i3f', nom.index(pa) if pa else -1, p[0], p[2], p[1])
    open(os.path.join(JUEGO, n + '.bin'), 'wb').write(b); print(n, len(V_), 'vért', len(T), 'tri')
def lee_px(n, lado):
    i = bpy.data.images.load(os.path.join(HECHOS_DIR, n + '.png'), check_existing=False); i.colorspace_settings.name = 'Non-Color'; i.alpha_mode = 'CHANNEL_PACKED'; L = i.size[0]; a = np.array(i.pixels[:]).reshape(L, L, 4); bpy.data.images.remove(i)
    while a.shape[0] > lado: a = (a[::2, ::2] + a[1::2, ::2] + a[::2, 1::2] + a[1::2, 1::2]) / 4
    return a
def atlas(nombre, lado, sitios):
    for suf in ('_c', '_n'):
        A = np.zeros((lado, lado, 4)); A[:, :, :] = (.3, .3, .3, 1) if suf == '_c' else (.5, .5, 1, 1)
        for n, (x, y, k) in sitios.items(): px = lee_px(n + suf, int(k * lado)); X, Y = int(x * lado), int(y * lado); A[Y:Y + px.shape[0], X:X + px.shape[1]] = px
        i = bpy.data.images.new('atl', lado, lado, alpha=True); i.alpha_mode = 'CHANNEL_PACKED'; i.colorspace_settings.name = 'Non-Color'; i.pixels = A.ravel(); i.filepath_raw = os.path.join(DESTINO, nombre + suf + '.png'); i.file_format = 'PNG'; i.save(); bpy.data.images.remove(i)
DESTINO = TEX
c4 = .25; c8 = .125
ENTORNO = dict(arbol=(0, 0, .5), arbol_b=(.5, 0, c4), arbusto=(.75, 0, c4), arbusto_b=(.5, c4, c4), arbusto_bayas=(.75, c4, c4), roca_a=(0, .5, c4), roca_b=(c4, .5, c4), muro=(.5, .5, c4), tocon=(.75, .5, c4), tronco_caido=(0, .75, c4), zarza=(c4, .75, c4), flor_abierta=(.5, .75, c4), flor_cerrada=(.75, .75, c4))
ERIZOS = dict(erizo=(0, 0, .5), erizo_bola=(.5, 0, .5), erizo_herido=(0, .5, .5), erizo_bola_herido=(.5, .5, .5))
PIEZAS = dict(balsa=(0, 0, .5), mariquita=(.5, 0, c4), rana=(.75, 0, c4), rana_dormida=(.5, c4, c4), pajaro=(.75, c4, c4), raiz_gira=(0, .5, c4), pendulo=(c4, .5, c4), palo_gira=(.5, .5, c4), hoja_planeo=(.75, .5, c4), fuente=(0, .75, c4), raiz_seca=(c4, .75, c4), ala=(.5, .75, c8), cristal=(.625, .75, c8), coraza=(.5, .875, c8), hierba=(.625, .875, c8), helecho=(.75, .75, c8), brote_hoja=(.875, .75, c8), losa_a=(.75, .875, c8), losa_b=(.875, .875, c8))
CORRUPTOS = dict(corrupto=(0, 0, .5), corrupto_bola=(.5, 0, .5), corrupto_herido=(0, .5, .5), corrupto_bola_herido=(.5, .5, .5))
ZARZAS = dict(zarza_ciervo0=(0, 0, .5), zarza_ciervo1=(.5, 0, .5), zarza_ciervo2=(0, .5, .5), raiz_viva=(.5, .5, .5))
