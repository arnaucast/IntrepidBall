"""Zarza, flor de la luz, brote, fuente y raíz. Necesita comun.py y ciervo.py (tr)."""
import random
TALLO = lin('4A1436'); TALLO2 = lin('9C3474'); PUA = lin('F3DDB8'); BR = lin('FF6A24'); VER = lin('8DB441'); VER2 = lin('3F6424'); DOR = lin('FFB21E'); MAD = lin('8A6A4A'); MAD2 = lin('4E3626')
def curva(ps, n):
    q = [V(p) for p in ps]; o = []; m = len(q) - 1
    for i in range(m):
        a, b, c, d = q[max(i - 1, 0)], q[i], q[i + 1], q[min(i + 2, m)]
        for k in range(n): t = k / n; o.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return o + [q[-1]]
def zarza(alta):
    r = random.Random(12); s = Suma(); lad = 12 if alta else 5; caminos = []
    for i in range(6):
        a = i * 1.047 + r.random() * .3; b = a + 2.5 + r.random() * .9; h = r.uniform(.5, .95); A = V((math.cos(a) * .95, math.sin(a) * .95, -.08)); B = V((math.cos(b) * .95, math.sin(b) * .95, -.08)); n = (B - A).cross(V((0, 0, 1))).normalized() * r.uniform(-.5, .5)
        c = curva([A, A.lerp(B, .25) + n * .8 + V((0, 0, h * .8)), A.lerp(B, .55) + n + V((0, 0, h)), A.lerp(B, .8) + n * .4 + V((0, 0, h * .55)), B], 6 if alta else 2); caminos.append(c); m = len(c) - 1
        s.tubo(c, [.055 + .06 * math.sin(math.pi * (k / m) ** .8) for k in range(m + 1)], lad)
    k0 = len(s.v)
    for c in caminos:
        m = len(c) - 1
        for t in (.18, .34, .5, .66, .82):
            x = t * m; i = int(x); p = c[i].lerp(c[min(i + 1, m)], x - i); tg = (c[min(i + 1, m)] - c[i]).normalized(); u = V((r.uniform(-1, 1), r.uniform(-1, 1), r.uniform(.1, 1.1))); u = (u - tg * u.dot(tg)).normalized(); s.tubo([p, p + u * .15 + tg * .01, p + u * .33 + tg * .07], [.062, .036, .002], 8 if alta else 3, not alta)
    d = malla(s.v, s.f); P, N = datos(d); i = np.arange(len(P)) >= k0; est = fb(P * np.array([1, 1, .4]), 16, 2); C = mez(tr(P, TALLO), tr(P, TALLO2), ss(.3, .7, est) * (.4 + .6 * ss(0, .7, P[:, 2]))); x = fb(P, 7, 9); g = ss(.60, .63, x) * ss(.70, .67, x) * ~i; C = mez(C, tr(P, BR), g); C[i] = (mez(tr(P, lin('A8708A')), tr(P, PUA), ss(.3, .5, est)))[i]
    if alta: mueve(d, P + N * ((fb(P, 18, 4) - .5) * .045 * ~i)[:, None])
    pinta(d, C, g); return d
