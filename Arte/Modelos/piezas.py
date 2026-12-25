"""Animales, espinas del ciervo, peligros, balsa, losas, hoja y cristales. Va después de madera.py y ciervo_mueve.py.
Cada función devuelve el modelo detallado; el ligero sale de reducirlo (ver "lista")."""
import random
from mathutils.bvhtree import BVHTree
def col(P, h): return tr(P, lin(h))
def suelta(s): return malla(s.v, s.f)
def elip(c, r, giro=(0, 0, 0), seg=40, an=24): return suelta(Suma().bola(c, r, giro, seg, an))
def en(P, c, r): return np.sqrt((((P - np.array(c)) / np.array(r)) ** 2).sum(1))
def une(partes, n): o = [pon(d, n + '_p%d' % i) for i, d in enumerate(partes)]; H = junta(o, n + '_alto'); [bpy.data.objects.remove(x) for x in o]; return H
# ---- animales
def mariquita():
    d = elip((0, -.04, .12), (.4, .46, .36), seg=96, an=64); P, N = datos(d); x, y, z = P.T; s = np.abs(x); surco = ss(.022, .0, s) * ss(.34, .2, y); mueve(d, P - N * (surco * .022)[:, None]); C = mez(col(P, '8E120C'), col(P, 'F0402C'), ss(.05, .42, z)); C = mez(C, col(P, 'FF8A66'), ss(.62, .8, fb(P, 5, 3)) * .25)
    m = np.zeros(len(P))
    for px, py, r in ((.17, .1, .085), (.22, -.17, .1), (.1, -.36, .06), (.33, -.02, .055), (0, .26, .075)): m = np.maximum(m, ss(r * 1.08, r * .92, np.hypot(s - px, y - py)))
    m = np.maximum(m, surco); m = np.maximum(m, ss(.05, .02, z)); C = mez(C, col(P, '17101A'), m); pinta(d, C)
    c = elip((0, .36, .16), (.27, .16, .2), seg=48, an=30); P, N = datos(c); C = mez(col(P, '17101A'), col(P, '4A3A52'), ss(.25, .4, P[:, 2]) * .5); C = mez(C, col(P, 'FFF3DC'), ss(.075, .06, np.hypot(np.abs(P[:, 0]) - .17, P[:, 1] - .4)) * (P[:, 2] > .15)); pinta(c, C)
    k = elip((0, .5, .15), (.16, .11, .14), seg=40, an=24); P, N = datos(k); pinta(k, col(P, '1C1420')); r = [d, c, k]
    for l in (-1, 1):
        o = elip((l * .1, .55, .24), .065, seg=24, an=16); P, N = datos(o); C = col(P, 'FFFBEC'); C = mez(C, col(P, '120C14'), ss(.045, .038, np.linalg.norm(P - np.array((l * .1, .585, .29)), axis=1))); pinta(o, C); r.append(o)
        s = Suma(); s.tubo(curva([(l * .06, .58, .22), (l * .13, .7, .3), (l * .2, .74, .27)], 5), [.014] * 11, 8); s.bola((l * .2, .74, .27), .028, seg=12, an=8)
        for i in range(3): y0 = .2 - i * .2; s.tubo(curva([(l * .3, y0, .1), (l * .5, y0 + .05 - i * .05, .12), (l * .58, y0 + .07 - i * .09, 0)], 5), [.04, .04, .038, .036, .034, .032, .03, .028, .026, .024, .02], 8)
        e = suelta(s); P, N = datos(e); pinta(e, col(P, '1C1420')); r.append(e)
    return une(r, 'mariquita')
