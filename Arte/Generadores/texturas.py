"""Texturas pequeñas del estilo A (bosque ancestral). Uso: python Arte/Generadores/texturas.py"""
import numpy as np, os
from PIL import Image, ImageDraw
D = os.path.join(os.path.dirname(__file__), '../../Assets/_Juego/Texturas/')
rng = np.random.default_rng(3)
def ruido(n, e, oct=4):
    s = np.zeros((n, n)); a = .5; y, x = np.mgrid[0:n, 0:n] / n
    for _ in range(oct):
        g = rng.random((e, e)); X, Y = x * e, y * e; i, j = X.astype(int), Y.astype(int); u, v = X - i, Y - j; u, v = u*u*(3-2*u), v*v*(3-2*v)
        s += a * ((g[j % e, i % e]*(1-u) + g[j % e, (i+1) % e]*u)*(1-v) + (g[(j+1) % e, i % e]*(1-u) + g[(j+1) % e, (i+1) % e]*u)*v); a *= .5; e *= 2
    return s * 1.06
def gris(n, k): Image.fromarray((np.clip(k, 0, 1) * 255).astype('uint8')).save(D + n + '.png', optimize=True)
gris('detalle', .62 + .675 * (ruido(512, 14) - .12))
n = 512; N = 5; y, x = np.mgrid[0:n, 0:n] / n; u = x + .02 * np.sin(y * 4 * np.pi); w = y + .02 * np.sin(x * 4 * np.pi); a = np.full((n, n), 9.); b = a.copy()
for j in range(N):
    for i in range(N):
        px, py = (i + rng.random()) / N, (j + rng.random()) / N; X = np.abs(u - px); Y = np.abs(w - py); X = np.minimum(X, np.abs(1 - X)); Y = np.minimum(Y, np.abs(1 - Y)); e = np.hypot(X, Y)
        b = np.where(e < a, a, np.minimum(b, e)); a = np.minimum(a, e)
k = np.clip(1 - (b - a) / .05, 0, 1); k = (k*k*(3-2*k)) ** 1.6 * (.25 + .75 * (.5 + .25*np.sin(x*4*np.pi + 1.7*np.sin(y*2*np.pi)) + .25*np.sin(y*4*np.pi + 1.3*np.sin(x*2*np.pi))))
gris('reflejos', k)
y, x = np.mgrid[0:128, 0:128]; r = np.hypot(x - 63.5, y - 63.5) / 63.5; gris('brillo', np.interp(r, [0, .18, .5, 1], [1, .5, .13, 0]))
y, x = np.mgrid[0:256, 0:128]; f = ruido(256, 9, 3)[40, :128]; gris('rayo', np.sin(x / 127 * np.pi) ** 2 * np.sin(y / 255 * np.pi) * (.4 + .6 * f))
gris('mancha', np.clip(1.15 - r * 1.15, 0, 1) ** .8)
def suave(im, n): return im.resize((n, n if im.width == im.height else n // 2), Image.LANCZOS)
im = Image.new('RGB', (1024, 1024)); y, x = np.mgrid[0:1024, 0:1024]; r = np.clip(np.hypot(x - 480, y - 450) / 512, 0, 1)
c = np.stack([np.interp(r, [0, .6, 1], q) for q in ((238, 232, 150), (112, 72, 28), (88, 58, 30))], -1); im = Image.fromarray(c.astype('uint8')); d = ImageDraw.Draw(im)
for X, Z, R in [(0,0,.2),(.5,.2,.15),(-.42,.38,.13),(-.3,-.5,.16),(.35,-.52,.12),(.72,-.2,.09),(-.75,-.1,.1),(.1,.72,.1)]:
    d.polygon([((X/2.1+.5)*1024 + np.cos(t)*R*488*(1+.16*np.sin(3*t+X*9)), (Z/2.1+.5)*1024 + np.sin(t)*R*450*(1+.16*np.sin(3*t+X*9))) for t in np.linspace(0, 6.28, 40)], fill='#fff4e2')
suave(im, 256).save(D + 'seta.png', optimize=True)
im = Image.new('RGB', (2048, 1024), '#f3ead2'); d = ImageDraw.Draw(im)
for k in range(4): d.line([(i, 512 + np.sin(i/2048*4*np.pi + k*np.pi/2) * 312) for i in range(-8, 2057, 4)], fill='#e2a63a', width=52, joint='curve')
for i in range(8): d.ellipse([i*256+76, 460, i*256+180, 564], fill='#e2a63a')
suave(im, 512).save(D + 'bola.png', optimize=True)