def flor_luz(alta, cierre):
    s = Suma(); inf = []; nt, nx = (14, 8) if alta else (4, 2)
    for capa, (num, largo, an, alza) in enumerate(((7, 1.35, .40, .1), (7, 1.05, .34, .32), (5, .62, .24, .62))):
        for i in range(num):
            a = (i + capa * .5) / num * tau; al = min(1.45, alza + cierre * (1 - .1 * capa)); b = len(s.v); f = V((math.cos(a), math.sin(a), 0)); l = V((-math.sin(a), math.cos(a), 0)); p = f * .12 + V((0, 0, .12 + .05 * capa)); ps = [p]; ang = al * 1.25
            for k in range(nt): ang -= al * .75 / nt * (1 if cierre < .5 else -.45); p = p + (f * math.cos(ang) + V((0, 0, 1)) * math.sin(ang)) * (largo / nt); ps.append(p)
            for k, q in enumerate(ps):
                t = k / nt; w = an * (math.sin(math.pi * min(1, t * .82 + .13)) ** .7) * (1 if t < 1 else .12)
                for x in range(nx + 1): e = x / nx * 2 - 1; s.v.append(q + l * (w * e) + V((0, 0, .16 * w / an * an * e * e * 1.6))); inf.append((capa, t, e))
            for k in range(nt):
                for x in range(nx): v = b + k * (nx + 1) + x; s.f.append((v, v + nx + 1, v + nx + 2, v + 1))
    d = malla(s.v, s.f); I = np.array(inf); P, N = datos(d); t = I[:, 1]; C = mez(tr(P, lin('8FA6FF')), tr(P, lin('FBF6FF')), ss(.0, .75, t)); C = mez(C, tr(P, lin('C9A8F2')), ss(.75, 1, np.abs(I[:, 2])) * .55); C = mez(C, tr(P, lin('6E7FE6')), ss(.10, .02, np.abs(I[:, 2])) * ss(.95, .4, t) * .5); C = mez(C, tr(P, lin('FFE9A8')), ss(.3, .0, t) * .9); pinta(d, C, ss(.35, 0, t) * .35)
    c = Suma(); c.bola((0, 0, .2), (.2, .2, .15), seg=20 if alta else 9, an=12 if alta else 5)
    r = random.Random(2)
    for i in range(9): a = i * .7; u = V((math.cos(a), math.sin(a), 0)); p = u * .13 + V((0, 0, .26)); q = p + u * .13 + V((0, 0, .22)); c.tubo([p, p.lerp(q, .6) + V((0, 0, .04)), q], [.014, .013, .012], 6 if alta else 3); c.bola(q, .04, seg=10 if alta else 5, an=6 if alta else 3)
    e = malla(c.v, c.f); P, N = datos(e); C = mez(tr(P, lin('F08A1E')), tr(P, lin('FFE070')), ss(.2, .5, P[:, 2])); pinta(e, C, .35 + .5 * ss(.35, .5, P[:, 2])); return [pon(d, 'pet'), pon(e, 'cen')]
def brote():
    """La hoja grande sobre la que te subes: plana, con nervios y borde vuelto. El tallo se queda como está, que se estira."""
    def base(nr, na):
        v = [(0, 0, 0)]; f = []
        for j in range(1, nr + 1):
            for i in range(na): a = i / na * tau; e = j / nr; R = 1.35 * (1 + .05 * math.sin(a * 7) * e); z = .055 * ss(.86, 1, e) - .012 * (1 - e); v.append((math.cos(a) * R * e, math.sin(a) * R * e, z))
        for i in range(na): f.append((0, 1 + i, 1 + (i + 1) % na))
        for j in range(nr - 1):
            for i in range(na): a = 1 + j * na + i; b = 1 + j * na + (i + 1) % na; f.append((a, a + na, b + na, b))
        k = len(v); u = 1 + (nr - 1) * na
        for z, e in ((-.1, .98), (-.24, .6)):
            for i in range(na): x = v[u + i]; v.append((x[0] * e, x[1] * e, z))
        for i in range(na): j = (i + 1) % na; f.append((u + i, k + i, k + j, u + j)); f.append((k + i, k + na + i, k + na + j, k + j))
        return malla(v, f)
    a = pon(base(60, 210), 'ba'); P, N = datos(a.data); R = np.hypot(P[:, 0], P[:, 1]); A = np.arctan2(P[:, 1], P[:, 0]); s = A / tau * 14; q = np.abs(s - np.round(s)) * tau / 14 * R; ner = ss(.05, .012, q) * ss(1.34, .6, R); w = np.abs(((R * 5.5 + q * 7) % 1) - .5); sec = ss(.09, .03, w) * ss(.15, .4, R) * .6; n = np.maximum(ner, sec); f = fb(P, 6, 3); arr = N[:, 2] > .3
    C = mez(tr(P, lin('6E9A34')), tr(P, lin('A4C650')), f) * (.8 + .3 * ss(0, 1.3, R))[:, None]; C = mez(C, tr(P, lin('DCEB9A')), n * .75); C = mez(C, tr(P, lin('E9C35A')), ss(1.24, 1.33, R) * .8); C = np.where(arr[:, None], C, tr(P, VER2)); go = np.zeros(len(P))
    for i in range(5): a2 = i * 1.26 + .4; e = np.hypot(P[:, 0] - math.cos(a2) * .8, P[:, 1] - math.sin(a2) * .8); go = np.maximum(go, ss(.075, .05, e))
    C = mez(C, tr(P, DOR), go * arr); mueve(a.data, P + N * ((n * .022 + f * .015 + go * .03) * arr)[:, None]); pinta(a.data, C, go * arr * .7); return cierra([a], [pon(base(3, 22), 'bb')], 'brote_hoja')
