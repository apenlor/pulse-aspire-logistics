import { describe, it, expect } from "vitest";
import { useRiskAnalyzer } from "../../app/composables/useRiskAnalyzer";
import type { TelemetryStreamItem } from "../../app/types/logistics";
import { ref } from "vue";

describe("useRiskAnalyzer", () => {
  it("derives analytics correctly from the stream", () => {
    // Create some dummy items
    const mockItems: TelemetryStreamItem[] = [
      {
        packageId: "1",
        origin: "Madrid",
        weight: 10,
        temperature: 20,
        grade: "Standard",
        processedAt: new Date().toISOString(),
      },
      {
        packageId: "2",
        origin: "Barcelona",
        weight: 15,
        temperature: 22,
        grade: "Standard",
        processedAt: new Date().toISOString(),
      },
      {
        packageId: "3",
        origin: "Valencia",
        weight: 20,
        temperature: 45,
        grade: "HazardHeat",
        processedAt: new Date().toISOString(),
      },
      {
        packageId: "4",
        origin: "Sevilla",
        weight: 5,
        temperature: 20,
        grade: "SecurityCheck",
        processedAt: new Date().toISOString(),
      },
    ];

    // Create a ref as expected by the composable
    const streamRef = ref<readonly TelemetryStreamItem[]>(mockItems);
    
    // Initialize the composable
    const analyzer = useRiskAnalyzer(streamRef);

    // Verify total count
    expect(analyzer.totalCount.value).toBe(4);

    // Verify grade counts
    expect(analyzer.gradeCounts.value.Standard).toBe(2);
    expect(analyzer.gradeCounts.value.HazardHeat).toBe(1);
    expect(analyzer.gradeCounts.value.SecurityCheck).toBe(1);
    expect(analyzer.gradeCounts.value.HeavyFreight).toBe(0);

    // Verify high risk incidents (should exclude Standard)
    expect(analyzer.highRiskIncidents.value.length).toBe(2);
    expect(analyzer.highRiskIncidents.value.map(i => i.grade)).toContain("HazardHeat");
    expect(analyzer.highRiskIncidents.value.map(i => i.grade)).toContain("SecurityCheck");
  });
});
