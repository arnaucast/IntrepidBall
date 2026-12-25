// Los archivos de Build/ cambian de nombre en cada versión: se guardan y no se vuelven a descargar.
// La página se pide siempre a la red, y solo sin conexión se usa la copia guardada.
const CACHE = "intrepidball";
const ACTUALES = [
  "Build/054480f711621b7178c33f140532f4bf.loader.js",
  "Build/bb9bd78606f8a71e8251ed5f84e7566d.framework.js",
  "Build/7494e7f91a6ca6b8cbc77ad229faec70.data",
  "Build/9fa9e1a7bbfc530cf44c81cfe0815d24.wasm"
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
