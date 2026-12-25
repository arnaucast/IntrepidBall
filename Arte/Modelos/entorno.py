"""Tocón, tronco caído, árbol, rocas, muro y arbustos. Necesita comun.py, ciervo.py (tr, cierra) y savia.py."""
import random
from mathutils import noise as _n
COR = lin('6B4630'); COR2 = lin('2F1C14'); COR3 = lin('A27A54'); MUS = lin('7E9E36'); MUS2 = lin('4C6B22'); ANI = lin('E6BE84'); ANI2 = lin('B07A42'); PIE = lin('8D8272'); PIE2 = lin('C9B99C'); PIE3 = lin('4C4640')
def corteza(P, A, z, R, sem=0):
    """Color y relieve de corteza: grietas a lo largo, con musgo por un lado."""
    k = np.stack([np.cos(A) * 2.6, np.sin(A) * 2.6, z * .55], -1); w = fb(P, 1.4, sem) * .8; q = ruido(k * 2.1 + w[:, None], 1, sem + 3); g = 1 - np.abs(q - .5) * 2; gr = ss(.72, .95, g); f = fb(P, 7, sem + 5)
    C = mez(tr(P, COR), tr(P, COR3), ss(.35, .75, f)); C = mez(C, tr(P, COR2), gr * .9); h = (1 - gr) * .05 + f * .015; return C, h
def musgo(P, N, C, h, cuanto=.5, sem=0, arriba=.3):
    m = ss(1.14 - cuanto * .8, 1.24 - cuanto * .8, fb(P, 2.3, sem + 11) * .75 + .35 * N[:, 2]) * ss(arriba - .5, arriba, N[:, 2]); f = fb(P, 16, sem + 2); return mez(C, mez(tr(P, MUS2), tr(P, MUS), f), m), h * (1 - m) + m * (.03 + .025 * f)
def anillos(P, r, C, m, cx=0, cy=0):
    d = np.hypot(P[:, 0] - cx, P[:, 1] - cy) * (1 + .1 * (fb(P, 2.5, 4) - .5)); a = .5 + .5 * np.sin(d / r * 34); T = mez(tr(P, ANI), tr(P, ANI2), a * .7); t = np.arctan2(P[:, 1] - cy, P[:, 0] - cx); T = mez(T, tr(P, COR2), ss(.05, .02, np.abs(((t * 1.27 + 9) % 1) - .5) * d) * ss(.25 * r, .5 * r, d) * .7); return mez(C, T, m)
def cilindro(R, H, na, nz, raices=0, bisel=.05, sem=0, cono=0, tapa_abajo=False, nr=6):
    """Tronco en pie: R radio, raices cuánto se abre abajo. Devuelve malla cerrada por arriba."""
    v = []; f = []
    for j in range(nz + 1):
        t = j / nz; z = H * t
        for i in range(na):
            a = i / na * tau; on = 1 + .05 * math.sin(a * 3 + sem) + .035 * math.sin(a * 5 + 2 * sem); ab = raices * math.exp(-z * 2.6 / max(.3, R)) * (.45 + .55 * max(0, math.cos(a * 5 + sem)) ** 1.5); r = R * on * (1 - cono * t) + ab
            if j == nz: r -= bisel
            v.append((r * math.cos(a), r * math.sin(a), z + (0 if j < nz else .0)))
    v = [(x, y, z - (bisel if nz * na <= k + na and False else 0)) for k, (x, y, z) in enumerate(v)]
    for j in range(nz):
        for i in range(na): p, q = j * na + i, j * na + (i + 1) % na; f.append((p, q, q + na, p + na))
    b = nz * na
    for k in range(1, nr + 1):
        e = 1 - k / nr
        if k < nr:
            c = len(v)
            for i in range(na): x, y, z = v[nz * na + i]; v.append((x * e, y * e, H))
            for i in range(na): j = (i + 1) % na; f.append((b + i, b + j, c + j, c + i))
            b = c
        else:
            v.append((0, 0, H)); c = len(v) - 1
            for i in range(na): f.append((b + i, b + (i + 1) % na, c))
    return malla(v, f)