def rana(dormida=False):
    s = Suma(); s.bola((0, 0, .4), (.66, .62, .45), seg=48, an=30); s.bola((0, .34, .34), (.5, .34, .3), seg=48, an=30)
    for l in (-1, 1):
        s.bola((l * .33, .36, .74), (.2, .19, .2), seg=30, an=20); s.bola((l * .56, -.26, .24), (.22, .42, .24), (0, 0, l * .35), 30, 20); s.tubo(curva([(l * .5, .3, .3), (l * .68, .42, .2), (l * .66, .58, .08)], 5), [.13, .125, .12, .115, .11, .1, .1, .095, .09, .085, .08], 14); s.tubo(curva([(l * .6, -.45, .12), (l * .8, -.2, .09), (l * .84, .02, .07)], 5), [.1] * 11, 14)
        for bx, by, k in ((l * .66, .6, 0), (l * .84, .05, 1)):
            for g in (-.55, 0, .55): a = g + (l * .3 if k else l * .1); q = (bx + math.sin(a) * .2, by + math.cos(a) * .2, .045); s.tubo([(bx, by, .07), q], [.055, .035], 10); s.bola(q, .055, seg=14, an=10)
    d = funde(suelta(s), 'rana_c', .022, 5); d = d.data; P, N = datos(d); x, y, z = P.T; L = np.abs(x); verde = mez(col(P, '3C7A2A'), col(P, '7DB844'), ss(.05, .7, z + .3 * (fb(P, 5, 2) - .5))); C = mez(verde, col(P, 'E4EDA0'), ss(.36, .2, z) * ss(.2, .45, y) * ss(.55, .4, L))
    lomo = ss(1.06, 1., en(P, (0, -.08, .52), (.6, .54, .5))) * ss(.4, .47, z) * ss(.36, .28, y) * ss(.62, .5, L); borde = ss(.05, .5, lomo) * ss(1, .5, lomo); R = mez(col(P, 'B01A14'), col(P, 'EE4030'), ss(.5, .9, z)); lun = np.zeros(len(P))
    for px, py, r in ((-.02, .06, .15), (.27, .12, .09), (-.29, .1, .1), (.25, -.24, .115), (-.22, -.26, .1), (.03, -.42, .08), (.46, -.06, .07), (-.46, -.1, .08)): lun = np.maximum(lun, ss(r * 1.07, r * .93, np.hypot(x - px, y - py)))
    R = mez(R, col(P, 'FFF4DC'), lun); C = mez(C, R, lomo); boca = ss(.02, .008, np.abs(z - .33 - .12 * L * L)) * ss(.4, .5, y) * ss(.5, .4, L); C = mez(C, col(P, '1E3A18'), boca); C = mez(C, col(P, '1E3A18'), ss(.03, .015, np.hypot(L - .07, z - .52)) * ss(.55, .6, y)); mueve(d, P + N * (.03 * lomo + .012 * lomo * lun - .02 * boca + .012 * (fb(P, 16, 5) - .5) * (1 - lomo))[:, None]); pinta(d, C); r = [d]
    for l in (-1, 1):
        o = elip((l * .34, .44, .8), .165, seg=40, an=26); P, N = datos(o); g = np.linalg.norm(P - np.array((l * .35, .55, .92)), axis=1)
        if dormida: C = mez(col(P, '5E9A36'), col(P, '20301A'), ss(.03, .015, np.abs(P[:, 2] - .8 - .5 * (P[:, 0] - l * .34) ** 2 * 6)) * ss(.5, .54, P[:, 1]))
        else: C = mez(mez(col(P, 'FFF9E4'), col(P, 'F2B93A'), ss(.12, .105, g)), col(P, '120C10'), ss(.085, .075, g)); C = mez(C, col(P, 'FFFFFF'), ss(.03, .02, np.linalg.norm(P - np.array((l * .35 - .04, .5, .955)), axis=1)))
        pinta(o, C); r.append(o)
    H = une(r, 'rana_dormida' if dormida else 'rana'); bpy.data.objects.remove(bpy.data.objects['rana_c']); return H
def pajaro():
    """Plumaje casi blanco: el color lo pone Unity. El pico y los ojos ya van pintados."""
    s = Suma(); s.bola((0, 0, .24), (.19, .34, .19), (.12, 0, 0), 40, 26); s.bola((0, .28, .37), .16, seg=36, an=24); s.bola((0, .15, .3), (.15, .16, .16), seg=30, an=20); s.bola((0, -.3, .25), (.1, .16, .07), seg=30, an=18); o = funde(suelta(s), 'paj', .014, 6); d = o.data; P, N = datos(d); x, y, z = P.T
    pl = np.abs(np.modf((y * 14 + 20) + .5 * np.sin(x * 40))[0] - .5) * 2; C = mez(col(P, 'D2D2D2'), col(P, 'FFFFFF'), ss(.1, .9, pl) * .35 + .5 * fb(P, 14, 3)); C = mez(C, col(P, 'FFFFFF'), ss(.26, .16, z)); C = mez(C, col(P, '8A8A8A'), ss(.2, .32, z) * ss(-.1, -.3, y) * .7); mueve(d, P + N * ((pl - .5) * .004)[:, None]); pinta(d, C); r = [d]
    for i in range(5):
        a = (i - 2) * .17; q = V((math.sin(a), -math.cos(a), 0)); w = V((q.y, -q.x, 0)); v = []; f = []; L = .44 - .03 * abs(i - 2)
        for j in range(13):
            t = j / 12; an = .062 * (math.sin(math.pi * min(1, t * .8 + .16)) ** .6)
            for k in range(7): e = k / 3 - 1; v.append(V((0, -.26, .26 - .006 * abs(i - 2))) + q * (L * t) + w * (an * e) + V((0, 0, .02 * (1 - e * e))))
        for j in range(12):
            for k in range(6): b = j * 7 + k; f.append((b, b + 7, b + 8, b + 1))
        t = malla(v, f); P, N = datos(t); g = np.arange(len(P)) // 7 / 12; C = mez(col(P, 'C9C9C9'), col(P, '5A5A5A'), ss(.45, .95, g)); pinta(t, C); r.append(t)
    pico = Suma(); pico.tubo([(0, .4, .36), (0, .47, .355), (0, .58, .335)], [.055, .04, .004], 16); p = suelta(pico); P, N = datos(p); pinta(p, mez(col(P, 'F0A020'), col(P, 'FFD060'), ss(.34, .39, P[:, 2]))); r.append(p)
    for l in (-1, 1): o2 = elip((l * .105, .36, .43), .042, seg=20, an=14); P, N = datos(o2); pinta(o2, mez(col(P, '0E0A10'), col(P, 'FFFFFF'), ss(.018, .012, np.linalg.norm(P - np.array((l * .11, .375, .468)), axis=1)))); r.append(o2)
    H = une(r, 'pajaro'); bpy.data.objects.remove(o); return H
