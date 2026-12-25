"""El ciervo guardián por piezas sueltas (tronco, cabeza y patas), con los mismos puntos de giro que usa Ciervo.cs."""
import random
PELO = lin('A8622C'); LOMO = lin('5E331B'); CREMA = lin('F3DFB6'); PEZ = lin('2A1A12'); MUSGO = lin('7FA53A'); MUSGO2 = lin('4B6E26'); ASTA = lin('F0DEB0'); ASTA0 = lin('7A5A38')
CUELLO = V((0, .78, 1.46)); PATA_D = V((.21, .58, 1.13)); PATA_T = V((.21, -.72, 1.13))
def tr(P, n): return np.tile(n, (len(P), 1))
def pelaje(P, N, G):
    """G: posición dentro del ciervo entero, para que los dibujos casen de una pieza a otra."""
    f = fb(G, 5, 1); hebra = fb(G * np.array([1, .3, .8]), 26, 7)
    C = mez(tr(P, PELO), tr(P, LOMO), ss(.45, .95, N[:, 2] + (f - .5) * .7)); C = mez(tr(P, CREMA), C, ss(-.8, -.15, N[:, 2] + (f - .5) * .35))
    return C * (.72 + .56 * hebra)[:, None], hebra
def motas(G, N):
    """Motas claras en dos hileras a cada lado del lomo."""
    r = np.zeros(len(G))
    for l in (-1, 1):
        for fila in range(2):
            for i in range(8):
                c = np.array([l * (.17 + .13 * fila), .62 - i * .19 + .08 * fila, 1.62 - .15 * fila]); e = np.linalg.norm((G - c) * np.array([1, .8, .55]), axis=1); r = np.maximum(r, ss(.06, .042, e))
    return r * ss(0, .3, N[:, 2])
def hojas(sitios, alta, rng):
    """Crin de hojas: cada una es una lámina con nervio."""
    s = Suma(); inf = []
    for p, dirr, l in sitios:
        d = V(dirr).normalized(); a = d.cross(V((0, 0, 1))).normalized(); a = (a + V((0, 0, rng.uniform(-.35, .35)))).normalized(); u = a.cross(d).normalized(); b = len(s.v); h = rng.random(); n = 6 if alta else 2; w = l * .3
        ks = [i / n for i in range(n + 1)]
        for t in ks:
            q = p + d * (l * t) + u * (.16 * l * math.sin(t * 2.6)); an = w * math.sin(math.pi * min(1, .1 + .9 * t) ** .8) + .002
            for x in (-1, 0, 1): s.v.append(q + a * (x * an) - u * (0 if x else .22 * an)); inf.append((h, t, abs(x)))
        for i in range(n):
            for x in (0, 1): k = b + i * 3 + x; s.f.append((k, k + 1, k + 4, k + 3))
    d = malla(s.v, s.f); inf = np.array(inf); C = mez(tr(inf, MUSGO2), tr(inf, MUSGO), ss(0, .7, inf[:, 1]) * .8 + .2 * inf[:, 0]); C = mez(C, tr(inf, lin('C9D870')), (1 - inf[:, 2]) * .35); C = mez(C, tr(inf, lin('D08A3A')), (inf[:, 0] > .8) * .55); pinta(d, C); return d
def cierra(alto, bajo, n):
    H = junta(alto, n + '_alto'); L = junta(bajo, n, 'Hechos'); [bpy.data.objects.remove(o) for o in alto + bajo]; return H, L