def tocon():
    R, H = .85, 2.3; al = pon(cilindro(R, H, 200, 110, .5, .05, 1, nr=36), 'a'); d = al.data; P, N = datos(d); r = np.hypot(P[:, 0], P[:, 1]); A = np.arctan2(P[:, 1], P[:, 0]); lado = ss(.8, .5, N[:, 2]); C, h = corteza(P, A, P[:, 2], r, 1); C, h = musgo(P, N, C, h, .62 * 1, 1, .1); bajo = ss(1., .1, P[:, 2]); f = fb(P, 9, 3)
    m = bajo * ss(.5, .62, fb(P, 2.2, 8)); C = mez(C, mez(tr(P, MUS2), tr(P, MUS), f), m * lado); T = ss(.6, .9, N[:, 2]) * (P[:, 2] > H - .03) * ss(R * .97, R * .93, r); C = anillos(P, R, C, T); h = h * lado + T * .012 * np.sin(r / R * 34); C = mez(C, tr(P, COR3) * 1.15, ss(.97, 1, P[:, 2] / H) * (1 - T) * .7); mueve(d, P + N * h[:, None]); pinta(d, C)
    s = Suma(); return cierra([al], [pon(cilindro(R + .02, H, 30, 5, .5, .05, 1, nr=1), 'b')], 'tocon')
def tronco_caido():
    L, R = 4.5, .4; obs = []
    for na, nz, nr, n in ((120, 170, 22, 'a'), (14, 4, 1, 'b')):
        d = cilindro(R, L / 2, na, nz, 0, .03, 2, nr=nr); e = cilindro(R, L / 2, na, nz, 0, .03, 2, nr=nr); e.transform(Matrix.Rotation(math.pi, 4, 'Y') @ Matrix.Identity(4)); e2 = d.copy()
        v = [tuple(x.co) for x in d.vertices]; f = [tuple(p.vertices) for p in d.polygons]; k = len(v); v += [(x, y, -z) for x, y, z in v]; f += [tuple(reversed([i + k for i in p])) for p in f]; q = Suma(); q.v = [V(x) for x in v]; q.f = f
        for px, a, l in ((.9, .7, .34), (-1.2, 2.3, .26)): u = V((math.cos(a), math.sin(a), 0)); q.tubo([u * .3 + V((0, 0, px)), u * (.4 + l * .6) + V((0, 0, px + .05)), u * (.42 + l) + V((0, 0, px + .1))], [.13, .1, .085], 24 if n == 'a' else 6)
        obs.append(pon(q.hecha(), n))
    d = obs[0].data; P, N = datos(d); r = np.hypot(P[:, 0], P[:, 1]); A = np.arctan2(P[:, 1], P[:, 0]); C, h = corteza(P, A, P[:, 2], r, 4); T = ss(.7, .95, np.abs(N[:, 2])) * (np.abs(P[:, 2]) > L / 2 - .04) * ss(R * .97, R * .9, r); C = anillos(P, R, C, T); C = mez(C, tr(P, ANI), ss(.62, .66, r)); up = np.stack([N[:, 0], N[:, 2], N[:, 1]], -1); C2, h2 = musgo(P, up, C, h, .55, 6, .4); C = mez(C2, C, T); h = np.where(T > .3, 0, h2); mueve(d, P + N * h[:, None]); pinta(d, C)
    for o in obs: o.data.transform(Matrix.Rotation(math.pi / 2, 4, 'X')); o.data.transform(Matrix.Rotation(math.pi / 2, 4, 'Z')); o.data.transform(Matrix.Translation((0, 0, .36)))
    return cierra([obs[0]], [obs[1]], 'tronco_caido')
def hojas_sueltas(centros, num, tam, sem, alta, plano=.35):
    """Hojas anchas repartidas por fuera de unas bolas; cada hoja son 4 triángulos doblados por el nervio."""
    r = random.Random(sem); v = []; f = []; inf = []; nt, nx = (8, 6) if alta else (2, 2)
    for ci, (c, R) in enumerate(centros):
        c = V(c)
        for i in range(num):
            z = 1 - (i + .5) / num * 1.45; a = i * 2.39996 + ci; q = math.sqrt(max(0, 1 - z * z)); n = V((q * math.cos(a), q * math.sin(a), z)); p = c + n * R * r.uniform(.82, 1.04); g = V((0, 0, 1)); u = (g.cross(n)); u = u.normalized() if u.length > .05 else V((1, 0, 0)); t = n.cross(u) * -1; t = (t * (1 if t.z < 0 else -1) + n * plano + u * r.uniform(-.7, .7) + V((n.x, n.y, 0)) * .35).normalized(); l = t.cross(n).normalized(); m = l.cross(t).normalized(); m = m if m.dot(n) > 0 else -m; L = tam * r.uniform(.8, 1.25); W = L * .36; b = len(v); tono = r.random()
            for k in range(nt + 1):
                s = k / nt; w = W * (math.sin(math.pi * min(1, s * .86 + .1)) if alta else (.25, 1, .06)[k])
                for x in range(nx + 1): e = x / nx * 2 - 1; v.append(p + t * L * (s - .35) + l * w * e + m * (.22 * W * abs(e) * (1 if alta else 1) * (w / W) + L * .18 * (s - s * s) * 2)); inf.append((tono, s, e, z))
            for k in range(nt):
                for x in range(nx):
                    o = b + k * (nx + 1) + x; q4 = (o, o + 1, o + nx + 2, o + nx + 1); fn = (v[q4[1]] - v[q4[0]]).cross(v[q4[3]] - v[q4[0]]); f.append(q4 if fn.dot(m) > 0 else q4[::-1])
    return malla(v, f), np.array(inf)
