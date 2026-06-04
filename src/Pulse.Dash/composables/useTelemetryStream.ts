// src/Pulse.Dash/composables/useTelemetryStream.ts
import type { TelemetryStreamItem, ConnectionStatus } from "~/types/logistics";

export function useTelemetryStream() {
  const items = ref<TelemetryStreamItem[]>([]);
  // Bound the array so the browser doesn't run out of memory over time
  const maxItems = 1000;
  // Connect to the Nuxt BFF proxy route
  const { status, data, close } = useEventSource("/api/stream");
  // Reactively watch the incoming string payload from the SSE stream
  watch(data, (newData) => {
    if (newData) {
      try {
        const parsed: TelemetryStreamItem = JSON.parse(newData);

        // Add to the beginning of the array (newest packages first)
        items.value.unshift(parsed);

        // Evict oldest items if we exceed our sliding window limit
        if (items.value.length > maxItems) {
          items.value.pop();
        }
      } catch (e) {
        console.error("Failed to parse telemetry stream data:", e);
      }
    }
  });

  // Clear function for testing or manual resets
  function clear() {
    items.value = [];
  }

  return {
    // Return items as readonly so components can't accidentally mutate the stream state
    items: readonly(items),
    status: status as Ref<ConnectionStatus>,
    clear,
    close,
  };
}
