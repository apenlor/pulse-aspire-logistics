// src/Pulse.Dash/server/api/stream.get.ts
export default defineEventHandler((event) => {
  const config = useRuntimeConfig(event)
  
  // proxyRequest is a utility from Nitro (H3) that streams the connection perfectly.
  // It handles the headers, the stream piping, and client disconnections automatically.
  return proxyRequest(event, `${config.apiUrl}/stream`)
})