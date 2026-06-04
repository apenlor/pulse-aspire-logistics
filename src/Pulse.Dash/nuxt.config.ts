// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },
  
  // Defines server-side and client-side configuration
  runtimeConfig: {
    // These keys are server-side only (hidden from the browser)
    apiUrl: 'http://localhost:5000', // Fallback, will be overridden by NUXT_API_URL from Aspire
    
    // public: { ... } // Keys here would be exposed to the Vue app in the browser
  }
})