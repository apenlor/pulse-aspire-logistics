// src/Pulse.Dash/stores/useLogisticsStore.ts
import { defineStore } from "pinia";

import type { RiskGrade } from "~/types/logistics";

export const useLogisticsStore = defineStore("logistics", () => {
  // We add 'All' as a special UI state for when no filter is applied
  const selectedFilter = ref<RiskGrade | "All">("All");
  function setFilter(filter: RiskGrade | "All") {
    selectedFilter.value = filter;
  }
  return {
    selectedFilter,
    setFilter,
  };
});
