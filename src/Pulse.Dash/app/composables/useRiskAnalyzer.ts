// src/Pulse.Dash/composables/useRiskAnalyzer.ts
import type { TelemetryStreamItem, RiskGrade } from "~/types/logistics";

export function useRiskAnalyzer(items: Ref<readonly TelemetryStreamItem[]>) {
  // Total packages in current memory window
  const totalCount = computed(() => items.value.length);
  // Derived map of counts per grade
  const gradeCounts = computed(() => {
    const counts: Record<RiskGrade, number> = {
      Standard: 0,
      HazardHeat: 0,
      HeavyFreight: 0,
      SecurityCheck: 0,
    };

    for (const item of items.value) {
      // Guard against unexpected enum values
      if (counts[item.grade] !== undefined) {
        counts[item.grade]++;
      }
    }
    return counts;
  });

  // All non-standard packages
  const highRiskIncidents = computed(() =>
    items.value.filter((item) => item.grade !== "Standard"),
  );

  return {
    totalCount,
    gradeCounts,
    highRiskIncidents,
  };
}
