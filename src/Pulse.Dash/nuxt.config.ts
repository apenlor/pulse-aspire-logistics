export default defineNuxtConfig({
  compatibilityDate: "2025-07-15",
  devtools: { enabled: true },
  // Register our essential Nuxt modules for auto-imports
  modules: ["@pinia/nuxt", "@vueuse/nuxt"],
  // Correct top-level PostCSS configuration for Nuxt 4 + Tailwind v4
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
