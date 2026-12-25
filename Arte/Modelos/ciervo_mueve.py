"""Esqueleto y movimiento del ciervo. Los huesos no giran en reposo (ejes = ejes del mundo): estas fórmulas pasan tal cual a Ciervo.cs."""
ESC = 1.45
HUESOS = {'cadera': (None, (0, -.68, 1.36)), 'pecho': ('cadera', (0, -.1, 1.38)), 'cuello': ('pecho', tuple(CUELLO)), 'cabeza': ('cuello', (0, 1.12, 2.12)), 'cola': ('cadera', (0, -1.0, 1.44))}
for n, p, x, padre in (('di', PATA_D, -1, 'pecho'), ('dd', PATA_D, 1, 'pecho'), ('ti', PATA_T, -1, 'cadera'), ('td', PATA_T, 1, 'cadera')):
    b = (x * p.x, p.y, p.z); r = -.02 if n[0] == 'd' else -.12
    HUESOS[n + '1'] = (padre, b); HUESOS[n + '2'] = (n + '1', (b[0], b[1] + r, b[2] - .5)); HUESOS[n + '3'] = (n + '2', (b[0], b[1] + .02, b[2] - .95))
def pesos(pieza, P):
    """P en coordenadas del ciervo entero -> {hueso: peso}"""
    w = {}
    if pieza == 'cuerpo':
        t = ss(-.55, .2, P[:, 1]); c = ss(-.98, -1.08, P[:, 1]); w['cola'] = c; w['cadera'] = (1 - t) * (1 - c); w['pecho'] = t * (1 - c)
        for n in ('di', 'dd', 'ti', 'td'):  # hombros y muslos acompañan a la pata
            o = np.array(HUESOS[n + '1'][1]); d = P - o; k = .5 * ss(.42, .1, np.hypot(d[:, 1], d[:, 2] * .8)) * ss(.05, .2, np.abs(P[:, 0])) * (np.sign(P[:, 0]) == np.sign(o[0])); q = 'pecho' if n[0] == 'd' else 'cadera'
            for z in list(w): w[z] = w[z] * (1 - k)
            w[n + '1'] = k
        q = P - np.array(CUELLO); h = q[:, 2] * .85 + q[:, 1] * .5; k = ss(-.16, .3, h) * ss(-.5, -.12, q[:, 1]); k = np.maximum(k, ss(.5, .6, h)); c = ss(.66, .84, h)
        for z in list(w): w[z] = w[z] * (1 - k)
        w['cuello'] = k * (1 - c); w['cabeza'] = k * c
    else:
        z = P[:, 2] - 1.13; a = ss(-.4, -.6, z); c = ss(-.89, -.97, z); w[pieza + '3'] = c; w[pieza + '2'] = a * (1 - c); w[pieza + '1'] = (1 - a) * (1 - c)
    return w
def ciervo_entero():
    """Une las piezas en una sola malla con una sola textura y le pone el esqueleto."""
    piezas = [('cuerpo', cuerpo(), V((0, 0, 0)), 1)]; pd = pata(0); pt = pata(1)
    for n, (H, L), p in (('di', pd, PATA_D), ('dd', pd, PATA_D), ('ti', pt, PATA_T), ('td', pt, PATA_T)): piezas.append((n, (H, L), V((p.x * (1 if n[1] == 'd' else -1), p.y, p.z)), 1))
    alto = []; bajo = []; W = []
    for n, (H, L), p, _ in piezas:
        for o, l in ((H, alto), (L, bajo)): k = pon(o.data.copy(), 'j_' + n); k.location = p; l.append(k)
        P, _n = datos(L.data); W.append((n, P + np.array(p)))
    bpy.context.view_layer.update(); H = junta(alto, 'ciervo_alto'); L = junta(bajo, 'ciervo', 'Hechos')
    for o in alto + bajo + [x for _n, par, _p, _q in piezas[:1] for x in par] + list(pd) + list(pt): bpy.data.objects.remove(o)
    hornea(L, H, 'ciervo', 1024, .035); H.hide_set(True); H.hide_render = True
    ar = bpy.data.armatures.new('esqueleto'); A = pon(ar, 'esqueleto', 'Hechos'); bpy.context.view_layer.update()
    with bpy.context.temp_override(**ctx()):
        [k.select_set(False) for k in list(bpy.context.view_layer.objects) if k]; A.select_set(True); bpy.context.view_layer.objects.active = A; bpy.ops.object.mode_set(mode='EDIT')
        for n, (pa, p) in HUESOS.items():
            b = ar.edit_bones.new(n); b.head = p; b.tail = V(p) + V((0, .12, 0)); b.roll = 0
            if pa: b.parent = ar.edit_bones[pa]
        bpy.ops.object.mode_set(mode='OBJECT')
    i = 0; sg = {n: L.vertex_groups.new(name=n) for n in HUESOS}
    for n, P in W:
        for h, w in pesos(n, P).items():
            for k in np.nonzero(w > .01)[0]: sg[h].add([int(i + k)], float(w[k]), 'REPLACE')
        i += len(P)
    assert i == len(L.data.vertices); m = L.modifiers.new('e', 'ARMATURE'); m.object = A; L.parent = A; A.scale = (ESC,) * 3
    for b in A.pose.bones: b.rotation_mode = 'XYZ'
    return A, L
