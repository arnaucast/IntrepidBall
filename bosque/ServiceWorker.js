// Los archivos de Build/ cambian de nombre en cada versión: se guardan y no se vuelven a descargar.
// La página se pide siempre a la red, y solo sin conexión se usa la copia guardada.
const CACHE = "intrepidball-bosque";
const ACTUALES = [
  "Build/3a7a62f6817358dbed25e97770f7b2ea.loader.js",
  "Build/a53e531dec390858cb010709e141096b.framework.js",
  "Build/b35369c868878df3c58ce0ab7f622915.bin",
  "Build/abre.js",
  "Build/8a6f46966ba649bfc732e0ae03f729f8.wasm"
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
    const pagina = e.request.mode === "navigate", clave = pagina ? location.origin + new URL(e.request.url).pathname : e.request;
    const guardada = await cache.match(clave);
    if (guardada && e.request.url.includes("/Build/")) return guardada;
    try {
      const r = await (pagina ? fetch(e.request.url, { cache: "no-store" }) : fetch(e.request)); // la página, nunca de la memoria del navegador
      if (r.ok) e.waitUntil(cache.put(clave, r.clone()));
      return r;
    } catch (error) {
      if (guardada) return guardada;
      throw error;
    }
  })());
});
