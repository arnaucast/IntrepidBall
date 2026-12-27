// Los archivos de Build/ cambian de nombre en cada versión: se guardan y no se vuelven a descargar.
// La página se pide siempre a la red, y solo sin conexión se usa la copia guardada.
const CACHE = "intrepidball-prueba";
const ACTUALES = [
  "Build/7e7806ccdaf295fb5dcafb4ae65af243.loader.js",
  "Build/4ed34291e6214403200a84f281a75b41.framework.js",
  "Build/7d98c93b7c915ee455262a490b203bd7.bin",
  "Build/abre.js",
  "Build/3bc9c1d2150343f0eb2f2672538f8bb5.wasm"
];

self.addEventListener("install", () => self.skipWaiting());

self.addEventListener("activate", (e) => {
  e.waitUntil((async () => {
    const cache = await caches.open(CACHE);
    for (const r of await cache.keys())
      if (r.url.includes("/Build/") && !ACTUALES.some((a) => r.url.endsWith(a))) await cache.delete(r);
    await self.clients.claim();
  })());
});

self.addEventListener("fetch", (e) => {
  if (e.request.method !== "GET" || new URL(e.request.url).origin !== location.origin) return;
  e.respondWith((async () => {
    const cache = await caches.open(CACHE);
    const guardada = await cache.match(e.request);
    if (guardada && e.request.url.includes("/Build/")) return guardada;
    try {
      const r = await fetch(e.request);
      if (r.ok) e.waitUntil(cache.put(e.request, r.clone()));
      return r;
    } catch (error) {
      if (guardada) return guardada;
      throw error;
    }
  })());
});