# ---------- Movimiento ----------
def lerp(a, b, t): return a + (b - a) * t
def clamp01(x): return max(0., min(1., x))
def suave(x): x = clamp01(x); return x * x * (3 - 2 * x)
def zancada(v):
    """Medio paso (metros del modelo), parte del ciclo con la pezuña en el suelo, duración del ciclo y cuánto galopa (0-1)."""
    g = suave((v - 3.2) / 4.5); d = lerp(lerp(.12, .33, clamp01(v / 2.2)), .5, g); apoyo = lerp(.62, .36, g); return d, apoyo, 2 * d * ESC / (max(v, .05) * apoyo), g
def angulo(y, z): return math.atan2(y, -z)
def dobla(cad, pie, l1, l2, atras):
    """Dos huesos que llegan de la cadera al pie: ángulos (en el mundo) del de arriba y del de abajo."""
    y, z = pie[0] - cad[0], pie[1] - cad[1]; D = min(math.hypot(y, z), (l1 + l2) * .999); a = angulo(y, z); k = math.acos(max(-1, min(1, (l1 * l1 + D * D - l2 * l2) / (2 * l1 * D)))); u = a - k if atras else a + k
    ky, kz = cad[0] + l1 * math.sin(u), cad[1] - l1 * math.cos(u); return u, angulo(pie[0] - ky, pie[1] - kz)
def gira(p, c, a): y, z = p[0] - c[0], p[1] - c[1]; return c[0] + y * math.cos(a) - z * math.sin(a), c[1] + y * math.sin(a) + z * math.cos(a)
def fase_pata(n, paso, g): camina, galopa = {'ti': (0, 0), 'di': (.25, .52), 'td': (.5, .11), 'dd': (.75, .63)}[n]; return (paso + lerp(camina, galopa, g)) % 1
def pose(paso, v, agacha=0., encabrita=0., tiempo=0., escarba=0., tirones=0.):
    """paso: ciclos dados (0-1 repite). Devuelve {hueso: (x, y, z) en radianes} y cuánto sube el cuerpo."""
    d, apoyo, _, g = zancada(v); m = clamp01(v / .8); d *= m; r = {}; D = math.radians; c = paso * tau; resp = math.sin(tiempo * 1.9); flex = math.sin(c + .6) * g * m
    alto = .008 * resp - .012 + m * lerp(-.035 - .015 * math.cos(2 * c), -.085 + .05 * math.sin(c + 2.2), g) - .07 * tirones + .1 * encabrita - .05 * agacha * (1 - m)
    r['cadera'] = (D(8) * flex + D(38) * encabrita + D(5) * math.sin(c + 2.6) * g * m - D(4) * tirones, 0, D(3) * math.sin(c) * (1 - g) * m)
    r['pecho'] = (-D(12) * flex - D(7) * agacha * (1 - .6 * m), D(2.5) * math.sin(c) * (1 - g) * m, -D(5) * math.sin(c) * (1 - g) * m)
    cc = HUESOS['cadera'][1][1:]; cp = HUESOS['pecho'][1][1:]; t1 = r['cadera'][0]; t2 = t1 + r['pecho'][0]
    for n in ('ti', 'di', 'td', 'dd'):
        f = fase_pata(n, paso, g); delante = n[0] == 'd'; h, k, p = (HUESOS[n + str(j)][1][1:] for j in (1, 2, 3)); l1 = math.hypot(k[0] - h[0], k[1] - h[1]); l2 = math.hypot(p[0] - k[0], p[1] - k[1])
        if f < apoyo: x = 1 - 2 * f / apoyo; y = d * x; z = .11 * (d / .5) * abs(x) ** 2.5; pie = -D(38) * (d / .5) * max(0, -x) ** 2 + D(14) * (d / .5) * max(0, x) ** 3
        else: u = (f - apoyo) / (1 - apoyo); y = lerp(-d, d, suave(u)); z = .11 * (d / .5) + lerp(.13, .3, g) * m * math.sin(math.pi * u); pie = lerp(-D(38), D(14), u) * (d / .5) - D(55) * m * math.sin(math.pi * u) * (1 - u)
        th = t2 if delante else t1; q = gira(h, cp, r['pecho'][0]) if delante else h; q = gira(q, cc, t1); q = (q[0], q[1] + alto)  # dónde ha quedado el hombro o la cadera
        u1, u2 = dobla(q, (p[0] + y, p[1] + z), l1, l2, not delante); a1 = u1 - angulo(k[0] - h[0], k[1] - h[1]) - th; a2 = u2 - angulo(p[0] - k[0], p[1] - k[1]) - th - a1; a3 = pie - th - a1 - a2
        if delante and encabrita > 0: e = suave(encabrita * 2.5); w = tiempo * 9 + (0 if n == 'di' else 2); a1 = lerp(a1, D(58) + D(10) * math.sin(w), e); a2 = lerp(a2, -D(82) + D(16) * math.sin(w + 1), e); a3 = lerp(a3, -D(30), e)
        if n == 'dd' and escarba > 0: w = (tiempo * 2.3) % 1; ida = suave(w * 2) if w < .5 else 1 - suave(w * 2 - 1); a1 = lerp(a1, D(-22 + 56 * ida), escarba); a2 = lerp(a2, -D(12) - D(48) * math.sin(math.pi * w), escarba)
        r[n + '1'] = (a1, 0, 0); r[n + '2'] = (a2, 0, 0); r[n + '3'] = (a3, 0, 0)
    cab = math.sin(c * (1 if g > .5 else 2) + .9) * m
    r['cuello'] = (D(1.5) * resp - D(lerp(4, 8, g)) * cab - D(56) * agacha - D(14) * g * (1 - agacha) - t2 * .5 * g + D(14) * encabrita + D(5) * tirones * math.sin(tiempo * 17), 0, D(20) * tirones * math.sin(tiempo * 11)); r['cabeza'] = (D(lerp(3, 5, g)) * cab - D(6) * agacha + D(10) * g * (1 - agacha) - D(26) * encabrita, D(12) * tirones * math.sin(tiempo * 13), 0)
    r['cola'] = (D(26) * g * m + D(20) * encabrita, 0, D(14) * math.sin(tiempo * 3.1) + D(20) * math.sin(c) * m); return r, alto