def ala():
    """Del hombro a la punta en +X, con las plumas en abanico."""
    r = []
    def pluma(a0, ang, L, an, z, tono):
        v = []; f = []; q = V((math.cos(ang), math.sin(ang), 0)); w = V((-q.y, q.x, 0))
        for j in range(15):
            t = j / 14; g = an * (math.sin(math.pi * min(1, t * .78 + .18)) ** .55)
            for k in range(7): e = k / 3 - 1; v.append(V(a0) + q * (L * t) + w * (g * e) + V((0, 0, z + .018 * (1 - e * e) - .02 * t)))
        for j in range(14):
            for k in range(6): b = j * 7 + k; f.append((b, b + 7, b + 8, b + 1))
        d = malla(v, f); P, N = datos(d); t = (np.arange(len(P)) // 7) / 14; e = np.abs((np.arange(len(P)) % 7) / 3 - 1); C = mez(col(P, tono), col(P, '4E4E4E'), ss(.55, 1, t) * .85); C = mez(C, col(P, 'FFFFFF'), ss(.2, .05, e) * .3); pinta(d, C); r.append(d)
    for i in range(8): t = i / 7; pluma((.04 + .42 * t, .1 - .02 * t, 0), -1.45 + 1.3 * t ** 1.4, .34 + .1 * t, .055, .0 + .004 * i, 'D0D0D0')
    for i in range(6): t = i / 5; pluma((.03 + .38 * t, .13, 0), -1.35 + 1.1 * t, .2, .055, .03 + .003 * i, 'F2F2F2')
    s = Suma(); s.tubo(curva([(-.02, .1, .01), (.2, .17, .03), (.45, .13, .02), (.6, .06, .01)], 6), [.05 - .002 * i for i in range(19)], 14); d = suelta(s); P, N = datos(d); pinta(d, col(P, 'FFFFFF')); r.append(d); return une(r, 'ala')
# ---- espinas: siempre el mismo tallo morado, con grietas encendidas y púas claras
def tallo(caminos, puas, sem=1, lad=14, grieta=1.):
    """caminos: [(puntos, radios)]. puas: cada cuántos metros sale una; su largo es 2,6 veces el radio, con un mínimo."""
    r = random.Random(sem); s = Suma(); eje = []
    for c, g in caminos: s.tubo(c, g, lad)
    k0 = len(s.v)
    for c, g in caminos:
        q = puas * .5; giro = r.random() * 6
        for i in range(len(c) - 1):
            L = (c[i + 1] - c[i]).length; q += L
            if q < puas or i == 0: continue
            q = 0; giro += 2.4; t = (c[i + 1] - c[i]).normalized(); u = t.cross(V((0, 0, 1)) if abs(t.z) < .9 else V((1, 0, 0))).normalized(); w = t.cross(u); n = u * math.cos(giro) + w * math.sin(giro); h = max(.13, g[i] * 2.6); p = c[i]; b = g[i] * .75
            s.tubo([p + n * g[i] * .5, p + n * (g[i] + h * .45) + t * h * .05, p + n * (g[i] + h) + t * h * .25], [b, b * .5, .002], 10)
    d = suelta(s); P, N = datos(d); i = np.arange(len(P)) >= k0; est = fb(P * np.array([1, 1, .5]), 14, sem + 2); C = mez(col(P, '4A1436'), col(P, 'A03A78'), ss(.3, .7, est)); x = fb(P, 6, sem + 9); g = ss(.585, .62, x) * ss(.71, .67, x) * ~i * grieta; C = mez(C, tr(P, BR), g); C[i] = (mez(col(P, 'A8708A'), tr(P, PUA), ss(.3, .5, est)))[i]
    mueve(d, P + N * ((fb(P, 16, sem + 4) - .5) * .03 * ~i)[:, None]); pinta(d, C, g); return d
def zarzas_ciervo(f):
    """Tallos pegados al pelaje de verdad: se buscan los puntos sobre el cuerpo del ciervo. Los huesos se copian después."""
    o = bpy.data.objects['ciervo']; P, N = datos(o.data); o.data.calc_loop_triangles(); arb = BVHTree.FromPolygons([tuple(p) for p in P], [tuple(t.vertices) for t in o.data.loop_triangles])
    def pega(p, dentro, sale): # desde fuera hacia dentro, hasta tocar la piel
        p = V(p); dentro = V(dentro); d = (dentro - p).normalized(); h = arb.ray_cast(p, d, (dentro - p).length); q = h[0] if h[0] else dentro - d * .1; return q - d * sale
    def pierna(x, y, z0, z1, vueltas, s, R=.5):
        n = int(vueltas * 14); return [pega((x + math.cos(s + i / n * vueltas * tau) * R * .4, y + math.sin(s + i / n * vueltas * tau) * R, z0 + (z1 - z0) * i / n), (x, y, z0 + (z1 - z0) * i / n), .02) for i in range(n + 1)]
    def cincha(y, s, inc=.18, zc=1.38):
        return [pega((math.cos(a) * 1.2, y + inc * math.sin(a * 2 + s), zc + math.sin(a) * 1.2), (0, y + inc * math.sin(a * 2 + s), zc), .025) for a in [i / 40 * tau for i in range(41)]]
    r = {0: [(pierna(-.21, HUESOS['di1'][1][1], .25, 1.2, 3.2, 0), .036)], 1: [(cincha(-.72, 0), .05), (cincha(-.4, 1.5), .045), (cincha(-.12, 3), .05), (pierna(-.21, HUESOS['ti1'][1][1], .3, 1.1, 2.4, 1), .034), (pierna(.21, HUESOS['td1'][1][1], .3, 1.1, 2.4, 3), .034)], 2: [(cincha(.18, 2), .05), (cincha(.46, 0, .14), .05), ([V(p) for p in [pega((math.cos(a) * .9, .82 + .1 * i / 34 + math.sin(a) * .9 * .8, 1.6 + .45 * i / 34 - math.sin(a) * .5), (0, .82 + .1 * i / 34, 1.6 + .45 * i / 34), .02) for i, a in enumerate([k / 34 * 2.6 * tau for k in range(35)])]], .04)]}[f]
    cam = []
    for c, g in r: # dos hebras que se cruzan
        m = len(c) - 1; cam.append((c, [g * (.35 + .65 * math.sin(math.pi * min(1, .12 + i / m * .8)) ** .6) for i in range(m + 1)])); c2 = [c[i] + V((.0, .05 * math.sin(i * .9), .04 * math.cos(i * .9))) for i in range(m + 1)]; cam.append((c2, [g * .5] * (m + 1)))
    d = tallo(cam, .16, 20 + f, 10); return une([d], 'zarza_ciervo%d' % f)
def raiz_gira():
    cam = []
    for l in (-1, 1):
        for h in range(3):
            c = curva([V((l * (.35 + i * .5), l * .22 * math.sin(i * 1.1) + .11 * math.sin(h * 2.1 + i * 1.5) * (1 - i / 7), .05 * math.sin(i * 2) + .1 * math.cos(h * 2.1 + i * 1.5) * (1 - i / 7))) for i in range(7)], 5); m = len(c) - 1; cam.append((c, [(.17 if h == 0 else .11) * (1 - .68 * i / m) for i in range(m + 1)]))
    return une([tallo(cam, .3, 5)], 'raiz_gira')
def leno(largo, r0, r1, sem, eje, desde=0.):
    """Tronco cortado por las dos puntas a lo largo de un eje, con corteza de verdad."""
    n = 90; m = 72; v = []; inf = []
    for i in range(n + 1):
        t = i / n; r = r0 + (r1 - r0) * t; k = min(t, 1 - t) * largo; r *= 1 - .1 * max(0, 1 - k / .05)
        for j in range(m): a = j / m * tau; v.append((desde + largo * t, math.cos(a) * r, math.sin(a) * r)); inf.append((a, t, r))
    f = [(i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j) for i in range(n) for j in range(m)]
    P = np.array(v); I = np.array(inf); c = np.stack([np.cos(I[:, 0]), np.sin(I[:, 0])], -1); C, h, su = corteza_real(P, c, P[:, 0], 15, sem, .03); Nn = np.column_stack([0 * c[:, 0], c]); C, h = liquen(P, Nn, C, h, su, .35, sem + 3, ss(.0, .8, Nn[:, 2])); P = P + Nn * h[:, None]
    tapas = []
    for i, x, r in ((0, desde, r0 * .9), (n, desde + largo, r1 * .9)):
        q = 40; w = [(x, 0, 0)]
        for a in range(1, 13):
            for j in range(q): g = j / q * tau; w.append((x + (.012 if i else -.012) * (1 - a / 12), math.cos(g) * r * a / 12 * 1.02, math.sin(g) * r * a / 12 * 1.02))
        fs = [(0, 1 + j, 1 + (j + 1) % q) for j in range(q)] + [(1 + a * q + j, 1 + (a + 1) * q + j, 1 + (a + 1) * q + (j + 1) % q, 1 + a * q + (j + 1) % q) for a in range(11) for j in range(q)]
        if not i: fs = [t[::-1] for t in fs]
        W = np.array(w); T, _ = corte(W, W[:, 1], W[:, 2], r, col(W, 'D8B07C'), np.ones(len(W)), sem); t = malla(w, fs); gira(t, eje); pinta(t, T); tapas.append(t)
    d = malla(P, f); gira(d, eje); pinta(d, C); return [d] + tapas
def gira(d, eje):
    if eje == 'y': P, N = datos(d); mueve(d, np.column_stack([-P[:, 1], P[:, 0], P[:, 2]]))
def pinchos(sitios, sem=3):
    s = Suma()
    for p, n, h, b in sitios: p = V(p); n = V(n); s.tubo([p, p + n * h * .5 + V((0, 0, .01)), p + n * h], [b, b * .55, .003], 12)
    d = suelta(s); P, N = datos(d); C = mez(col(P, 'C09A6A'), col(P, 'FFF2CC'), ss(.3, .6, fb(P, 12, sem))); pinta(d, C); return d
def pendulo():
    r = leno(2.6, .39, .36, 31, 'y', -1.3); q = []
    for i in range(26): a = i * 2.4; n = (math.cos(a), 0, math.sin(a)); q.append(((n[0] * .33, -1.15 + i * .092, n[2] * .33), n, .42, .075))
    s = Suma(); g = Suma()
    for y in (-.75, .75): g.tubo([(math.cos(a) * .425, y + .02 * math.sin(a * 3), math.sin(a) * .425) for a in [i / 30 * tau for i in range(31)]], [.045] * 31, 10)
    c = suelta(g); P, N = datos(c); pinta(c, mez(col(P, '6A5A34'), col(P, 'C9B27A'), .5 + .5 * np.sin(np.arctan2(P[:, 2], P[:, 0]) * 26 + P[:, 1] * 60))); return une(r + [pinchos(q), c], 'pendulo')
def palo_gira():
    r = leno(6.6, .32, .24, 41, 'x', -.9); q = []
    for i in range(44): x = .9 + i * 4.7 / 43; t = i * 2.4; n = (0, math.sin(t), math.cos(t)); q.append(((x, n[1] * .25, n[2] * .25), n, .4, .07))
    c = curva([(.5 + i * .52, .33 * math.sin(i * 1.5), .33 * math.cos(i * 1.5)) for i in range(11)], 5); return une(r + [pinchos(q), tallo([(c, [.06] * len(c))], .5, 8, 10)], 'palo_gira')
def balsa():
    r = random.Random(4); o = []
    for i in range(7): l = 4.7 + r.random() * .5; ds = leno(l, .37, .355, 50 + i, 'y', -l / 2); [d.transform(Matrix.Translation((-2.16 + i * .72, 0, 0))) for d in ds]; o += ds
    g = Suma()
    for y in (-1.45, 1.45):
        for k in (-.07, .07):
            c = [];
            for i in range(121): x = -2.56 + i * 5.12 / 120; u = ((x + 2.52) % .72 - .36) / .36; c.append(V((x, y + k, .06 + .37 * math.sqrt(max(0, 1 - u * u * .8)))))
            g.tubo(c, [.062] * 121, 12)
    d = suelta(g); P, N = datos(d); pinta(d, mez(col(P, '7A6238'), col(P, 'E6D09A'), .5 + .5 * np.sin(P[:, 0] * 60 + P[:, 1] * 70))); return une(o + [d], 'balsa')
def losa(n, sem):
    """Losa vieja partida en dos o tres trozos, con esquinas comidas y musgo en las juntas. Radio 1."""
    r = random.Random(sem); L = 150; v = []; f = []; A = [i * tau / 7 + r.uniform(-.25, .25) for i in range(7)]; R = [r.uniform(.86, 1.02) for _ in A]
    xs = np.linspace(-1.1, 1.1, L); X, Y_ = np.meshgrid(xs, xs, indexing='ij'); p = np.stack([X.ravel(), Y_.ravel(), 0 * X.ravel()], -1); d = np.full(len(p), 9.)
    for a, q in zip(A, R): d = np.minimum(d, q * .9 - (p[:, 0] * math.cos(a) + p[:, 1] * math.sin(a)))
    d += .06 * (fb(p, 5, sem) - .5); g = r.uniform(0, 3); l = np.abs(p[:, 0] * math.cos(g) + p[:, 1] * math.sin(g) + .25 * (fb(p, 2.2, sem + 1) - .5) + .1); l2 = np.where(p[:, 0] * math.cos(g) + p[:, 1] * math.sin(g) > 0, 9, np.abs(p[:, 0] * math.sin(g) - p[:, 1] * math.cos(g) + .3 * (fb(p, 2.5, sem + 2) - .5))); grieta = ss(.045, .012, np.minimum(l, l2))
    h = .1 * ss(0, .09, d) - .06 * grieta + .03 * (fb(p, 3, sem + 3) - .5) + .014 * (fb(p, 22, sem + 4) - .5); h = np.where(d > 0, h, -.12 * ss(0, -.05, d)); P = p.copy(); P[:, 2] = h; kk = (d > -.05).reshape(L, L); idx = np.arange(L * L).reshape(L, L); q = kk[:-1, :-1] & kk[1:, :-1] & kk[1:, 1:] & kk[:-1, 1:]; f = np.stack([idx[:-1, :-1][q], idx[1:, :-1][q], idx[1:, 1:][q], idx[:-1, 1:][q]], -1)
    m = malla(P, [tuple(int(z) for z in t) for t in f]); bm = bmesh.new(); bm.from_mesh(m); bmesh.ops.delete(bm, geom=[x for x in bm.verts if not x.link_faces], context='VERTS'); bm.to_mesh(m); bm.free(); P, N = datos(m); gr = fb(P, 9, sem + 5); C = mez(col(P, '9A9078'), col(P, 'EDE6D0'), ss(.25, .75, gr)); C = mez(C, col(P, 'B8A078'), ss(.5, .7, fb(P, 2.4, sem + 6)) * .5); bajo = ss(.075, .03, P[:, 2]); C = mez(C, col(P, '3E3626'), bajo * .75); C = mez(C, mez(col(P, '4A5E22'), col(P, '95A648'), fb(P, 26, sem)), ss(.52, .64, fb(P, 3, sem + 8) + .16 * bajo) * .85); pinta(m, C); return une([m], n)
def hoja_planeo():
    n = 130; m = 81; v = []; I = []
    for i in range(n + 1):
        t = i / n; w = .98 * max(.0, math.sin(math.pi * t ** .8)) ** .75
        for j in range(m): u = j / (m - 1) * 2 - 1; ner = abs(((t * 7 - abs(u) * .9) % 1) - .5) * 2; I.append((t, u, ner)); v.append((u * w * (1 - .05 * (1 - ner) * abs(u) ** 6), (t - .5) * 2.9, .2 * u * u - .05 + .28 * (t - .5) ** 2))
    f = [(i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j) for i in range(n) for j in range(m - 1)]; I = np.array(I); P = np.array(v, float); t, u, ner = I.T; nv = np.maximum(ss(.88, .98, ner), ss(.05, .015, np.abs(u))); P[:, 2] += .03 * nv + .03 * ner * np.abs(u) + .01 * (fb(P, 20, 4) - .5)
    d = malla(P, f); C = mez(col(P, '3F8A24'), col(P, '9BD648'), ss(.25, .75, fb(P, 3, 2) * .6 + .4 * (1 - ner))); C = mez(C, col(P, 'E4F29A'), nv * .85); C = mez(C, col(P, 'D8C040'), ss(.86, 1, np.abs(u)) * .6); pinta(d, C); s = Suma(); c = curva([(0, 1.3, .1), (0, 0, -.06), (0, -1.4, .04), (.03, -1.65, .12), (.12, -1.85, .24)], 8); s.tubo(c, [.02 + .035 * i / 32 for i in range(33)], 14); q = suelta(s); Q, N = datos(q); pinta(q, mez(col(Q, 'C6DC78'), col(Q, 'F4F8C8'), ss(-.05, .1, Q[:, 2]))); return une([d, q], 'hoja_planeo')
def cristales(sitios, n, sem=2):
    """Prismas de seis caras con punta tallada, vetas y luz por dentro. En gris azulado muy claro."""
    r = random.Random(sem); v = []; f = []; I = []
    for p, q, R, H in sitios:
        q = V(q).normalized(); u = q.cross(V((0, 1, 0)) if abs(q.y) < .9 else V((1, 0, 0))).normalized(); w = q.cross(u); g0 = r.random(); b = len(v); rad = [r.uniform(.85, 1.1) for _ in range(6)]; des = u * R * r.uniform(-.25, .25) + w * R * r.uniform(-.25, .25)
        for h, k in ((0, .8), (.62, 1.), (1, 0)):
            for j in range(6): a = g0 + j * tau / 6; v.append(V(p) + q * (H * h + (r.uniform(-.05, .05) * H if h == .62 else 0)) + (u * math.cos(a) + w * math.sin(a)) * R * k * rad[j] + (des if h == 1 else V((0, 0, 0)))); I.append(h)
        for h in range(2):
            for j in range(6): f.append((b + h * 6 + j, b + h * 6 + (j + 1) % 6, b + h * 6 + 6 + (j + 1) % 6, b + h * 6 + 6 + j))
    d = malla(v, f, liso=False); bm = bmesh.new(); bm.from_mesh(d); la = bm.verts.layers.float.new('h'); bm.verts.ensure_lookup_table()
    for x, h in zip(bm.verts, I): x[la] = h
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4); bmesh.ops.bevel(bm, geom=bm.edges[:], offset=.012, segments=2, affect='EDGES', profile=.5); bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=4, use_grid_fill=True); bm.to_mesh(d); H = np.array([x[la] for x in bm.verts]); bm.free(); P, N = datos(d)
    v_ = ss(.62, .7, fb(P * np.array([1, 1, .5]), 9, sem)); C = mez(col(P, '7FA8C0'), col(P, 'FFFFFF'), ss(.1, .95, H)); C = mez(C, col(P, 'FFFFFF'), v_ * .6); pinta(d, C, .06 + .16 * ss(.3, 1, H) + .12 * v_); return une([d], n)
