self.addEventListener('install', (event) => {
  self.skipWaiting();
});

self.addEventListener('activate', (event) => {
  clients.claim();
});

self.addEventListener('push', (event) => {
  const data = event.data ? event.data.json() : {};
  const title = data.title || 'Aprovo';
  const options = {
    body: data.body || '',
    icon: '/icon-192.png'
  };
  event.waitUntil(self.registration.showNotification(title, options));
});
