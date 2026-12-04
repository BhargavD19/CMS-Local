const { createProxyMiddleware } = require('http-proxy-middleware');

const API_PROXY_TARGET =
  process.env.REACT_APP_API_PROXY_TARGET || process.env.REACT_APP_API_BASE_URL || 'https://tracked-implied-ranked-consent.trycloudflare.com';

module.exports = function(app) {
  // The existing proxy file also supplies Vite configuration.
  if (typeof app?.use !== "function") return viteConfiguration(app);
  app.use(require('../scripts/shared-theme.cjs')(process.cwd()));
  app.use(
    createProxyMiddleware({
      target: API_PROXY_TARGET,
      changeOrigin: true,
      secure: false,
      pathFilter: ['/api/**', '/images/**', '/uploads/**'],
      on: {
        proxyReq: function(proxyReq) {
          proxyReq.setHeader('ngrok-skip-browser-warning', 'true');
        },
      },
    })
  );
};

async function viteConfiguration({ mode }) {
  const { loadEnv } = await import('vite');
  const { default: react } = await import('@vitejs/plugin-react');
  const env = loadEnv(mode, process.cwd(), '');
  const target = env.REACT_APP_API_PROXY_TARGET || env.REACT_APP_API_BASE_URL || API_PROXY_TARGET;
  const sharedTheme = require('../scripts/shared-theme.cjs');
  const proxy = Object.fromEntries(['/api', '/images', '/uploads'].map(prefix => [prefix, {
    target, changeOrigin: true, secure: false,
    headers: { 'ngrok-skip-browser-warning': 'true' },
  }]));
  return {
    plugins: [react(), {
      name: 'cms-shared-theme',
      configureServer(server) { server.middlewares.use(sharedTheme(process.cwd())); },
      configurePreviewServer(server) { server.middlewares.use(sharedTheme(process.cwd())); },
    }],
    define: { 'process.env': {
      NODE_ENV: mode === 'production' ? 'production' : 'development', PUBLIC_URL: '',
      REACT_APP_API_BASE_URL: env.REACT_APP_API_BASE_URL,
      REACT_APP_API_ASSET_BASE_URL: env.REACT_APP_API_ASSET_BASE_URL,
      REACT_APP_API_PROXY_TARGET: env.REACT_APP_API_PROXY_TARGET,
    } },
    server: { port: 3000, strictPort: false, host: '0.0.0.0', proxy },
    optimizeDeps: { entries: ['index.html'] },
    build: { outDir: 'build' },
  };
}
