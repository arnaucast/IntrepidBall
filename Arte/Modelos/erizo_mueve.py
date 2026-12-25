"""Esqueleto pequeño del erizo (cuerpo, cabeza y cuatro pies) y su movimiento: anda, avisa, se enrosca, rueda y se marea."""
HE = {'cuerpo': (None, (0, 0, .1)), 'cabeza': ('cuerpo', (0, .26, .38)), 'pdi': (None, (-.3, .3, .16)), 'pdd': (None, (.3, .3, .16)), 'pti': (None, (-.3, -.32, .16)), 'ptd': (None, (.3, -.32, .16))}
def esqueleto_erizo(L, n):
    ar = bpy.data.armatures.new(n); A = pon(ar, n, 'Hechos'); bpy.context.view_layer.update()
    with bpy.context.temp_override(**ctx()):
        [k.select_set(False) for k in list(bpy.context.view_layer.objects) if k]; A.select_set(True); bpy.context.view_layer.objects.active = A; bpy.ops.object.mode_set(mode='EDIT')
        for h, (pa, p) in HE.items():
            b = ar.edit_bones.new(h); b.head = p; b.tail = V(p) + V((0, .1, 0)); b.roll = 0
            if pa: b.parent = ar.edit_bones[pa]
        bpy.ops.object.mode_set(mode='OBJECT')
    P, _ = datos(L.data); w = {h: np.zeros(len(P)) for h in HE}; pie = np.zeros(len(P))
    for h in ('pdi', 'pdd', 'pti', 'ptd'): o = np.array(HE[h][1]); q = ss(.2, .13, P[:, 2]) * ss(.26, .17, np.hypot(P[:, 0] - o[0], P[:, 1] - o[1])); w[h] = q; pie = np.maximum(pie, q)
    c = ss(.26, .44, P[:, 1] - .3 * np.maximum(0, P[:, 2] - .6)) * (1 - pie); w['cabeza'] = c; w['cuerpo'] = np.clip(1 - pie - c, 0, 1)
    for h, x in w.items():
        g = L.vertex_groups.new(name=h)
        for k in np.nonzero(x > .01)[0]: g.add([int(k)], float(x[k]), 'REPLACE')
    m = L.modifiers.new('e', 'ARMATURE'); m.object = A; L.parent = A
    for b in A.pose.bones: b.rotation_mode = 'XYZ'
    return A
def guion_erizo(t):
    """(velocidad, fase, 0-1 dentro de la fase)"""
    for a, b, f in ((0, 3, 'anda'), (3, 3.8, 'avisa'), (3.8, 4.1, 'enrosca'), (4.1, 6.1, 'rueda'), (6.1, 6.5, 'abre'), (6.5, 8.8, 'mareo'), (8.8, 10, 'sacude')):
        if t < b: u = (t - a) / (b - a); return ({'anda': 1.5, 'rueda': 9 * min(1, u * 5) * (1 - .75 * u ** 3)}.get(f, 0), f, u)
    return 0, 'anda', 0
