"""Troncos y árbol realistas. Sustituye a tocon, tronco_caido, arbol y arbusto de entorno.py."""
import random
BO = lin('6A5442'); BO1 = lin('A8937B'); BO2 = lin('1D130D'); BO3 = lin('7E5233')
def corteza_real(P, c, s, vueltas=20, sem=0, hondo=.05):
    """Surcos largos y ramificados, placas partidas y grano fino. c: (cos, sin) alrededor; s: a lo largo."""
    e = vueltas / tau; k = np.column_stack([c * e, s * 1.5]); w = np.stack([fb(k * [.6, .6, .9], 1, sem + i) for i in (1, 2, 3)], -1) - .5; k = k + w * [1.3, 1.3, .8]
    a = 1 - np.abs(ruido(k, 1, sem + 4) - .5) * 2; b = 1 - np.abs(ruido(k * [1.9, 1.9, 1.6], 1, sem + 5) - .5) * 2; sur = np.maximum(ss(.6, .97, a), .6 * ss(.7, .98, b)); q = 1 - np.abs(ruido(np.column_stack([c * e * .9, s * 5.5]) + w * 2, 1, sem + 6) - .5) * 2; cr = ss(.86, .98, q) * .55; sur = np.maximum(sur, cr)
    g = fb(np.column_stack([c * e * 5, s * 9]), 1, sem + 7); f = fb(P, 1.6, sem + 8); C = mez(tr(P, BO), tr(P, BO1), ss(.25, .8, g * .55 + f * .45)); C = mez(C, tr(P, BO3), ss(.5, .7, fb(P, 2.4, sem + 9)) * .5); C = mez(C, tr(P, BO2), sur * .92); return C, (1 - sur) * hondo + (g - .5) * .014, sur
def liquen(P, N, C, h, sur, cuanto, sem, donde=None):
    """Musgo solo en las zonas húmedas, y sin tapar los surcos."""
    m = ss(.62 - cuanto * .3, .74 - cuanto * .3, fb(P, 1.9, sem) * .7 + .3 * fb(P, 7, sem + 1)) * (1 - .6 * sur); m = m if donde is None else m * donde; f = fb(P, 24, sem + 2); C = mez(C, mez(tr(P, lin('3E4F1E')), tr(P, lin('8C9A3C')), f), m * .9); return C, h + m * (.012 + .02 * f)
def corte(P, x, y, R, C, m, sem=0):
    """Madera cortada: anillos finos e irregulares, corazón oscuro y pocas grietas que no llegan todas al borde."""
    A = np.arctan2(y, x); d = np.hypot(x, y); Q = np.stack([x, y, 0 * x], -1); d2 = d / R + .07 * (fb(Q / R, 1.6, sem) - .5) + .012 * np.sin(A * 3 + sem); a = .5 + .5 * np.sin(d2 * 70 + 4 * fb(Q / R, 2, sem + 1)); v = fb(np.stack([np.cos(A) * 14, np.sin(A) * 14, d / R * 2], -1), 1, sem + 2)
    T = mez(tr(P, lin('D8B07C')), tr(P, lin('9A6A40')), a * .6 * (.5 + v)); T = mez(T, tr(P, lin('7A4A2A')), ss(.42, .08, d2) * .6); T = mez(T, tr(P, lin('8B7A66')), ss(.45, .75, fb(Q / R, 2.6, sem + 3)) * .35); r = random.Random(sem); g = np.zeros(len(P))
    for a0, l0, l1, an in ((.5, 0, .97, .03), (2.2, 0, .7, .022), (3.3, .1, .5, .014), (4.4, 0, .88, .026), (5.6, .3, .92, .014)): q = np.abs((A - a0 - .18 * np.sin(d / R * 6 + a0) + math.pi) % tau - math.pi) * d / R; g = np.maximum(g, ss(an, an * .25, q / np.maximum(.25, 1.25 - d / R)) * ss(l0 - .02, l0 + .06, d / R) * ss(l1, l1 - .15, d / R))
    T = mez(T, tr(P, lin('20140C')), g); return mez(C, T, m), m * (-.022 * g - .004 * a)
