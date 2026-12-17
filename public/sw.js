const CACHE_NAME = 'icf-hub-demo-v7';
const SHELL_PATHS = ['/design-system'];
const SHELL_ASSETS = [
  ...SHELL_PATHS, ...['iphone-16','iphone-17','iphone-16-plus','airpods-pro'].map(id => '/products/' + id + '.webp'), '/manifest.webmanifest', '/icons/ilimit.svg',
  '/icons/ilimit-180.png', '/icons/ilimit-192.png', '/icons/ilimit-512.png',
];

self.addEventListener('install', event => {
  event.waitUntil(caches.open(CACHE_NAME).then(cache => cache.addAll(SHELL_ASSETS)).then(() => self.skipWaiting()));
});

self.addEventListener('activate', event => {
  event.waitUntil(Promise.all(['icf-hub-demo-v1','icf-hub-demo-v2','icf-hub-demo-v3','icf-hub-demo-v4','icf-hub-demo-v5','icf-hub-demo-v6'].map(name=>caches.delete(name))).then(() => self.clients.claim()));
});

self.addEventListener('fetch', event => {
  const request = event.request;
  const url = new URL(request.url);
  if (request.method !== 'GET' || url.origin !== self.location.origin) return;
  const isShell = request.mode === 'navigate' && SHELL_PATHS.includes(url.pathname);
  const isStatic = url.pathname.startsWith('/_next/static/') || SHELL_ASSETS.slice(SHELL_PATHS.length).includes(url.pathname);
  if (!isShell && !isStatic) return;

  // Refresh the shell and brand assets online, while keeping an offline copy.
  event.respondWith((async () => {
    const cache = await caches.open(CACHE_NAME);
    try {
      const response = await fetch(request);
      if (response.ok) await cache.put(isShell ? url.pathname : request, response.clone());
      return response;
    } catch (error) {
      const cached = await cache.match(isShell ? url.pathname : request);
      if (cached) return cached;
      throw error;
    }
  })());
});