def cristal(): return cristales([((0, 0, -.05), (0, 0, 1), .3, 1.1), ((.24, .06, -.05), (.45, .1, 1), .2, .75), ((-.22, .12, -.05), (-.5, .25, 1), .19, .66), ((-.03, -.25, -.05), (-.05, -.55, 1), .18, .58), ((.1, .26, -.05), (.2, .7, 1), .14, .45)], 'cristal')
def coraza():
    o = bpy.data.objects['ciervo']; P, N = datos(o.data); o.data.calc_loop_triangles(); arb = BVHTree.FromPolygons([tuple(p) for p in P], [tuple(t.vertices) for t in o.data.loop_triangles]); r = random.Random(6); q = []
    for i in range(20):
        a = i * 2.4; y = .55 - i * .072; x = math.sin(a) * .3; h = arb.ray_cast(V((x, y, 3)), V((0, 0, -1)))
        if h[0]: q.append((h[0] - V((0, 0, .06)), h[1] + V((x * .4, -.25, .5)), r.uniform(.09, .15), r.uniform(.4, .72)))
    return cristales(q, 'coraza', 8)
def anclaje(o): # copia los huesos del punto más cercano del ciervo
    c = bpy.data.objects['ciervo']; P, N = datos(c.data); from mathutils.kdtree import KDTree; k = KDTree(len(P)); [k.insert(p, i) for i, p in enumerate(P)]; k.balance(); nom = {g.index: g.name for g in c.vertex_groups}; o.vertex_groups.clear(); g = {n: o.vertex_groups.new(name=n) for n in nom.values()}
    for v in o.data.vertices:
        w = {}
        for _, i, _ in k.find_n(v.co, 6):
            for q in c.data.vertices[i].groups: w[nom[q.group]] = w.get(nom[q.group], 0) + q.weight / 6
        for n, x in w.items(): g[n].add([v.index], x, 'REPLACE')