def fuente():
    r = random.Random(6); al = Suma(); ba = Suma()
    for S, sg, an in ((al, 24, 14), (ba, 8, 4)):
        r = random.Random(6)
        for i in range(10): a = i / 10 * tau + r.uniform(-.1, .1); k = r.uniform(.8, 1.2); S.bola((math.cos(a) * 1.02, math.sin(a) * .95, .05), (.27 * k, .24 * k, .19 * k), (r.uniform(-.3, .3), r.uniform(-.3, .3), a), sg, an)
    d = al.hecha(); P, N = datos(d); f = fb(P, 5, 1); b = np.floor(fb(P, 4, 7) * 9) / 9; mueve(d, P + N * ((b - .5) * .09 + (fb(P, 15, 2) - .5) * .03)[:, None]); C = mez(tr(P, lin('6F6252')), tr(P, lin('BCA98A')), f); C = mez(C, tr(P, lin('7FA040')), ss(.45, .7, fb(P, 3, 5)) * ss(.3, .8, N[:, 2])); C = mez(C, tr(P, DOR), ss(.98, .78, np.hypot(P[:, 0], P[:, 1])) * .8); pinta(d, C)
    def agua(nr, na):
        v = [(0, 0, .09)]; F = []
        for j in range(1, nr + 1):
            for i in range(na): a = i / na * tau; e = j / nr; v.append((math.cos(a) * .98 * e, math.sin(a) * .9 * e, .09 - .02 * e))
        F += [(0, 1 + i, 1 + (i + 1) % na) for i in range(na)]
        for j in range(nr - 1):
            for i in range(na): a = 1 + j * na + i; b = 1 + j * na + (i + 1) % na; F.append((a, a + na, b + na, b))
        return malla(v, F)
    w = agua(40, 120); P, N = datos(w); R = np.hypot(P[:, 0], P[:, 1]); A = np.arctan2(P[:, 1], P[:, 0]); o = .5 + .5 * np.sin(A * 2 - R * 9 + 3 * fb(P, 3, 4)); C = mez(tr(P, lin('D9720A')), tr(P, lin('FFD04A')), ss(.3, .9, o)); C = mez(C, tr(P, lin('FFF3B8')), ss(.32, .05, R)); mueve(w, P + np.array([0, 0, 1]) * (o * .03 * ss(1, .7, R) + .1 * ss(.3, .02, R))[:, None]); pinta(w, C, .25 + .45 * ss(.7, 1, o) + .4 * ss(.4, 0, R))
    return cierra([pon(d, 'pi'), pon(w, 'ag')], [pon(ba.hecha(), 'pi2'), pon(agua(2, 14), 'ag2')], 'fuente')
def raiz(viva):
    s = Suma(); r = random.Random(3); s.bola((0, 0, 0), (.62, .62, .3), seg=28, an=14)
    for i in range(7):
        a = i * tau / 7; ps = []
        for k in range(9): t = k / 8; g = a + .55 * math.sin(t * 3 + i * 1.7); ps.append((math.cos(g) * (.25 + 1.3 * t), math.sin(g) * (.25 + 1.3 * t), .14 - .15 * t + .06 * math.sin(t * 7 + i)))
        s.tubo(ps, [.2 * (1 - t / 8) ** .8 + .03 for t in range(9)], 12)
        if i % 2 == 0: b = V(ps[5]); g = a + .9; s.tubo([b, b + V((math.cos(g) * .25, math.sin(g) * .25, 0)), b + V((math.cos(g) * .5, math.sin(g) * .5, -.06))], [.085, .06, .02], 10)
    o = funde(s.hecha(), 'ra', .018, 4); d = o.data; P, N = datos(d); A = np.arctan2(P[:, 1], P[:, 0]); R = np.hypot(P[:, 0], P[:, 1]); q = np.stack([A * 3.2, R * .8, P[:, 2] * 3], -1); ve = fb(q, 4, 2); sur = ss(.44, .36, ve)
    C = mez(tr(P, MAD), tr(P, lin('B9966A')), ss(.5, .8, ve)); C = mez(C, tr(P, MAD2), sur); E = None
    if viva: C = mez(tr(P, lin('B8651A')), tr(P, lin('F7B53A')), ss(.4, .75, ve)); C = mez(C, tr(P, lin('FFE680')), sur); E = sur * .7; C = mez(C, tr(P, lin('8DB441')), ss(.62, .7, fb(P, 5, 9)) * ss(.5, .9, N[:, 2]) * .8)
    mueve(d, P + N * ((ve - .5) * .07)[:, None]); pinta(d, C, E); return cierra([o], [aligera(o, 900, 'rb', simetria=False)], 'raiz_viva' if viva else 'raiz_seca')
