// Los archivos de Build/ cambian de nombre en cada versión: se guardan y no se vuelven a descargar.
// La página se pide siempre a la red, y solo sin conexión se usa la copia guardada.
const CACHE = "intrepidball-bosque";
const ACTUALES = [
  "Build/1fb6e29e98dcb29570ad612278030030.loader.js",
  "Build/a53e531dec390858cb010709e141096b.framework.js",
  "Build/3683b94dd93257784d81091ed2c95c6c.bin",
  "Build/abre.js",
  "Build/ada0d9b36912062990f10dadfabe9451.wasm"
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
