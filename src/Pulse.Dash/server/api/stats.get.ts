// src/Pulse.Dash/server/api/stats.get.ts
export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  
  // In the future, this will use server-side $fetch to call the real backend:
  // return await $fetch(`${config.apiUrl}/stats`)
  
  return {
    status: "healthy",
    message: "BFF is connected",
    backendUrl: config.apiUrl
  }
})