def raices(s, R, n, sem, largo, grueso, lados=14, alto=.75):
    r = random.Random(sem)
    for i in range(n):
        a = i * tau / n + r.uniform(-.28, .28); L = largo * r.uniform(.7, 1.15); g = grueso * r.uniform(.75, 1.2); gi = r.uniform(-.5, .5); ps = []; rs = []
        for k in range(10): t = k / 9; b = a + gi * t * t; q = R * .55 + (R * .45 + L) * t; z = alto * R * (1 - t) ** 2.6 * 1.25 + .10 * (1 - t) - .09 * t + .03 * math.sin(t * 9 + i); ps.append((q * math.cos(b), q * math.sin(b), z)); rs.append(g * (1 - .72 * t))
        s.tubo(ps, rs, lados)
        if i % 2: b = V(ps[5]); c = a + gi * .3 + (.7 if i % 4 == 1 else -.7); s.tubo([b, b + V((math.cos(c), math.sin(c), -.05)) * L * .25, b + V((math.cos(c), math.sin(c), -.22)) * L * .5], [g * .5, g * .38, g * .15], 10)
def tocon():
    R, H = .85, 2.3; s = Suma(); s.tubo([(0, 0, -.1), (.02, 0, .5), (0, .02, 1.2), (0, 0, H)], [R * .98, R * .93, R * .9, R * .93], 64); raices(s, R, 7, 4, .55, .2); o = funde(s.hecha(), 'a', .02, 5); d = o.data; P, N = datos(d); A = np.arctan2(P[:, 1], P[:, 0]); r = np.hypot(P[:, 0], P[:, 1]); c = np.stack([np.cos(A), np.sin(A)], -1)
    P[:, 2] = np.where(P[:, 2] > H - .06, np.minimum(P[:, 2], H), P[:, 2]); T = ss(.6, .9, N[:, 2]) * (P[:, 2] > H - .1) * ss(R * .9, R * .86, r); C, h, su = corteza_real(P, c, P[:, 2] - .6 * np.maximum(0, r - R), 26, 2, .06); bajo = ss(.95, .15, P[:, 2]); C, h = liquen(P, N, C, h, su, .55, 5, np.maximum(bajo * .9, .35 * ss(.1, .8, -c[:, 0])))
    C, ht = corte(P, P[:, 0], P[:, 1], R, C, T, 3); h = h * (1 - T) + ht; lado = N * [1, 1, .2]; mueve(d, P + np.where(T[:, None] > .5, N, lado) * h[:, None]); pinta(d, C * np.where(P[:, 2] < .02, .8, 1)[:, None]); return cierra([o], [aligera(o, 620, 'b', simetria=False)], 'tocon')
def tronco_caido():
    L, R = 4.5, .4; s = Suma(); n = 12; ps = [(-L / 2 + L * k / n, .05 * math.sin(k * .6), .35 + .025 * math.sin(k * .9)) for k in range(n + 1)]; s.tubo(ps, [R * (1.06 - .2 * k / n + .03 * math.sin(k * 2)) for k in range(n + 1)], 48)
    for x, a, l, g in ((-.9, .9, .42, .13), (.75, 2.4, .3, .1), (1.5, 1.3, .22, .08)): u = V((.35, math.cos(a), math.sin(a))); b = V((x, 0, .36)); s.tubo([b, b + u * .38, b + u * (.38 + l * .6), b + u * (.38 + l) + V((.05, 0, .03))], [g * 1.5, g * 1.1, g * .9, g * .75], 16)
    o = funde(s.hecha(), 'a', .017, 4); d = o.data; P, N = datos(d); y, z = P[:, 1], P[:, 2] - .36; A = np.arctan2(z, y); r = np.hypot(y, z); c = np.stack([np.cos(A), np.sin(A)], -1); C, h, su = corteza_real(P, c, P[:, 0], 17, 8, .042); T = ss(.6, .9, np.abs(N[:, 0])) * (np.abs(P[:, 0]) > L / 2 - .08) * ss(R * .93, R * .86, r)
    pelada = ss(.6, .66, fb(P * [.5, 1, 1], 1.5, 12)) * ss(.9, .3, np.abs(P[:, 0]) / (L / 2)); f = fb(np.column_stack([c * 6, P[:, 0] * 1.3]), 1, 3); C = mez(C, mez(tr(P, lin('8E6E4E')), tr(P, lin('C4A47C')), f), pelada); h = h * (1 - pelada) - .012 * pelada + .008 * f * pelada; C, h = liquen(P, N, C, h, su, .6, 9, ss(.2, .75, N[:, 2]) * (1 - pelada)); mu = ss(R * 1.6, R * 1.7, r) * ss(.5, .8, N @ np.array([.3, .5, .8])); C = mez(C, tr(P, lin('C49A68')), mu)
    C, ht = corte(P, y, z, R, C, T, 6); h = h * (1 - T) + ht; mueve(d, P + N * h[:, None]); pinta(d, C); return cierra([o], [aligera(o, 520, 'b', simetria=False)], 'tronco_caido')
