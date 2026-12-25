"""Prueba de música más adulta: ruinas en un bosque antiguo. Todo sintetizado, sin derechos de terceros.
Dos capas en la misma tonalidad y tempo: 'calma' para explorar y 'tension' para las trampas. Uso: python Arte/Generadores/musica_adulta.py"""
import numpy as np, wave, os
R = 32000; DEST = os.path.join(os.path.dirname(__file__), '../Mapa/'); rng = np.random.default_rng(11)
P = 60 / 66; N = int(12 * 4 * P * R); T = lambda s: np.arange(int(s * R)) / R; nota = lambda m: 440 * 2 ** ((m - 69) / 12)
def banda(x, a, b):
    f = np.fft.rfft(x); h = np.fft.rfftfreq(len(x), 1 / R); return np.fft.irfft(f / (1 + (a / np.maximum(h, 1)) ** 4) / (1 + (h / b) ** 4), len(x))
def en(b, x, t, g, pan=0.):
    i = (int(t * R) + np.arange(len(x))) % N; a = (pan + 1) * np.pi / 4; np.add.at(b[:, 0], i, x * g * np.cos(a)); np.add.at(b[:, 1], i, x * g * np.sin(a))
def arco(m, d, brillo=700):          # cuerda grave frotada: varias voces algo desafinadas, entrada lenta
    t = T(d + 2.5); f = nota(m); x = 0
    for q in (.9965, 1.0008, 1.0041):
        fase = 2 * np.pi * np.cumsum(f * q * (1 + .0022 * np.sin(2 * np.pi * rng.uniform(3.5, 4.6) * t + q * 90))) / R
        x = x + sum(np.sin(k * fase + k * q) / k ** 1.25 for k in range(1, 9))
    x = banda(x + .5 * banda(rng.standard_normal(len(t)), f * 2, f * 7), 35, brillo)
    return x / np.abs(x).max() * np.minimum(t / 1.8, 1) ** 1.5 * np.clip((d + 2.5 - t) / 2.5, 0, 1) ** 1.3
def soplo(m, d):                     # flauta grave con mucho aire
    t = T(d + .9); f = nota(m) * (1 - .018 * np.exp(-t * 9)) * (1 + .006 * np.sin(2 * np.pi * 4.3 * t) * np.clip(t - .5, 0, 1)); a = 2 * np.pi * np.cumsum(f) / R
    aire = banda(rng.standard_normal(len(t)), nota(m) * .9, nota(m) * 2.2); aire /= np.abs(aire).max()
    return (np.sin(a) + .16 * np.sin(2 * a) + .06 * np.sin(3 * a) + .55 * aire) * np.minimum(t / .22, 1) * np.clip((d + .9 - t) / .9, 0, 1)
def tambor(f=52, d=1.6): t = T(d); return np.sin(2 * np.pi * np.cumsum(f * (1 + .7 * np.exp(-t * 26))) / R) * np.exp(-t * 3.8) + .25 * banda(rng.standard_normal(len(t)), 60, 420) * np.exp(-t * 20)
def tronco(m): t = T(.5); f = nota(m); return np.sin(2 * np.pi * f * t) * np.exp(-t * 17) + .4 * np.sin(2 * np.pi * f * 2.71 * t) * np.exp(-t * 34) + .15 * banda(rng.standard_normal(len(t)), 500, 2500) * np.exp(-t * 70)
def piedra(): t = T(.35); return banda(rng.standard_normal(len(t)), 900, 3800) * np.exp(-t * 26)
def sala(b, largo=3.4):              # ruina grande: eco largo y oscuro, dando la vuelta para que el bucle no corte
    n = int(largo * R); t = np.arange(n) / R; o = np.zeros_like(b)
    for c in (0, 1):
        h = np.zeros(N); r = banda(rng.standard_normal(n), 90, 2300) * np.exp(-t * 6.9 / largo) * np.minimum(t / .03, 1); h[:n] = r / np.sqrt((r ** 2).sum())
        o[:, c] = np.fft.irfft(np.fft.rfft(b[:, c]) * np.fft.rfft(h), N)
    return o
def base(k):
    b = np.zeros((N, 2)); C = 4 * P  # re menor con segunda menor: grave, antiguo, sin final feliz
    for c, a in enumerate([(38, 45, 53), (38, 45, 53), (34, 46, 53), (36, 43, 51)] * 3):
        if c % 2 == 0: en(b, arco(26, 2 * C, 260), c * C, .2)
        for i, m in enumerate(a): en(b, arco(m, C, 620 if k else 480), c * C, (.12, .085, .06)[i], (-.5, .1, .55)[i])
    return b, C
def guarda(n, b, mojado):
    x = b + sala(b) * mojado; x = np.tanh(x / np.abs(x).max() * 1.5) * .72; x = x[:, 0] * .5 + x[:, 1] * .5
    f = np.fft.rfft(x)[:int(24000 * N / R) // 2 + 1]; m = int(24000 * N / R); x = np.fft.irfft(f, m) * m / N; x *= .8 / np.abs(x).max()
    with wave.open(DEST + n + '.wav', 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(24000); w.writeframes((x * 32767).astype('<i2').tobytes())
    print(n, round(m / 24000, 1), 's  rms', round(float(np.sqrt((x ** 2).mean())), 3), ' unión', round(float(abs(x[0] - x[-1])), 4), ' salto máx', round(float(np.abs(np.diff(x)).max()), 3))
b, C = base(0)
for c, k, d, m in [(1,0,3,62),(1,3,1,60),(2,0,3.5,58),(5,0,2,57),(5,2,1,58),(5,3,1,62),(6,0,4,65),(7,1,3,63),(9,0,3,62),(9,3,1,58),(10,0,4,57)]: en(b, soplo(m, d * P), c * C + k * P, .085, .25)
for c in range(12):
    if c % 2 == 0: en(b, tambor(), c * C, .3)
    if c % 4 == 3: en(b, tronco(50), c * C + 2.5 * P, .1, -.6); en(b, tronco(45), c * C + 3 * P, .12, -.5)
guarda('musica-calma', b, .75)
b, C = base(1)
for c in range(12):
    for k, g in ((0, .5), (1.5, .22), (2, .38), (3.5, .2)): en(b, tambor(56 if k else 48, 1.1), c * C + k * P, g)
    for i in range(8):
        if (i * 3 + c) % 8 not in (0, 5): en(b, tronco((50, 45, 53, 45)[i % 4]), c * C + i * P / 2, .1 + .05 * (i % 4 == 2), -.6 + .17 * i)
    en(b, piedra(), c * C + 1 * P, .16, .5); en(b, piedra(), c * C + 3 * P, .2, -.4)
    if c % 4 == 3: en(b, soplo(51, 3 * P), c * C, .1, .3); en(b, soplo(50, 1 * P), c * C + 3 * P, .1, .3)
guarda('musica-tension', b, .5)
