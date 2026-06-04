export default defineNuxtConfig({
  compatibilityDate: "2025-07-15",
  devtools: { enabled: true },
  // Register our essential Nuxt modules for auto-imports
  modules: ["@pinia/nuxt", "@vueuse/nuxt"],
  // 1. Inject our global CSS
  css: ["~/assets/css/main.css"],
  // 2. PostCSS configuration
  postcss: {
    plugins: {
      "@tailwindcss/postcss": {},
    },
  },
  // Defines server-side and client-side configuration
  runtimeConfig: {
    apiUrl: "http://localhost:5000",
  },
});