def pinta_hojas(d, I, a, b, c):
    P, N = datos(d); t, s, e, z = I.T; C = mez(tr(P, lin(a)), tr(P, lin(b)), np.clip(t * .6 + .5 * ss(-.4, .9, z) - .05, 0, 1)); C = mez(C, tr(P, lin(c)), ss(.75, 1, t) * .7); q = np.abs(e); ner = np.maximum(ss(.13, .04, q), .5 * ss(.12, .04, np.abs(((s * 5 - q * 1.2) % 1) - .5))); C = C * (.72 + .4 * s)[:, None]; C = mez(C, C * 1.6 + .03, ner * .6); pinta(d, C)
def nucleo(centros, k, sg, an, col):
    s = Suma()
    for c, R in centros: s.bola(c, (R * k,) * 2 + (R * k * .9,), seg=sg, an=an)
    d = malla(s.v, s.f); P, N = datos(d); pinta(d, mez(tr(P, lin(col) * .6), tr(P, lin(col)), ss(-.2, 1, N[:, 2]))); return d
def arbusto(n, bayas=False):
    ce = [((0, 0, .42), .5), ((.48, .12, .3), .36), ((-.42, .2, .32), .38), ((.05, -.45, .28), .36)]; par = []
    for alta in (True, False):
        d, I = hojas_sueltas(ce, 26, .36, 5, alta); pinta_hojas(d, I, *(('3F6B22', '8DB03A', 'C7C04A') if not bayas else ('2F6440', '6FA558', 'A9C860'))); o = [pon(d, 'h'), pon(nucleo(ce, .8, 24 if alta else 8, 12 if alta else 4, '35521F'), 'n')]
        if bayas:
            s = Suma(); r = random.Random(3)
            for i in range(13): c, R = ce[i % 4]; a = i * 2.4; z = r.uniform(.3, .9); q = math.sqrt(1 - z * z); s.bola(V(c) + V((q * math.cos(a), q * math.sin(a), z)) * R * 1.08, .062, seg=14 if alta else 5, an=8 if alta else 3)
            e = malla(s.v, s.f); P, N = datos(e); pinta(e, mez(tr(P, lin('A3162A')), tr(P, lin('FF5A4A')), ss(.1, .9, N[:, 2]))); o.append(pon(e, 'b'))
        par.append(o)
    return cierra(par[0], par[1], n)
def arbol():
    H = 4.6; ce = [((0, 0, 5.5), 1.45), ((1.25, .3, 4.9), 1.05), ((-1.15, .55, 5.0), 1.1), ((.1, -1.3, 4.8), 1.05), ((.2, 1.25, 4.9), 1.0)]; par = []; ra = [((0, 0, 2.7), (.7, .2, 3.9), (1.2, .3, 4.7)), ((0, 0, 2.9), (-.6, .3, 4.0), (-1.1, .5, 4.8)), ((0, 0, 3.1), (.1, -.7, 4.1), (.1, -1.2, 4.6))]
    for alta in (True, False):
        a = pon(cilindro(.46, H, 150 if alta else 20, 160 if alta else 6, .55, .05, 3, .5, nr=1), 't'); s = Suma()
        for r in ra: s.tubo(curva(r, 8 if alta else 1), [.2 - .1 * k / (16 if alta else 2) for k in range(17 if alta else 3)], 40 if alta else 6)
        b = pon(malla(s.v, s.f), 'r')
        for o in (a, b): P, N = datos(o.data); C, h = corteza(P, np.arctan2(P[:, 1], P[:, 0]), P[:, 2], 1, 7); C, h = musgo(P, N, C, h, .55, 9, .15); m = ss(1.3, .1, P[:, 2]) * ss(.4, .6, fb(P, 2, 5)) * (o is a); C = mez(C, mez(tr(P, MUS2), tr(P, MUS), fb(P, 9, 2)), m); (mueve(o.data, P + N * (h * .8)[:, None]) if alta else None); pinta(o.data, C)
        d, I = hojas_sueltas(ce, 44, .74, 9, alta, .3); pinta_hojas(d, I, '3C6A24', '93B63C', 'D9B648'); par.append([a, b, pon(d, 'h'), pon(nucleo(ce, .84, 32 if alta else 9, 16 if alta else 5, '35551F'), 'n')])
    return cierra(par[0], par[1], 'arbol')
