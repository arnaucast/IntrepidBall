"""Un trozo de bosque para ver los modelos con la cámara del juego y grabar vídeos."""
def quita(col):
    c = bpy.data.collections.get(col)
    if c: [bpy.data.objects.remove(o) for o in list(c.objects)]
def bosque(largo=40, desde=-6, ancho=3.7):
    quita('Bosque'); n = 90; m = int(n * largo / 24); v = []; f = []
    for j in range(m + 1):
        for i in range(n + 1): v.append((-12 + 24 * i / n, desde + largo * j / m, 0))
    for j in range(m):
        for i in range(n): a = j * (n + 1) + i; f.append((a, a + 1, a + n + 2, a + n + 1))
    d = malla(v, f); P, N = datos(d); b = ancho + .9 * (fb(P, .35, 3) - .5) * 2; h = ss(b - .5, b + .5, np.abs(P[:, 0]) + (fb(P, 2.5, 4) - .5) * .9); g = fb(P, .9, 1); q = fb(P, 6, 7)
    C = mez(tr(P, lin('8A5638')), tr(P, lin('C08A5C')), ss(.3, .7, g * .6 + q * .4)); C = mez(C, tr(P, lin('6E4228')), ss(.6, .75, fb(P, 1.7, 8)) * .6); C = mez(C, mez(tr(P, lin('35571F')), tr(P, lin('6C9433')), q), h); mueve(d, P + np.array([0, 0, 1]) * ((q - .5) * .06 + h * .12 + (g - .5) * .1 * h)[:, None]); pinta(d, C)
    m = bpy.data.materials.get('suelo') or bpy.data.materials.new('suelo'); m.use_nodes = True; t = m.node_tree; t.nodes.clear(); a = t.nodes.new('ShaderNodeAttribute'); a.attribute_name = 'Col'; e = t.nodes.new('ShaderNodeBsdfPrincipled'); e.inputs['Roughness'].default_value = .95; o = t.nodes.new('ShaderNodeOutputMaterial'); x = t.nodes.new('ShaderNodeTexCoord'); nn = t.nodes.new('ShaderNodeTexNoise'); nn.inputs['Scale'].default_value = 9; nn.inputs['Detail'].default_value = 6; t.links.new(x.outputs['Object'], nn.inputs['Vector']); mm = t.nodes.new('ShaderNodeMapRange'); mm.inputs[1].default_value = .3; mm.inputs[2].default_value = .7; mm.inputs[3].default_value = .62; mm.inputs[4].default_value = 1.2; t.links.new(nn.outputs[0], mm.inputs[0]); vm = t.nodes.new('ShaderNodeVectorMath'); vm.operation = 'SCALE'; t.links.new(a.outputs[0], vm.inputs[0]); t.links.new(mm.outputs[0], vm.inputs['Scale']); bu = t.nodes.new('ShaderNodeBump'); bu.inputs['Distance'].default_value = .05; bu.inputs['Strength'].default_value = .6; t.links.new(nn.outputs[0], bu.inputs['Height']); t.links.new(bu.outputs[0], e.inputs['Normal']); t.links.new(vm.outputs[0], e.inputs['Base Color']); t.links.new(e.outputs[0], o.inputs[0]); d.materials.append(m); pon(d, 'suelo', 'Bosque')
    r = random.Random(7); y = desde
    while y < desde + largo:
        for l in (-1, 1):
            for x, op in ((r.uniform(3.7, 4.4), ('arbusto', 'arbusto', 'arbusto_bayas', 'roca_a', 'roca_b', 'arbusto')), (r.uniform(5.2, 6.4), ('arbol', 'arbusto', 'arbusto_bayas', 'arbusto')), (r.uniform(7.6, 9.2), ('arbol', 'arbusto'))): planta(r.choice(op), l * x, y + r.uniform(-.6, .6), r.uniform(0, 360), r.uniform(.8, 1.25) if x < 6 else r.uniform(1., 1.5))
        y += 1.55
def planta(n, x, y, g=0, k=1.):
    b = bpy.data.objects[n]; o = bpy.data.objects.new('m_' + n, b.data); bpy.data.collections['Bosque'].objects.link(o); o.location = (x, y, 0); o.rotation_euler = (0, 0, math.radians(g)); o.scale = (k,) * 3; return o
def luces():
    sc = bpy.context.scene; w = sc.world or bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True; b = w.node_tree.nodes.get('Background'); b.inputs[0].default_value = (.45, .6, .85, 1); b.inputs[1].default_value = .55; o = bpy.data.objects.get('sol')
    if not o: L = bpy.data.lights.new('sol', 'SUN'); o = bpy.data.objects.new('sol', L); sc.collection.objects.link(o)
    o.data.energy = 4.2; o.data.color = (1, .88, .68); o.data.angle = .03; o.rotation_euler = (math.radians(38), math.radians(-28), 0)
def camara(alto=17, incl=77, fov=46):
    """La del juego: casi desde arriba. incl = grados hacia abajo."""
    sc = bpy.context.scene; o = bpy.data.objects.get('cam')
    if not o: o = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); sc.collection.objects.link(o)
    o.animation_data_clear(); o.data.sensor_fit = 'VERTICAL'; o.data.angle_y = math.radians(fov); o.rotation_euler = (math.radians(90 - incl), 0, 0); sc.camera = o; o['d'] = (0, -alto * math.cos(math.radians(incl)), alto * math.sin(math.radians(incl))); return o
def graba(ruta, a, b, video=True, w=432, h=768):
    sc = bpy.context.scene; sc.render.engine = 'BLENDER_EEVEE'; sc.eevee.taa_render_samples = 8; sc.view_settings.view_transform = 'Standard'; sc.render.resolution_x = w; sc.render.resolution_y = h; sc.render.resolution_percentage = 100; im = sc.render.image_settings; sc.render.filepath = ruta; sc.frame_start = a; sc.frame_end = b
    if video:
        im.media_type = 'VIDEO'; im.file_format = 'FFMPEG'; sc.render.ffmpeg.format = 'MPEG4'; sc.render.ffmpeg.codec = 'H264'; sc.render.ffmpeg.constant_rate_factor = 'MEDIUM'; bpy.ops.render.render(animation=True)
    else: im.media_type = 'IMAGE'; im.file_format = 'PNG'; sc.frame_set(a); bpy.ops.render.render(write_still=True)
def sigue(cam, ys, xs=0):
    d = cam['d']
    for i, y in enumerate(ys): cam.location = (xs + d[0], y + d[1], d[2]); cam.keyframe_insert('location', frame=i + 1)

def piedritas(largo, desde):
    r = random.Random(9)
    for i in range(int(largo * 2.2)): planta(r.choice(('roca_a', 'roca_b')), r.uniform(-3.4, 3.4), r.uniform(desde, desde + largo), r.uniform(0, 360), r.uniform(.06, .16))