def guion_ciervo(t):
    """(velocidad, agacha, encabrita, escarba, tirones) de una muestra: anda, galopa, avisa, embiste, se engancha, se suelta y se encabrita."""
    e = lambda a, b: suave((t - a) / (b - a)); v = 2.1 * e(0, .4); v = lerp(v, 7.5, e(3, 3.8)); v = lerp(v, 0, e(5.4, 5.9)); v = lerp(v, 12, e(7.1, 7.35)); v = v if t < 8.4 else 0
    return v, e(5.8, 6.3) * (1 - e(10.4, 10.9)), e(11.3, 11.8) * (1 - e(12.4, 12.9)), e(6.2, 6.4) * (1 - e(6.95, 7.1)), (t > 8.4) * (1 - e(9.9, 10.4))
PASOS = []
def anima_ciervo(A, fps=30, dur=14):
    PASOS.clear()
    sc = bpy.context.scene; sc.render.fps = fps; sc.frame_start = 1; sc.frame_end = fps * dur; A.animation_data_clear(); paso = 0; suelo = bpy.data.objects.get('marcas'); y = 0
    if not suelo:
        s = Suma(); r = random.Random(1)
        for i in range(420): s.bola((r.uniform(-4, 4), i * .4 - 6, .0), (.07 + .08 * r.random(), .07 + .08 * r.random(), .02), seg=7, an=3)
        suelo = pon(malla(s.v, s.f), 'marcas', 'Hechos'); m = bpy.data.materials.new('marca'); m.diffuse_color = (.3, .16, .09, 1); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs[0].default_value = (.22, .1, .05, 1); suelo.data.materials.append(m)
    suelo.animation_data_clear()
    for k in range(fps * dur):
        t = k / fps; v, ag, en, es, ti = guion_ciervo(t); paso += (1 / fps) / zancada(v)[2] if v > .02 else 0; y += v / fps; r, z = pose(paso, v, ag, en, t, es, ti)
        for n, e in r.items(): b = A.pose.bones[n]; b.rotation_euler = e; b.keyframe_insert('rotation_euler', frame=k + 1)
        b = A.pose.bones['cadera']; b.location = (0, 0, z); b.keyframe_insert('location', frame=k + 1); suelo.location = (0, -y, 0); suelo.keyframe_insert('location', frame=k + 1); PASOS.append((paso, v, y))
def tira(marcos, n, giro, centro=(0, 0, 1.6), d=9):
    """Fotos de varios momentos, para comprobarlo."""
    mira_a(centro, d, giro)
    for k, f in enumerate(marcos): bpy.context.scene.frame_set(f); foto(n + str(k))