def bloque(P0, dim, sem, corte=.12):
    """Piedra tallada a golpes: una caja cortada por planos al azar."""
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=dim, verts=bm.verts); r = random.Random(sem)
    for i in range(9 if corte < .2 else 15):
        u = V((r.uniform(-1, 1), r.uniform(-1, 1), r.uniform(-.5, 1))).normalized(); m = max(u.dot(x.co) for x in bm.verts); g = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=u * m * (1 - r.uniform(.3, 1) * corte * 1.6), plane_no=u, clear_outer=True); e = [x for x in g['geom_cut'] if isinstance(x, bmesh.types.BMEdge)]
        if e: bmesh.ops.edgeloop_fill(bm, edges=e)
    bmesh.ops.translate(bm, vec=P0, verts=bm.verts); return bm
def pedregal(piezas, n, tot, voxel, tono=(PIE, PIE2)):
    bm = bmesh.new()
    for P0, dim, sem, co, gi in piezas:
        b = bloque((0, 0, 0), dim, sem, co); d = bpy.data.meshes.new('t'); b.to_mesh(d); b.free(); d.transform(Matrix.Translation(P0) @ Euler(gi).to_matrix().to_4x4()); bm.from_mesh(d); bpy.data.meshes.remove(d)
    d = bpy.data.meshes.new(n); bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(d); bm.free(); o = funde(d, 'p', voxel, 3); d = o.data; P, N = datos(d); f = fb(P, 5, 1); g = fb(P, 22, 4); C = mez(tr(P, tono[0]), tr(P, tono[1]), ss(.3, .7, f * .7 + .3 * N[:, 2])) * (.85 + .3 * g)[:, None]
    gr = ss(.965, .995, 1 - np.abs(fb(P, 1.7, 9) - .5) * 2) * ss(.45, .6, fb(P, 1.3, 14)); C = C * (.8 + .4 * fb(P, 1.1, 6))[:, None]; pic = ss(.62, .75, fb(P, 13, 21)); C = mez(C, C * .6, pic); C = mez(C, tr(P, PIE3), gr * .7); h = f * .05 + g * .02 - gr * .02 - pic * .012; C, h = musgo(P, N, C, h, .5, 3, .55); C = mez(C, tr(P, MUS2), ss(.22, .0, P[:, 2]) * .7); mueve(d, P + N * h[:, None]); pinta(d, C); return cierra([o], [aligera(o, tot, 'q', simetria=False)], n)
def roca(n, sem): r = random.Random(sem); return pedregal([((0, 0, .45), (1.5, 1.25, 1.15), sem, .3, (0, 0, .3)), ((.72, -.35, .2), (.65, .6, .55), sem + 1, .28, (0, .1, 1))] if n == 'roca_a' else [((0, 0, .3), (1.7, 1.05, .8), sem, .3, (0, .05, 0)), ((-.3, .1, .72), (.9, .7, .5), sem + 2, .3, (0, -.1, .5))], n, 320, .022)
def muro():
    """Un tramo de 2 m: se repite para hacer muros de cualquier largo."""
    r = random.Random(4); p = []
    for fila in range(4):
        x = -1.; z = .16 + fila * .31
        while x < .99:
            w = min(r.uniform(.42, .72), 1 - x); w = w if 1 - x - w > .25 else 1 - x; p.append(((x + w / 2, r.uniform(-.03, .03), z), (w - .035, .62 + r.uniform(-.04, .06), .285), r.randrange(999), .09, (0, r.uniform(-.02, .02), r.uniform(-.04, .04)))); x += w
    x = -1.
    for w in (.52, .5, .46, .52): p.append(((x + w / 2, 0, 1.36), (w - .04, .8, .17), r.randrange(999), .08, (r.uniform(-.03, .03), r.uniform(-.03, .03), r.uniform(-.05, .05)))); x += w
    return pedregal(p, 'muro', 700, .018, (lin('9A8468'), lin('D6BE96')))