HOJA = ((0, .12), (.28, .92), (.6, .85), (1, .05))
def hojas_sueltas(centros, num, tam, sem, alta, plano=.35):
    """Hojas ovaladas pequeñas: 6 puntas (4 triángulos) en el ligero y con nervios en el detallado."""
    r = random.Random(sem); v = []; f = []; inf = []
    for ci, (c, R) in enumerate(centros):
        c = V(c); R = V((R,) * 3) if isinstance(R, (int, float)) else V(R); m0 = max(R)
        for i in range(int(num * (m0 / max(max(x[1]) if not isinstance(x[1], (int, float)) else x[1] for x in centros)) ** 1.6)):
            tot = num; z = 1 - (i + .5) / tot * 1.5 * (tot / max(1, int(num * (m0 / max(max(x[1]) if not isinstance(x[1], (int, float)) else x[1] for x in centros)) ** 1.6))); a = i * 2.39996 + ci * 1.3; q = math.sqrt(max(0, 1 - z * z)); n = V((q * math.cos(a), q * math.sin(a), z)); p = c + V((n.x * R.x, n.y * R.y, n.z * R.z)) * r.uniform(.8, 1.12)
            fu = V((n.x, n.y, -.15)); fu = fu.normalized() if q > .2 else V((math.cos(i), math.sin(i), 0)); g = r.uniform(-1.1, 1.1); t = (Matrix.Rotation(g, 3, n) @ fu); nn = (n * .75 + V((r.uniform(-.55, .55), r.uniform(-.55, .55), .55))).normalized(); t = (t - nn * t.dot(nn)).normalized(); l = nn.cross(t); L = tam * r.uniform(.7, 1.2); W = L * .33; b = len(v); tono = r.random(); pro = (p - c).length / m0
            if alta:
                nt, nx = 9, 8
                for k in range(nt + 1):
                    s = -.03 + 1.06 * k / nt; w = float(np.interp(s, [x[0] for x in HOJA], [x[1] for x in HOJA])) * W * 1.12 + W * .05
                    for x in range(nx + 1): e = x / nx * 2 - 1; ner = .5 * math.exp(-(e * 9) ** 2) + .3 * math.exp(-((((s * 5 - abs(e) * 1.4) % 1) - .5) * 7) ** 2); v.append(p + t * L * (s - .3) + l * w * e + nn * (W * .10 * (.5 - abs(e) * .3 - ner * .5))); inf.append((tono, s, e, z, pro))
                for k in range(nt):
                    for x in range(nx): o = b + k * (nx + 1) + x; f.append((o, o + nx + 1, o + nx + 2, o + 1))
            else:
                for s, e in ((0, 0), (.28, -1), (.28, 1), (.6, -1), (.6, 1), (1, 0)): w = float(np.interp(s, [x[0] for x in HOJA], [x[1] for x in HOJA])) * W; v.append(p + t * L * (s - .3) + l * w * e); inf.append((tono, s, e, z, pro))
                f += [(b, b + 1, b + 2), (b + 1, b + 3, b + 4, b + 2), (b + 3, b + 5, b + 4)]
    fs = []
    for q in f: u = (V(v[q[1]]) - V(v[q[0]])).cross(V(v[q[-1]]) - V(v[q[0]])); fs.append(q)
    d = malla(v, fs); nz = datos(d)[1]
    if nz[:, 2].mean() < 0: d.flip_normals()
    return d, np.array(inf)
