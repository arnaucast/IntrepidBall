"""Erizo sano, herido y corrupto, de pie y enroscado. Se lanza con Herramientas/vivo.sh (antes, comun.py)."""
import random
CR = lin('F2D3A4'); PIEL = lin('8A5A40'); OSC = lin('3B241C'); NEG = lin('140E10'); PUNTA = lin('FFE2A8'); ROSA = lin('D98A7A'); MOR = lin('3A1240'); MAG = lin('B02A86'); BRASA = lin('FF5A1E'); ORO = lin('FFC53A')
def cuerpo_erizo(bola):
    s = Suma()
    if bola:
        s.bola((0, 0, 0), (.43, .43, .43), seg=32, an=20); return s
    s.bola((0, -.03, .42), (.47, .53, .4), seg=32, an=20); s.bola((0, .42, .36), (.3, .27, .26)); s.bola((0, .62, .32), (.17, .2, .14)); s.bola((0, .76, .325), (.09, .1, .08))
    for l in (-1, 1):
        s.bola((l * .27, .36, .57), (.1, .05, .11), (0, l * .5, l * .3)); s.bola((l * .3, .3, .09), (.11, .16, .09)); s.bola((l * .3, -.32, .09), (.12, .17, .09))
    return s
def puas(bola, herido, rng):
    r = []; filas = []
    if bola:
        n = 96
        for i in range(n):
            z = 1 - 2 * (i + .5) / n; g = i * 2.39996; q = math.sqrt(1 - z * z); d = V((z, q * math.cos(g), q * math.sin(g)))
            if abs(d.x) > .88: continue
            filas.append((d * .38, (d + V((0, -.35 * d.z, .35 * d.y))).normalized(), .36, d))
    else:
        # Hileras de la frente a la cola, peinadas hacia atrás
        for j in range(9):
            t = -.30 + j * .235; k = (5, 7, 9, 10, 11, 11, 10, 8, 6)[j]
            for i in range(k):
                a = (i + (.5 if j % 2 else 0) - (k - 1) / 2 - (.25 if j % 2 else 0)) / (k - 1) * 2.5
                d = V((math.sin(a) * math.cos(t * .8 - .55), -math.sin(t * .95 - .55), math.cos(a) * math.cos(t * .95 - .55))).normalized()
                filas.append((V((0, -.03, .42)) + V((d.x * .43, d.y * .49, d.z * .37)), (d + V((0, -.55, .12))).normalized(), .34 + .06 * math.sin(j * .4), d))
    for i, (b, u, l, d) in enumerate(filas):
        if herido and rng.random() < .62: continue
        l *= rng.uniform(.88, 1.12); u = (u + V((rng.uniform(-.1, .1), rng.uniform(-.1, .1), rng.uniform(-.06, .06)))).normalized(); r.append((b, u, l, d, rng.random()))
    return r
def malla_puas(ps, alta, ancho=.062):
    s = Suma(); info = []
    for b, u, l, d, h in ps:
        a = len(s.v); lad = 8 if alta else 3; ts = (0, .18, .4, .62, .82, .97) if alta else (0, .45, 1); c = (u - d * u.dot(d)) * .12
        rs = [ancho * (1.0 if t < .3 else (1 - (t - .3) / .7) ** .8) + .002 for t in ts]
        s.tubo([b + u * (l * t) + c * (t * t * l * 2) for t in ts], rs, lad, not alta)
        for i in range(a, len(s.v)): info.append((h, np.clip((s.v[i] - b).dot(u) / l, 0, 1)))
    d = malla(s.v, s.f); return d, np.array(info).reshape(-1, 2)
