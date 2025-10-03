window.aprovo = {
  getCookie: function (name) {
    const match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
    if (match) return decodeURIComponent(match[2]);
    return null;
  },
  setTheme: function (theme) {
    if (theme === 'dark') document.body.dataset.theme = 'dark';
    else delete document.body.dataset.theme;
    try { localStorage.setItem('aprovo-theme', theme || 'light'); } catch {}
  },
  getTheme: function () {
    try { return localStorage.getItem('aprovo-theme') || 'light'; } catch { return 'light'; }
  },
  urlBase64ToUint8Array: function (base64String) {
    const padding = '='.repeat((4 - base64String.length % 4) % 4);
    const base64 = (base64String + padding).replace(/-/g, '+').replace(/_/g, '/');
    const rawData = atob(base64);
    const outputArray = new Uint8Array(rawData.length);
    for (let i = 0; i < rawData.length; ++i) outputArray[i] = rawData.charCodeAt(i);
    return outputArray;
  },
  subscribePush: async function (publicKey) {
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) return null;
    const reg = await navigator.serviceWorker.ready;
    const sub = await reg.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: aprovo.urlBase64ToUint8Array(publicKey) });
    return { endpoint: sub.endpoint, p256dh: btoa(String.fromCharCode.apply(null, new Uint8Array(sub.getKey('p256dh')))), auth: btoa(String.fromCharCode.apply(null, new Uint8Array(sub.getKey('auth')))) };
  },
  getSubscription: async function(){
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) return null;
    const reg = await navigator.serviceWorker.ready;
    const sub = await reg.pushManager.getSubscription();
    return sub ? { endpoint: sub.endpoint } : null;
  },
  unsubscribePush: async function(){
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) return false;
    const reg = await navigator.serviceWorker.ready;
    const sub = await reg.pushManager.getSubscription();
    if (!sub) return true;
    return await sub.unsubscribe();
  }
};