def pinta_hojas(d, I, a, b, c, raras=.12):
    P, N = datos(d); t, s, e, z, pr = I.T; C = mez(tr(P, lin(a)), tr(P, lin(b)), np.clip(t * .55 + .6 * ss(-.4, .95, z) - .1, 0, 1)); C = mez(C, tr(P, lin(c)), ss(1 - raras, 1 - raras * .6, (t * 7.3) % 1) * .6); q = np.abs(e); ner = np.maximum(ss(.16, .05, q), .55 * ss(.14, .04, np.abs(((s * 5 - q * 1.4) % 1) - .5))); C = C * (.6 + .3 * s + .75 * (pr - .8))[:, None]; pinta(d, mez(C, C * 1.55 + .02, ner * .6))
def nucleo(centros, k, sg, an, col):
    s = Suma()
    for c, R in centros: R = V((R,) * 3) if isinstance(R, (int, float)) else V(R); s.bola(c, R * k, seg=sg, an=an)
    d = malla(s.v, s.f); P, N = datos(d); f = fb(P, 7, 2); pinta(d, mez(tr(P, lin(col) * .35), tr(P, lin(col)), f * ss(-.6, .9, N[:, 2]))); return d
def arbusto(n, bayas=False):
    r0 = random.Random(8 if bayas else 3); ce = [((0, 0, .45), (.52, .5, .42)), ((.46, .16, .3), (.36, .38, .3)), ((-.42, .22, .33), (.4, .36, .32)), ((.08, -.44, .27), (.4, .34, .28))]; par = []
    for alta in (True, False):
        d, I = hojas_sueltas(ce, 74, .27, 5, alta); pinta_hojas(d, I, *(('2F5220', '7F9A3E', 'B59A3E') if not bayas else ('274A30', '5E8A48', '8FA050'))); o = [pon(d, 'h'), pon(nucleo(ce, .8, 24 if alta else 8, 12 if alta else 4, '2C4419'), 'n')]
        if bayas:
            s = Suma(); r = random.Random(3)
            for i in range(14): c, R = ce[i % 4]; a = i * 2.4; z = r.uniform(.35, .9); q = math.sqrt(1 - z * z); s.bola(V(c) + V((q * math.cos(a) * R[0], q * math.sin(a) * R[1], z * R[2])) * 1.1, .05, seg=14 if alta else 5, an=8 if alta else 3)
            e = malla(s.v, s.f); P, N = datos(e); pinta(e, mez(tr(P, lin('8E1424')), tr(P, lin('E8483C')), ss(.1, .9, N[:, 2]))); o.append(pon(e, 'b'))
        par.append(o)
    return cierra(par[0], par[1], n)