def pose_erizo(f, u, t, paso):
    r = {h: [0, 0, 0] for h in HE}; z = {h: [0, 0, 0] for h in HE}; e = [1, 1, 1]; D = math.radians; s = math.sin; bola = False
    if f == 'anda':
        c = paso * tau
        for h, d in (('pdi', 0), ('ptd', 0), ('pdd', .5), ('pti', .5)): k = (paso + d) % 1; y = lerp(.11, -.11, k / .5) if k < .5 else lerp(-.11, .11, suave((k - .5) * 2)); z[h] = [0, y, .09 * max(0, -s(k * tau))]; r[h] = [D(28) * max(0, -s(k * tau)), 0, 0]
        r['cuerpo'] = [D(2.5) * s(2 * c), D(7) * s(c), D(6) * s(c + .5)]; z['cuerpo'] = [.03 * s(c), 0, .03 * abs(s(c))]; r['cabeza'] = [D(5) * s(2 * c + 1), 0, -D(9) * s(c + .3)]; e = [1 - .025 * abs(s(c)), 1, 1 + .04 * abs(s(c))]
    elif f == 'avisa':
        k = suave(u * 3); z['cuerpo'] = [.018 * s(t * 70) * k, -.1 * k, -.03 * k]; e = [1 + .1 * k, 1 - .1 * k, 1 - .14 * k]; r['cabeza'] = [-D(20) * k, 0, 0]
    elif f == 'enrosca': k = suave(u); z['cuerpo'] = [0, 0, .28 * s(math.pi * u * .6)]; r['cuerpo'] = [-D(70) * k, 0, 0]; r['cabeza'] = [-D(75) * k, 0, 0]; e = [1 - .08 * k, 1 - .2 * k, 1 + .05 * k]
    elif f == 'rueda': bola = True
    elif f == 'abre': k = 1 + .28 * math.exp(-u * 4) * math.cos(u * 14); e = [1 / k ** .5, 1 / k ** .5, k]; z['cuerpo'] = [0, 0, .22 * max(0, s(math.pi * u))]
    elif f == 'mareo': k = 1 - .5 * u; c = t * 5; r['cuerpo'] = [D(6) * math.cos(c) * k, D(10) * s(c) * k, D(5) * s(c * .5)]; r['cabeza'] = [D(12) * math.cos(c - .8) * k, D(14) * s(c - .8) * k, D(20) * s(c - .8) * k]; z['cuerpo'] = [.04 * s(c) * k, 0, 0]
    else: k = s(math.pi * u); r['cuerpo'] = [0, D(9) * s(t * 40) * k, 0]; r['cabeza'] = [0, D(18) * s(t * 40 - 1) * k, 0]
    return r, z, e, bola
def anima_erizos(lista, fps=30, dur=10):
    """lista: (esqueleto, malla, bola, escala, x)"""
    sc = bpy.context.scene; sc.render.fps = fps; sc.frame_start = 1; sc.frame_end = fps * dur; suelo = bpy.data.objects['marcas']; suelo.animation_data_clear(); y = 0; paso = [0] * len(lista)
    for A, L, B, k, x in lista: A.scale = (k,) * 3; A.location = (x, 0, 0); B.rotation_mode = 'XYZ'; [o.animation_data_clear() for o in (A, L, B)]
    for i in range(fps * dur):
        t = i / fps; v, f, u = guion_erizo(t); y += v / fps; suelo.location = (0, -y, 0); suelo.keyframe_insert('location', frame=i + 1)
        for j, (A, L, B, k, x) in enumerate(lista):
            paso[j] += v / fps / (.44 * k) if f == 'anda' else 0; r, z, e, bola = pose_erizo(f, u, t, paso[j])
            for h in HE: b = A.pose.bones[h]; b.rotation_euler = r[h]; b.location = z[h]; b.keyframe_insert('rotation_euler', frame=i + 1); b.keyframe_insert('location', frame=i + 1)
            b = A.pose.bones['cuerpo']; b.scale = e; b.keyframe_insert('scale', frame=i + 1)
            sq = 1 + .1 * math.sin(t * 24) if bola else 1; B.scale = (k / sq ** .5, k / sq ** .5, k * sq); bote = abs(math.sin(u * 9)) * .3 * (1 - u) if bola else 0; B.location = (x, 0, (.62 + bote) * k); B.rotation_euler = (-(y - Y0[0]) / (.62 * k) if bola else 0, 0, 0)
            if not bola: Y0[0] = y
            for q in ('location', 'rotation_euler', 'scale'): B.keyframe_insert(q, frame=i + 1)
            for o, oc in ((L, bola), (B, not bola)):
                o.hide_viewport = o.hide_render = oc; o.keyframe_insert('hide_viewport', frame=i + 1); o.keyframe_insert('hide_render', frame=i + 1)
Y0 = [0]
