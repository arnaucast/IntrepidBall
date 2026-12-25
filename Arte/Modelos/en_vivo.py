"""Blender en directo: ejecuta en esta ventana, uno a uno, los .py que lleguen a Herramientas/salida/cola.
Uso: blender --python Arte/Modelos/en_vivo.py"""
import bpy, os, glob, traceback, io, contextlib
RAIZ = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')); COLA = os.path.join(RAIZ, 'Herramientas', 'salida', 'cola')
ESPACIO = {'__name__': 'vivo', 'RAIZ': RAIZ}
HECHOS = set(glob.glob(os.path.join(COLA, '*.py')))
def mira():
    for f in sorted(glob.glob(os.path.join(COLA, '*.py'))):
        if f in HECHOS: continue
        HECHOS.add(f); txt = open(f, encoding='utf-8').read(); s = io.StringIO()
        try:
            with contextlib.redirect_stdout(s): exec(compile(txt, os.path.basename(f), 'exec'), ESPACIO)
            r = 'BIEN\n'
        except Exception: r = 'FALLO\n' + traceback.format_exc()
        with open(f[:-3] + '.tmp', 'w', encoding='utf-8') as g: g.write(s.getvalue() + r)
        os.replace(f[:-3] + '.tmp', f[:-3] + '.log')
        break
    return .25
bpy.app.timers.register(mira, first_interval=1, persistent=True)