def pinta_puas(d, info, malo):
    t = info[:, 1]; h = info[:, 0]
    if malo: C = mez(mez(np.tile(lin('16081C'), (len(t), 1)), np.tile(MOR, (len(t), 1)), ss(.1, .5, t)), np.tile(MAG, (len(t), 1)), ss(.55, .9, t)); C = C * (.75 + .6 * h)[:, None]; E = ss(.8, 1, t) * .35 * (h > .5)
    else: C = mez(np.tile(OSC, (len(t), 1)), np.tile(lin('7A4A2C'), (len(t), 1)), ss(.05, .35, t)); C = mez(C, np.tile(PUNTA, (len(t), 1)), ss(.42, .66, t)); C = mez(C, np.tile(lin('B5743A'), (len(t), 1)), ss(.86, .98, t)); C = C * (.82 + .3 * h)[:, None]; E = None
    pinta(d, C, E)
def grietas(P): # líneas entre celdas
    q = P * 4.2; i = np.floor(q); a = np.full(len(P), 9.); b = a.copy()
    for x in (-1, 0, 1):
        for y in (-1, 0, 1):
            for z in (-1, 0, 1): c = i + np.array([x, y, z]); p = c + np.stack([_h(c, k) for k in (1, 2, 3)], -1); e = np.linalg.norm(q - p, axis=1); b = np.where(e < a, a, np.minimum(b, e)); a = np.minimum(a, e)
    return 1 - ss(.03, .13, b - a)
def pinta_cuerpo(o, bola, malo, herido):
    d = o.data; P, N = datos(d); f = fb(P, 9, 3); n = len(P); T = lambda c: np.tile(c, (n, 1))
    pel = fb(P * np.array([1, .35, 1]), 34, 5); mueve(d, P + N * ((pel - .5) * .016)[:, None]); base = T(OSC if not herido else lin('9A5F4C')); cara = ss(.24, .36, P[:, 1] + .12 * f - .25 * np.maximum(P[:, 2] - .5, 0)) if not bola else ss(.8, .9, np.abs(P[:, 0]) / .43 + .1 * f - .05)
    if malo: base = T(lin('1E0C26')); claro = mez(T(lin('5A2A62')), T(lin('8C4A7E')), f)
    else: claro = mez(T(CR), T(lin('C98F5C')), ss(.35, .75, f))
    C = mez(base, claro, cara) * (.75 + .5 * pel)[:, None]; E = np.zeros(n)
    if not bola:
        bajo = ss(.16, .06, P[:, 2]); C = mez(C, T(PIEL if not malo else MOR), bajo)
        for l in (-1, 1):
            e = np.linalg.norm((P - np.array([l * .27, .39, .57])) / np.array([.075, .05, .085]), axis=1); C = mez(C, T(ROSA if not malo else MAG), ss(1.1, .7, e))
            if not malo: e = np.linalg.norm(P - np.array([l * .17, .58, .4]), axis=1); C = mez(C, T(ROSA), ss(.1, .03, e) * .55)
    if herido or malo:
        g = grietas(P + .05 * f[:, None]) * (ss(.3, .5, fb(P, 3, 8)) if malo else 1); C = mez(C, T(BRASA if malo else ORO), g); E = g
    pinta(d, C, E)
def ojos(malo, alta):
    s = Suma(); info = []
    for l in (-1, 1): s.bola((l * .165, .625, .475), (.085, .075, .095), seg=16 if alta else 8, an=10 if alta else 5)
    k = len(s.v); s.bola((0, .87, .355), (.085, .07, .065), seg=16 if alta else 7, an=10 if alta else 4); d = malla(s.v, s.f); P, N = datos(d); C = np.tile(NEG, (len(P), 1)); E = np.zeros(len(P)); i = np.arange(len(P)) < k
    if malo:
        x = np.abs(P[:, 0]) - .165; z = P[:, 2] - .475; C[i] = lin('FF8A1E'); E[i] = 1; r = (np.abs(x) < .016) & (np.abs(z) < .07); C[i & r] = lin('4A0610'); E[i & r] = 0; q = z > .062 + .6 * x; C[i & q] = lin('1E0C26'); E[i & q] = 0
    else:
        for l in (-1, 1): e = np.linalg.norm(P - np.array([l * .145, .67, .545]), axis=1); C = mez(C, np.tile([1., 1, 1], (len(P), 1)), ss(.034, .022, e))
        e = np.linalg.norm(P - np.array([-.02, .885, .41]), axis=1); C = mez(C, np.tile(lin('B89090'), (len(P), 1)), ss(.03, .012, e))
    pinta(d, C, E); return d