def matas(n):
    """Hierba (5 briznas, 15 triángulos) y helecho (6 hojas, 36). Sin hornear: cada hoja usa entera la misma textura pintada."""
    r = random.Random(3 if n == 'hierba' else 9); hi = n == 'hierba'; v = []; f = []; uv = []; N_ = 5 if hi else 6; nt = 2 if hi else 3
    for i in range(N_):
        a = i * tau / N_ + r.uniform(-.3, .3); L = r.uniform(.38, .66) if hi else r.uniform(.7, .95); alt = r.uniform(.28, .44) if hi else r.uniform(.3, .42); an = .062 if hi else .2; q = V((math.cos(a), math.sin(a), 0)); w = V((-q.y, q.x, 0)); b = len(v)
        for j in range(nt + 1):
            t = j / nt; c = q * (L * t ** .9) + V((0, 0, alt * math.sin(t * 2.05) * 1.1)); an_ = an * ([.7, 1, 0] if hi else [.35, 1, .8, 0])[j]
            for e in ((0,) if j == nt else (-1, 1)): v.append(c + w * (e * an_)); uv.append((.5 + e * .47 * ([.7, 1, 0] if hi else [.35, 1, .8, 0])[j], .02 + .96 * t))
        for j in range(nt):
            m = b + j * 2
            f.append((m, m + 1, m + 2) if j == nt - 1 else (m, m + 1, m + 3, m + 2))
    d = malla(v, [t[::-1] for t in f]); l = d.uv_layers.new(name='UVMap')
    for k in d.loops: l.data[k.index].uv = uv[k.vertex_index]
    K = 256; y, x = np.mgrid[0:K, 0:K] / (K - 1); e = np.abs(x * 2 - 1); P = np.stack([x.ravel() * 3, y.ravel() * 6, 0 * x.ravel()], -1); g = fb(P, 6, 2).reshape(K, K); L3 = lambda h: np.broadcast_to(lin(h), (K, K, 3)); C = mez(L3('35551F'), L3('A4C062'), ss(0, 1, y)); C = mez(C, L3('D9D98C'), ss(.78, 1, y) * .7); lomo = ss(.16, .03, e); C = mez(C, L3('DDE8A4'), lomo * .55); H = lomo * 1.
    if not hi: z = np.abs(((y * 9 - e * 1.1) % 1) - .5) * 2; hueco = ss(.3, .05, z) * ss(.08, .3, e); C = mez(C, L3('1E3313'), hueco * .9); C = mez(C, L3('C6D880'), ss(.8, 1, z) * ss(.08, .2, e) * .3); H = H - hueco
    C = C * (.82 + .36 * g)[..., None]; srgb = np.where(C <= .0031308, C * 12.92, 1.055 * np.clip(C, 1e-6, 1) ** (1 / 2.4) - .055); q = np.ones((K, K, 4)); q[..., :3] = np.clip(srgb, 0, 1); gy, gx = np.gradient(H); m = np.ones((K, K, 4)); nn = np.stack([-gx * 5, -gy * 5, np.ones((K, K))], -1); nn /= np.linalg.norm(nn, axis=-1, keepdims=True); m[..., :3] = nn * .5 + .5
    for suf, px in (('_c', q), ('_n', m)):
        i = bpy.data.images.new('mata', K, K, alpha=True); i.alpha_mode = 'CHANNEL_PACKED'; i.colorspace_settings.name = 'Non-Color'; i.pixels = px.ravel(); i.filepath_raw = os.path.join(HECHOS_DIR, n + suf + '.png'); i.file_format = 'PNG'; i.save(); bpy.data.images.remove(i)
    v_ = bpy.data.objects.get(n)
    if v_: bpy.data.objects.remove(v_)
    return pon(d, n, 'Hechos')
