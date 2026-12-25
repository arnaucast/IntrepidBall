"""Crea los sonidos del bosque (la música la hace musica_adulta.py). Todo es sintetizado: no hay derechos de terceros.
Uso: python Arte/Generadores/sonidos.py"""
import numpy as np, wave, os
R = 32000
DEST = os.path.join(os.path.dirname(__file__), '../../Assets/_Juego/Sonidos/')
rng = np.random.default_rng(5)
T = lambda s: np.arange(int(s * R)) / R
def guarda(n, x, pico=.8):
    x = np.asarray(x); x = x / np.abs(x).max() * pico
    e = min(len(x) // 20, 200)
    if n != 'arroyo' and not n.startswith(('amb_', 'rodar_')):
        r = np.linspace(0, 1, e); r = r if x.ndim == 1 else r[:, None]
        x[:e] *= r; x[-e:] *= r[::-1]
    with wave.open(DEST + n + '.wav', 'wb') as w:
        w.setnchannels(1 if x.ndim == 1 else 2); w.setsampwidth(2); w.setframerate(R)
        w.writeframes((x * 32767).astype('<i2').tobytes())
def banda(x, a, b, suave=.3):
    f = np.fft.rfft(x); h = np.fft.rfftfreq(len(x), 1 / R)
    g = 1 / (1 + (a / np.maximum(h, 1)) ** (2 / suave)) / (1 + (h / b) ** (2 / suave)); return np.fft.irfft(f * g, len(x))
def barrido(f): return np.sin(2 * np.pi * np.cumsum(f) / R)
def en(b, x, t, g=1., pan=0.):
    """Mezcla con vuelta: lo que se sale por el final entra por el principio y el bucle no corta."""
    i = (int(t * R) + np.arange(len(x))) % len(b)
    a = (pan + 1) * np.pi / 4
    b[i, 0] += x * g * np.cos(a); b[i, 1] += x * g * np.sin(a)
nota = lambda m: 440 * 2 ** ((m - 69) / 12)
# ---------- ambiente
def bucle(x, c): n = int(c * R); r = np.linspace(0, 1, n); y = x[:-n].copy(); y[:n] = y[:n] * np.sqrt(r) + x[-n:] * np.sqrt(1 - r); return y
n = rng.standard_normal(13 * R); agua = banda(n, 350, 1500) + .5 * banda(rng.standard_normal(13 * R), 1800, 5000) * (1 + .4 * np.sin(T(13) * 2.1))
for _ in range(260):
    f = rng.uniform(450, 1300); t = T(rng.uniform(.03, .08)); i = rng.integers(0, 12 * R)
    agua[i:i + len(t)] += barrido(f * (1 + 6 * t)) * np.sin(np.pi * t / t[-1]) * agua.std() * rng.uniform(.6, 2)
guarda('arroyo', bucle(agua, 1), .5)
# ---------- pájaros
def trino(ss):
    o = []
    for f0, f1, d, h, g in ss:
        t = T(d); u = t / d; f = f0 + (f1 - f0) * u + g * np.sin(2 * np.pi * 28 * t)
        o += [(barrido(f) + .18 * barrido(2 * f)) * np.sin(np.pi * u) ** .7, np.zeros(int(h * R))]
    x = np.concatenate(o + [np.zeros(int(.35 * R))])
    for d, g in ((.09, .25), (.19, .14)): x[int(d * R):] += x[:-int(d * R)] * g
    return x
guarda('pajaro1', trino([(3200,4300,.09,.05,0),(4300,3400,.11,.06,0),(3600,4800,.08,.04,0),(4700,3500,.17,0,0)]), .55)
guarda('pajaro2', trino([(2600 + 40*i, 3300 + 40*i, .055, .035, 0) for i in range(9)] + [(3900,2900,.2,0,0)]), .5)
guarda('pajaro3', trino([(2100,2050,.28,.09,0),(1650,1620,.42,0,0)]), .5)           # cuco
guarda('pajaro4', trino([(3900,3700,.35,.08,350),(4300,4100,.3,0,420)]), .45)
x = np.concatenate([banda(rng.standard_normal(int(.075 * R)), 300, 2600) * np.hanning(int(.075 * R)) * (1 - i / 11) for i in range(9)]); guarda('aleteo', x, .6)
# ---------- rana y juego
t = T(.42); g = (np.sin(2 * np.pi * 34 * t) > -.2) * np.sin(np.pi * t / .42) ** .5
guarda('rana', banda(barrido(np.linspace(330, 250, len(t))) * g + .5 * barrido(np.linspace(900, 700, len(t))) * g, 150, 1800), .6)

def ruido(s): return rng.standard_normal(int(s * R))
def cuerpo(f, d, cae, caida=0): t = T(d); return barrido(f * (1 + caida * np.exp(-t * 30))) * np.exp(-t * cae)
def sala(x, largo, mojado, brillo=2200, cola=None):
    """Eco de sitio grande y oscuro."""
    n = int(largo * R); t = np.arange(n) / R; h = banda(rng.standard_normal(n), 90, brillo) * np.exp(-t * 6.5 / largo); h /= np.sqrt((h ** 2).sum())
    m = len(x) + int((cola or largo) * R); N = m + n; e = np.fft.irfft(np.fft.rfft(x, N) * np.fft.rfft(h, N), N)[:m]
    y = e * mojado; y[:len(x)] += x; return y
def junta(d, *cs):
    b = np.zeros(int(d * R))
    for x, t0, g in cs: i = int(t0 * R); x = x[:len(b) - i]; b[i:i + len(x)] += x * g
    return b
# ---------- la bola y el bosque
t = T(.16); guarda('salto', banda(ruido(.16), 150, 900) * np.exp(-t * 30) + .8 * cuerpo(120, .16, 26, .5), .5)
guarda('seta', junta(.6, (cuerpo(68, .5, 9, 1.2), 0, 1), (banda(ruido(.4), 200, 900) * np.exp(-T(.4) * 14), .01, .5), (banda(ruido(.5), 500, 1800) * np.sin(np.pi * T(.5) / .5) ** 2, .06, .16)), .75)
guarda('aplastar', junta(.35, (banda(ruido(.12), 200, 1500) * np.exp(-T(.12) * 45), 0, 1), (banda(ruido(.08), 700, 2600) * np.exp(-T(.08) * 60), .05, .5), (cuerpo(85, .25, 18, .8), 0, .9)), .65)
def cuenco(f, d, cae): t = T(d); return sum(np.sin(2 * np.pi * f * k * t + k) * np.exp(-t * cae * (1 + .5 * k)) * g for k, g in ((1, 1), (2.76, .35), (5.4, .12))) * np.minimum(t / .006, 1)
guarda('luz', sala(cuenco(587, .7, 6) + .3 * np.pad(cuenco(880, .6, 8), (int(.1 * R), 0))[:int(.7 * R)], 1.2, .5, cola=.6), .4)
x = junta(1.1, (banda(ruido(1.1), 150, 1600) * np.exp(-T(1.1) * 6), 0, .5), (cuerpo(60, .6, 7, 1), 0, .9))
for _ in range(12):
    q = T(.09); i = rng.integers(int(.12 * R), int(.95 * R)); x[i:i + len(q)] += barrido(rng.uniform(180, 480) * (1 + 5 * q)) * np.sin(np.pi * q / q[-1]) * .16
guarda('agua', x, .75)
guarda('golpe', junta(.45, (cuerpo(62, .4, 11, 1.4), 0, 1), (banda(ruido(.2), 120, 1100) * np.exp(-T(.2) * 28), 0, .5)), .8)
guarda('control', cuenco(294, .8, 5), .4)
guarda('secreto', sala(junta(2.2, (cuenco(147, 2, 2), 0, .8), (cuenco(220, 1.8, 2.4), .35, .5), (cuenco(311, 1.5, 3), .7, .4)), 2.6, .8, cola=1.2), .65)
guarda('meta', sala(junta(4.2, (cuenco(73.4, 4, 1), 0, 1), (cuenco(110, 3.6, 1.2), .5, .7), (cuenco(146.8, 3.2, 1.3), 1.1, .6), (cuenco(220, 2.6, 1.6), 1.8, .45), (cuenco(293.7, 2, 1.8), 2.4, .3)), 3.6, 1, cola=1.6), .8)
# ---------- lo que despierta la luz
x = np.zeros(int(1.2 * R))
for _ in range(38):
    d = rng.uniform(.03, .2); q = T(d); i = int(rng.exponential(.12) * R); f = rng.uniform(1500, 5200)
    if i + len(q) < len(x): x[i:i + len(q)] += np.sin(2 * np.pi * f * q) * np.exp(-q * rng.uniform(25, 70)) * rng.uniform(.1, .5)
guarda('cristal', sala(x + junta(1.2, (cuerpo(90, .4, 12, 1), 0, .7)), 1.4, .4, 5000, .6), .7)
t = T(2.6); roce = banda(ruido(2.6), 45, 420) * (1 + .7 * np.sin(2 * np.pi * 13 * t + 3 * np.sin(5 * t))) * np.clip(t / .3, 0, 1) * np.clip((2.3 - t) / .5, 0, 1)
guarda('puerta', junta(3, (roce / roce.std() * .3, 0, 1), (cuerpo(46, .7, 7, 1), 2.1, 1.2), (cuerpo(80, .25, 20, 1), 0, .8)), .85)
t = T(.4); guarda('espino', banda(ruido(.4), 300, 2400) * np.exp(-t * 22) + .6 * cuerpo(75, .4, 14, 1) + .3 * banda(ruido(.4), 1500, 5000) * (np.sin(2 * np.pi * 70 * t) > .6) * np.exp(-t * 12), .6)
guarda('runa', sala(cuenco(196, 1.6, 2.6) + .5 * cuenco(293.7, 1.6, 3), 2, .7, cola=.8), .6)
t = T(6); v = barrido(48 + 16 * np.sin(np.pi * t / 6) ** 2 + 2 * np.sin(2 * np.pi * .7 * t)); guarda('leviatan', sala((v + .4 * np.sin(3 * np.cumsum(np.full(len(t), 52)) / R * 2 * np.pi) * np.sin(np.pi * t / 6) ** 3 + .25 * banda(ruido(6), 40, 160) / .05 * .2) * np.sin(np.pi * t / 6) ** 1.5, 3, .8, 900, 1.5), .8)
# ---------- rodar y caer según el suelo
def granos(d, n, a, b, corto, largo, fuerza=(.2, 1)):
    x = np.zeros(int((d + .3) * R))
    for _ in range(n):
        q = T(rng.uniform(corto, largo)); i = rng.integers(0, int(d * R)); x[i:i + len(q)] += rng.standard_normal(len(q)) * np.exp(-q * 4 / q[-1]) * rng.uniform(*fuerza)
    return banda(x, a, b)
L = 3.4
guarda('rodar_tierra', bucle(granos(L, 900, 120, 900, .01, .04) + .5 * banda(ruido(L + .3), 60, 260), .4), .5)
guarda('rodar_piedra', bucle(granos(L, 420, 700, 3200, .004, .014) + .8 * banda(ruido(L + .3), 180, 700) * .5, .4), .45)
x = granos(L, 260, 150, 1100, .01, .03); n = len(x); hue = np.zeros(n)
for k in range(9):
    q = T(.25); i = int((k * .4 + .03) * R)
    if i + len(q) < n: hue[i:i + len(q)] += np.sin(2 * np.pi * 142 * q) * np.exp(-q * 22)
guarda('rodar_madera', bucle(x / x.std() * .12 + hue * .5 + .1 * banda(ruido(n / R), 90, 330)[:n] / .1 * .1, .4), .5)
x = .5 * banda(ruido(L + .3), 300, 1700)
for _ in range(80):
    q = T(rng.uniform(.03, .09)); i = rng.integers(0, int(L * R)); x[i:i + len(q)] += barrido(rng.uniform(260, 800) * (1 + 5 * q)) * np.sin(np.pi * q / q[-1]) * rng.uniform(.1, .5)
guarda('rodar_agua', bucle(x, .4), .5)
guarda('caer_tierra', junta(.3, (cuerpo(70, .3, 18, 1), 0, 1), (banda(ruido(.15), 150, 1000) * np.exp(-T(.15) * 35), 0, .7)), .7)
guarda('caer_piedra', junta(.35, (cuerpo(190, .2, 40, .6), 0, .6), (cuerpo(74, .3, 20, .8), 0, .9), (banda(ruido(.12), 900, 3800) * np.exp(-T(.12) * 60), 0, .8)), .7)
guarda('caer_madera', junta(.45, (cuerpo(128, .4, 14, .3), 0, 1), (cuerpo(347, .25, 26, .2), 0, .4), (banda(ruido(.08), 400, 2000) * np.exp(-T(.08) * 60), 0, .5)), .7)
guarda('caer_agua', junta(.6, (banda(ruido(.6), 300, 2600) * np.exp(-T(.6) * 9), 0, 1), (cuerpo(95, .3, 14, 1), 0, .5)), .65)
# ---------- cada lugar respira distinto
def soplido(d, a, b, ritmo): t = T(d); return banda(ruido(d), a, b) * (.55 + .45 * np.sin(2 * np.pi * t * ritmo / d + rng.uniform(0, 6)) ** 2)
D = 13
x = soplido(D, 250, 1100, 2) + .35 * soplido(D, 1500, 4500, 3)
t = T(D); grillo = np.sin(2 * np.pi * 3900 * t) * (np.sin(2 * np.pi * 23 * t) > .2) * (np.sin(2 * np.pi * .43 * t) > .55); guarda('amb_bosque', bucle(x / x.std() * .1 + .012 * banda(grillo, 3000, 5000), 1), .4)
x = soplido(D, 60, 380, 2); guarda('amb_rio', bucle(x + .3 * soplido(D, 700, 1800, 5), 1), .45)
def gota(): q = T(.12); return barrido(rng.uniform(900, 1700) * (1 + 3 * q)) * np.exp(-q * 45)
x = np.zeros(D * R)
for k in range(15): i = rng.integers(0, int(12 * R)); g = gota(); x[i:i + len(g)] += g * rng.uniform(.15, .6)
x = sala(x, 3, 1.2, 3500)[:D * R]; z = soplido(D, 40, 170, 2); guarda('amb_cueva', bucle(x / np.abs(x).max() * .5 + z / z.std() * .07, 1), .5)
x = soplido(D, 45, 220, 3); x = x / x.std() * .1
for k in range(13):   # madera que cruje
    d = rng.uniform(.3, 1.1); q = T(d); f = rng.uniform(5, 16) * (1 + .8 * np.sin(np.pi * q / d)); tren = (np.cumsum(f) / R % 1 < .06) * rng.standard_normal(len(q)); i = rng.integers(0, int((12 - d) * R))
    g = banda(tren, rng.uniform(180, 420), rng.uniform(900, 2200)) * np.sin(np.pi * q / d); x[i:i + len(q)] += g / np.abs(g).max() * rng.uniform(.1, .35)
guarda('amb_zarzal', bucle(sala(x, 1.6, .4, 1500)[:D * R], 1), .5)
x = sum(np.sin(2 * np.pi * f * T(D) + 2 * np.sin(2 * np.pi * r * T(D) / 12)) * (.6 + .4 * np.sin(2 * np.pi * r * T(D) / 12)) for f, r in ((73.5, 1), (110.25, 2), (147, 3))) * .1 + .05 * soplido(D, 200, 900, 2)
guarda('amb_santuario', bucle(x, 1), .35)
# ---------- las copas: hoja, zarza, ciervo y árboles que caen
t = T(.55); guarda('planear', banda(ruido(.55), 250, 2600) * np.sin(np.pi * np.clip(t / .55, 0, 1)) ** 1.3 * (1 + .5 * np.sin(2 * np.pi * 19 * t)) + .25 * cuerpo(150, .55, 14, .5), .5)
t = T(.5); guarda('rasgar', banda(ruido(.5), 900, 6000) * (np.sin(2 * np.pi * (60 - 50 * t) * t) > .1) * np.exp(-t * 7) + .4 * cuerpo(95, .5, 14, 1), .65)
t = T(1.7); q = t / 1.7; f = 150 + 95 * np.sin(np.pi * np.clip(q * 1.25, 0, 1)) + 5 * np.sin(2 * np.pi * 6 * t); a = 2 * np.pi * np.cumsum(f) / R
brama = sum(np.sin(k * a + k) / k ** .9 for k in range(1, 12)); brama = banda(brama, 260, 900) + .5 * banda(brama, 1000, 1700) + .35 * banda(ruido(1.7), 300, 1500) * np.abs(np.sin(a / 2))
guarda('ciervo', sala(brama * np.clip(t / .12, 0, 1) * np.clip((1.7 - t) / .7, 0, 1) ** 1.4, 2.4, .7, 2600, 1.2), .7)
x = np.zeros(int(2.6 * R))
for k in range(26):  # crujidos que se aceleran y golpe final
    i = int(1.5 * R * (1 - (1 - k / 26) ** 1.8)); g = banda(ruido(.06), 500, 3500) * np.exp(-T(.06) * 70) * rng.uniform(.3, 1); x[i:i + len(g)] += g
guarda('derrumbe', sala(x + junta(2.6, (cuerpo(48, 1, 5, 1.6), 1.5, 1.6), (banda(ruido(.9), 120, 1600) * np.exp(-T(.9) * 6), 1.48, .9)), 2, .5, 1800, .8), .85)
x = soplido(D, 180, 900, 4); x = x / x.std() * .1 + .05 * soplido(D, 900, 3200, 5) / .1 * .1
hoj = granos(D, 700, 1800, 6500, .01, .05)[:D * R]; guarda('amb_copas', bucle(x + hoj / hoj.std() * .02 * (.4 + .6 * np.sin(2 * np.pi * 3 * T(D) / D) ** 2), 1), .45)