def tallos(alta):
    s = Suma(); n = 8 if alta else 1; lad = 12 if alta else 5; inf = []
    def curva(ps, r0, r1):
        q = [V(p) for p in ps]; o = []; m = len(q) - 1
        for i in range(m):
            a, b, c, d = q[max(i - 1, 0)], q[i], q[i + 1], q[min(i + 2, m)]
            for k in range(n): t = k / n; o.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
        o.append(q[-1]); k = len(s.v); s.tubo(o, [r0 + (r1 - r0) * (i / (len(o) - 1)) ** .8 for i in range(len(o))], lad, not alta); inf.extend([0] * (len(s.v) - k))
    for l in (-1, 1):
        W = lambda x, y, z: (l * x, y, z); T = [W(.08, .44, .86), W(.13, .4, 1.0), W(.27, .3, 1.14), W(.54, .24, 1.27), W(.82, .4, 1.35), W(.97, .72, 1.43)]
        curva(T, .085, .012); curva([T[2], W(.3, .46, 1.22), W(.26, .84, 1.36)], .058, .008); curva([T[3], W(.6, .5, 1.34), W(.6, .84, 1.46)], .056, .008); curva([T[3], W(.63, .1, 1.37), W(.77, -.16, 1.52)], .054, .008); curva([T[4], W(.98, .36, 1.42), W(1.18, .3, 1.5)], .048, .008)
    d = malla(s.v, s.f); P, N = datos(d); f = fb(P * np.array([1, 1, 1]), 22, 3); e = np.linalg.norm(P - np.array([0, .4, .95]), axis=1); C = mez(tr(P, ASTA0), tr(P, ASTA), ss(.1, .75, e + .3 * (f - .5))) * (.7 + .55 * f)[:, None]
    if alta: mueve(d, P + N * ((f - .5) * .022)[:, None])
    pinta(d, C); return d
def cuerpo():
    """Tronco, cuello y cabeza de una sola pieza: así el cuello dobla sin abrirse."""
    s = Suma(); B = s.bola; O = CUELLO
    B((0, .5, 1.3), (.36, .46, .43), seg=32, an=18); B((0, .15, 1.27), (.33, .5, .37), seg=32, an=18); B((0, -.3, 1.3), (.31, .5, .34), seg=32, an=18); B((0, -.68, 1.34), (.35, .42, .39), seg=32, an=18)
    B((0, .78, 1.42), (.24, .3, .3)); B((0, .72, 1.2), (.2, .24, .26)); B((0, .45, 1.6), (.17, .36, .17)); B((0, -.72, 1.62), (.2, .28, .13))
    for l in (-1, 1): B((l * .22, .56, 1.2), (.17, .27, .33)); B((l * .22, -.7, 1.18), (.18, .3, .33))
    B((0, -1.06, 1.42), (.09, .16, .15)); B((0, -1.2, 1.32), (.07, .1, .15))
    s.tubo([O + V(p) for p in ((0, -.22, -.12), (0, .02, .14), (0, .17, .36), (0, .27, .56), (0, .4, .74))], [.29, .25, .19, .16, .14], 20)
    for c, r in (((0, .5, .78), (.165, .22, .165)), ((0, .44, .86), (.14, .14, .1)), ((0, .7, .73), (.115, .2, .105)), ((0, .88, .71), (.095, .12, .085)), ((0, .74, .66), (.085, .2, .06))): B(O + V(c), r)
    for l in (-1, 1): B(O + V((l * .12, .56, .83)), (.05, .09, .05)); B(O + V((l * .1, .43, .9)), (.055, .06, .06))
    a = funde(s.hecha(), 'cuerpo_alto', .015, 7); d = a.data; P, N = datos(d); C, h = pelaje(P, N, P); q = P - np.array(O); cab = ss(.35, .55, q[:, 2] * .85 + q[:, 1] * .5)[:, None]; cl = tr(P, CREMA) * (.75 + .5 * h)[:, None]
    C = mez(C, tr(P, CREMA), motas(P, N) * (P[:, 1] < .72)); C = mez(C, tr(P, CREMA), ss(-1.08, -1.14, P[:, 1])); C = mez(C, cl, ss(.62, .86, P[:, 1]) * ss(1.42, 1.2, P[:, 2]))
    C = mez(C, cl, ss(.05, .2, q[:, 1] - q[:, 2] * .45) * ss(.62, .4, q[:, 2]) * ss(-.3, -.05, q[:, 2])); C = mez(C, tr(P, CREMA), ss(.8, .86, q[:, 1]) * .85 * cab[:, 0])
    C = mez(C, tr(P, LOMO), ss(.05, .02, np.abs(q[:, 0])) * ss(.5, .6, q[:, 1]) * ss(.82, .76, q[:, 1]) * ss(.2, .6, N[:, 2]) * .7 * cab[:, 0])
    for l in (-1, 1): e = np.linalg.norm((q - np.array([l * .15, .57, .82])) / np.array([1, 1.4, 1]), axis=1); C = mez(C, tr(P, CREMA), ss(.1, .075, e) * .8)
    mueve(d, P + N * ((h - .5) * .016)[:, None]); pinta(d, C); al = [a]; ba = [aligera(a, 2000, 'c')]; rng = random.Random(3); si = []
    for i in range(34):
        t = i / 33; y = .8 - t * 1.6; z = 1.72 + .05 * math.sin(t * 5) - .04 * t; x = rng.uniform(-.09, .09); si.append((V((x, y, z)), (x * 7 + rng.uniform(-.5, .5), -1, rng.uniform(.05, .5)), rng.uniform(.2, .33) * (1.15 - .5 * t)))
    for i in range(16): t = i / 15; p = O + V((rng.uniform(-.06, .06), -.2 + .5 * t, .16 + .62 * t)); si.append((p, (rng.uniform(-.7, .7), -1, rng.uniform(0, .4)), rng.uniform(.17, .28)))
    for alta, L in ((True, al), (False, ba)):
        s = Suma(); sg, an = (18, 10) if alta else (8, 5); s.bola((0, .97, .735), (.075, .05, .05), seg=sg, an=an); k0 = len(s.v)
        for l in (-1, 1): s.bola((l * .148, .59, .825), (.045, .062, .055), seg=sg, an=an)
        k = len(s.v)
        for l in (-1, 1): s.bola((l * .3, .38, .86), (.17, .08, .035), (0, -l * .3, -l * .45), sg, an)
        d = malla(s.v, s.f); P, N = datos(d); C = tr(P, PEZ); i = np.arange(len(P))
        for l in (-1, 1): e = np.linalg.norm(P - np.array([l * .165, .625, .865]), axis=1); C = mez(C, tr(P, [1., 1, 1]), ss(.024, .014, e) * (i >= k0) * (i < k))
        o = i >= k; C[o] = mez(tr(P, PELO), tr(P, lin('E0A08A')), ss(.15, .5, N[:, 1] * .5 + N[:, 2] * .3) * .8)[o]; pinta(d, C)
        for x, n in ((d, 'ojos'), (tallos(alta), 'astas')): x.transform(Matrix.Translation(O)); L.append(pon(x, n))
        L.append(pon(hojas(si, alta, random.Random(8)), 'h'))
    return cierra(al, ba, 'ciervo_cuerpo')