def zarza_erizo(bola, alta):
    """Tallos que salen de dentro, rodean el lomo y vuelven a entrar."""
    s = Suma(); c = V((0, 0, 0)) if bola else V((0, -.04, .42)); R = V((.5, .5, .5)) if bola else V((.5, .55, .46)); r2 = random.Random(5); n = 22 if alta else 9; lad = 10 if alta else 5; pu = []; caminos = []
    for k in range(4 if bola else 3):
        e = Euler((k * .9, k * .75, k * 1.3)) if bola else Euler(((-.25, -.25, .55)[k], 0, (.75, -.75, 0)[k])); ps = []
        for i in range(n):
            t = i / (n - 1); w = -.35 + t * (math.pi + .7); d = e.to_matrix() @ V((math.cos(w), .18 * math.sin(w * 3 + k), math.sin(w))); q = 1.3 + .1 * math.sin(w * 2.5 + k) - (.5 if t in (0, 1) else 0)
            ps.append(c + V((d.x * R.x, d.y * R.y, max(d.z, -.55 if not bola else -9) * R.z)) * q)
        caminos.append(ps); s.tubo(ps, [.02 + .055 * math.sin(math.pi * min(1, .12 + i / (n - 1) * .8)) for i in range(n)], lad)
    m = len(s.v)
    for ps in caminos:
        for t in (.25, .42, .58, .75):
            x = t * (n - 1); i = int(x); p = ps[i].lerp(ps[min(i + 1, n - 1)], x - i); u = (p - c).normalized(); u = (u + V((r2.uniform(-.5, .5), r2.uniform(-.5, .5), r2.uniform(-.2, .3)))).normalized(); s.tubo([p, p + u * .09, p + u * .2], [.036, .022, .002], 8 if alta else 3, not alta)
    d = malla(s.v, s.f); P, N = datos(d); f = fb(P, 14, 2); i = np.arange(len(P)) >= m; C = mez(np.tile(lin('4A1238'), (len(P), 1)), np.tile(lin('A8347E'), (len(P), 1)), ss(.35, .7, f)); C[i] = lin('F3D9B4') * (.6 + .5 * f[i])[:, None]; g = ss(.60, .64, fb(P, 11, 6)) * ss(.75, .7, fb(P, 11, 6)) * ~i; C = mez(C, np.tile(BRASA, (len(P), 1)), g); pinta(d, C, g)
    if alta: mueve(d, P + N * ((fb(P, 30, 4) - .5) * .02 * ~i)[:, None])
    return d
def erizo(nombre, bola=False, herido=False, malo=False, lado=512, x=0):
    rng = random.Random(4); a = funde(cuerpo_erizo(bola).hecha(), 'cuerpo_alto', .014, 5); pinta_cuerpo(a, bola, malo, herido); bajo = [aligera(a, 420 if not bola else 260, 'cuerpo_bajo')]; alto = [a]
    ps = puas(bola, herido, rng)
    for alta, l in ((True, alto), (False, bajo)):
        d, inf = malla_puas(ps, alta, .062 if not malo else .07); pinta_puas(d, inf, malo); l.append(pon(d, 'puas'))
        if not bola: l.append(pon(ojos(malo, alta), 'ojos'))
        if malo: l.append(pon(zarza_erizo(bola, alta), 'zarza'))
    H = junta(alto, nombre + '_alto'); L = junta(bajo, nombre, 'Hechos')
    for o in alto + bajo: bpy.data.objects.remove(o)
    return H, L
