import { describe, it, expect, vi, beforeEach } from "vitest";
import { useTelemetryStream } from "../../app/composables/useTelemetryStream";
import type { TelemetryStreamItem } from "../../app/types/logistics";
import { nextTick } from "vue";

// Mock EventSource
let activeEventSource: MockEventSource | null = null;

class MockEventSource {
  url: string;
  onmessage: ((event: any) => void) | null = null;
  readyState: number = 0; // CONNECTING
  
  constructor(url: string) {
    this.url = url;
    activeEventSource = this;
  }
  
  close() {
    this.readyState = 2; // CLOSED
  }

  // Helper to trigger message
  emitMessage(data: any) {
    if (this.onmessage) {
      this.onmessage({ data: JSON.stringify(data) });
    }
  }
}

describe("useTelemetryStream", () => {
  beforeEach(() => {
    activeEventSource = null;
    vi.stubGlobal("EventSource", MockEventSource);
  });

  it("adds items to the stream and evicts oldest items when max limit is reached", async () => {
    const stream = useTelemetryStream();
    
    // Initially empty
    expect(stream.items.value.length).toBe(0);

    // Ensure the event source is created
    expect(activeEventSource).toBeDefined();

    // Helper to generate a dummy package
    const generatePackage = (id: number): TelemetryStreamItem => ({
      packageId: id.toString(),
      origin: "Test",
      weight: 10,
      temperature: 20,
      grade: "Standard",
      processedAt: new Date().toISOString()
    });

    // Let's push 1005 items
    for (let i = 0; i < 1005; i++) {
      activeEventSource!.emitMessage(generatePackage(i));
      await nextTick(); // Wait for the watcher to process this item
    }

    // Max limit is 1000
    expect(stream.items.value.length).toBe(1000);
    
    // The newest packages should be at the beginning (i = 1004)
    // The oldest package remaining should be i = 5 (since 0, 1, 2, 3, 4 were evicted)
    expect(stream.items.value[0].packageId).toBe("1004");
    expect(stream.items.value[999].packageId).toBe("5");
  });
  
  it("clears items correctly", async () => {
    const stream = useTelemetryStream();
    
    activeEventSource!.emitMessage({
      packageId: "test-1",
      origin: "Test",
      weight: 10,
      temperature: 20,
      grade: "Standard",
      processedAt: new Date().toISOString()
    });
    
    await nextTick();
    expect(stream.items.value.length).toBe(1);
    
    stream.clear();
    expect(stream.items.value.length).toBe(0);
  });
});