def pata(tras):
    s = Suma(); a = .1 if tras else 0; r = [.15, .125, .075, .062, .05, .055] if not tras else [.19, .16, .085, .066, .052, .057]
    s.tubo([(0, 0, .1), (0, -a * .3, -.18), (0, -a * 1.3, -.46), (0, a * .3, -.62), (0, .0, -.92), (0, .03, -1.0)], r, 16); s.bola((0, -a * .9, -.52 if not tras else -.48), (.078, .088, .1)); s.bola((0, .035, -1.0), (.066, .075, .06))
    h0 = Suma(); [h0.bola((l * .034, .06, -1.085), (.036, .085, .05)) for l in (-1, 1)]
    n = 'ciervo_pata_t' if tras else 'ciervo_pata_d'; o = funde(s.hecha(), 'p', .012, 5); d = o.data; P, N = datos(d); G = P + np.array(PATA_T if tras else PATA_D); C, h = pelaje(P, np.stack([N[:, 0], N[:, 1], np.clip(N[:, 2], -.1, .3)], -1), G); C = mez(tr(P, PEZ), C, ss(-1.0, -.72, P[:, 2] + .1 * h)); mueve(d, P + N * ((h - .5) * .012)[:, None]); pinta(d, C)
    q = funde(h0.hecha(), 'c', .01, 3); P, N = datos(q.data); pinta(q.data, tr(P, lin('1A100C')) * (.7 + .8 * fb(P, 20))[:, None]); return cierra([o, q], [aligera(o, 210, 'p2', simetria=False), aligera(q, 60, 'c2')], n)