def periodico(K, e, s): # ruido que encaja por los cuatro lados
    G = np.random.RandomState(s).rand(e[0], e[1]); y, x = np.mgrid[0:K, 0:K] / K; Y, X = y * e[0], x * e[1]; i, j = Y.astype(int), X.astype(int); a, b = Y - i, X - j; a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b); g = lambda p, q: G[p % e[0], q % e[1]]; return (g(i, j) * (1 - b) + g(i, j + 1) * b) * (1 - a) + (g(i + 1, j) * (1 - b) + g(i + 1, j + 1) * b) * a
def detalle(n):
    """Textura que se repite para lo que Unity construye a medida: rojo = claro u oscuro, verde y azul = relieve."""
    K = 512; F = lambda ey, ex, s: sum(periodico(K, (ey * 2 ** o, ex * 2 ** o), s + o) * .5 ** o for o in range(4)) / 1.875
    if n == 'piedra':
        r = np.random.RandomState(5); p = r.rand(26, 2); y, x = np.mgrid[0:K, 0:K] / K; x = x + .05 * (F(4, 4, 31) - .5); y = y + .05 * (F(4, 4, 41) - .5); d = np.sort(np.stack([np.hypot((x - a + .5) % 1 - .5, (y - b + .5) % 1 - .5) for a, b in p]), 0); g = ss(.012, .0, d[1] - d[0]) * ss(.42, .58, F(3, 3, 51)); f = F(5, 5, 1); po = ss(.68, .78, F(24, 24, 9)); H = f * .8 - g * .5 - po * .2 + .25 * F(30, 30, 3); A = .5 + .42 * (f - .5) - .26 * g - .1 * po + .2 * (F(30, 30, 3) - .5)
    elif n == 'madera':
        w = F(3, 5, 7) - .5; X = np.mgrid[0:K, 0:K][1] / K; q = np.abs(((X * 13 + w * 3.2) % 1) - .5) * 2; s = ss(.72, 1, q) * ss(.3, .6, F(4, 9, 11)); f = F(4, 40, 13); H = .7 * (1 - s) + .4 * f; A = .53 + .4 * (f - .5) - .3 * s + .15 * (F(3, 3, 17) - .5)
    else:
        w = F(3, 4, 7) - .5; X = np.mgrid[0:K, 0:K][1] / K; q = .5 + .5 * np.sin((X * 9 + w * 2.6) * tau); f = F(5, 14, 23); H = q * .6 + f * .5; A = .5 + .34 * (q - .5) + .34 * (f - .5)
    gx = (np.roll(H, -1, 1) - np.roll(H, 1, 1)) * 9; gy = (np.roll(H, -1, 0) - np.roll(H, 1, 0)) * 9; k = 1 / np.sqrt(1 + gx * gx + gy * gy); px = np.ones((K, K, 4)); px[..., 0] = np.clip(A, 0, 1); px[..., 1] = .5 - .5 * gx * k; px[..., 2] = .5 - .5 * gy * k
    i = bpy.data.images.new('det', K, K, alpha=False); i.colorspace_settings.name = 'Non-Color'; i.pixels = px.ravel(); i.filepath_raw = os.path.join(HECHOS_DIR, 'juego', 'mod_det_' + n + '.png'); i.file_format = 'PNG'; i.save(); bpy.data.images.remove(i)
def lista(H, n, nt, lado=512, sale=.03, sim=False, sombra=.7):
    v = bpy.data.objects.get(n)
    if v: bpy.data.objects.remove(v)
    L = aligera(H, nt, n, 'Hechos', sim); L.name = n; hornea(L, H, n, lado, sale, 12, sombra); H.hide_render = True; H.hide_set(True); print(n, tris(H), '->', tris(L)); return L