def arbol():
    ce = [((.1, 0, 5.75), (1.35, 1.25, .95)), ((1.4, .35, 5.0), (1.0, .9, .7)), ((-1.3, .6, 5.15), (1.05, .95, .72)), ((.35, -1.4, 4.95), (1.0, .9, .68)), ((.35, 1.45, 5.05), (.95, .95, .7)), ((-1.05, -.9, 4.75), (.8, .75, .55))]; s = Suma(); T0 = [(0, 0, -.1), (.04, .02, .8), (-.05, .06, 1.8), (.03, 0, 2.9), (.1, 0, 4.0), (.1, 0, 5.3)]
    t = curva(T0, 5); s.tubo(t, [.47 - .33 * (k / (len(t) - 1)) ** .8 for k in range(len(t))], 40); raices(s, .47, 6, 9, .75, .17, alto=1.1); rr = random.Random(2)
    for i, (c, R) in enumerate(ce[1:]):
        c = V(c); b = V(t[int(len(t) * (.42 + .07 * i))]); m = b.lerp(c, .5) + V((0, 0, -.12)); q = curva([b, m, c], 6); s.tubo(q, [.17 - .11 * k / (len(q) - 1) for k in range(len(q))], 14); e = m + V((rr.uniform(-.5, .5), rr.uniform(-.5, .5), .75)); s.tubo([m, m.lerp(e, .5) + V((.05, 0, 0)), e], [.09, .07, .035], 10)
    o = funde(s.hecha(), 't', .024, 4); d = o.data; P, N = datos(d); A = np.arctan2(P[:, 1], P[:, 0]); r = np.hypot(P[:, 0], P[:, 1]); c = np.stack([np.cos(A), np.sin(A)], -1); C, h, su = corteza_real(P, c, P[:, 2] - .6 * np.maximum(0, r - .5), 17, 5, .045); C, h = liquen(P, N, C, h, su, .55, 7, np.maximum(ss(1.1, .1, P[:, 2]) * .9, .4 * ss(.2, .9, -c[:, 0]))); mueve(d, P + N * (h * ss(5, 3, P[:, 2]))[:, None]); pinta(d, C); lo = aligera(o, 900, 'tl', simetria=False); par = [[o], [lo]]
    for k, alta in enumerate((True, False)): d, I = hojas_sueltas(ce, 118, .5, 9, alta); pinta_hojas(d, I, '2E5520', '85A03C', 'C09A40'); par[k] += [pon(d, 'h'), pon(nucleo(ce, .8, 32 if alta else 9, 16 if alta else 5, '2C4419'), 'n')]
    return cierra(par[0], par[1], 'arbol')
def arbusto_b():
    """El arbusto de relleno, con la cuarta parte de hojas."""
    ce = [((0, 0, .45), (.62, .6, .42)), ((.3, -.3, .32), (.45, .42, .32))]; par = []
    for alta in (True, False): d, I = hojas_sueltas(ce, 46, .42, 5, alta); pinta_hojas(d, I, '2F5220', '7F9A3E', 'B59A3E'); par.append([pon(d, 'h'), pon(nucleo(ce, .82, 24 if alta else 7, 12 if alta else 4, '2C4419'), 'n')])
    return cierra(par[0], par[1], 'arbusto_b')
def arbol_b():
    """Árbol de segunda fila: tronco sencillo y hojas grandes."""
    ce = [((0, 0, 5.4), (1.5, 1.45, 1.)), ((1.2, .7, 4.8), (1.05, 1., .7)), ((-1.2, .5, 4.9), (1.05, 1., .7)), ((.1, -1.25, 4.8), (1.1, 1., .7))]; par = []
    for alta in (True, False):
        s = Suma(); s.tubo([(0, 0, -.1), (.04, 0, 1.6), (0, .03, 3.2), (.05, 0, 5)], [.6, .4, .33, .2], 60 if alta else 8)
        for i in range(5): a = i * 1.257; s.tubo([(math.cos(a) * .3, math.sin(a) * .3, .45), (math.cos(a) * .8, math.sin(a) * .8, .12), (math.cos(a) * 1.35, math.sin(a) * 1.35, -.08)], [.2, .14, .04], 16 if alta else 4)
        o = pon(malla(s.v, s.f), 't'); P, N = datos(o.data); A = np.arctan2(P[:, 1], P[:, 0]); C, h, su = corteza_real(P, np.stack([np.cos(A), np.sin(A)], -1), P[:, 2], 17, 5, .045); C, h = liquen(P, N, C, h, su, .5, 7, ss(1.2, .1, P[:, 2])); pinta(o.data, C)
        d, I = hojas_sueltas(ce, 62, .74, 9, alta); pinta_hojas(d, I, '2E5520', '85A03C', 'C09A40'); par.append([o, pon(d, 'h'), pon(nucleo(ce, .84, 32 if alta else 8, 16 if alta else 4, '2C4419'), 'n')])
    return cierra(par[0], par[1], 'arbol_b')
