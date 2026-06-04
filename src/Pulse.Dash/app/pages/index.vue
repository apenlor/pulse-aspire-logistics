<template>
  <div class="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 py-8 space-y-8">
    <!-- Header Area -->
    <div class="flex items-center justify-between">
      <div>
        <h1
          class="text-2xl font-bold tracking-tight text-gray-900 dark:text-white"
        >
          Live Operations
        </h1>
        <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">
          Real-time package telemetry and risk assessment.
        </p>
      </div>
      <StatusBadge :status="stream.status.value" />
    </div>
    <!-- Metrics Widgets Area -->
    <dl class="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
      <DashboardWidget
        title="Total Processed"
        :value="analyzer.totalCount.value"
      />
      <DashboardWidget
        title="Standard"
        :value="analyzer.gradeCounts.value.Standard"
      />
      <DashboardWidget
        title="Hazard / Heat"
        :value="analyzer.gradeCounts.value.HazardHeat"
      />
      <DashboardWidget
        title="Security Checks"
        :value="analyzer.gradeCounts.value.SecurityCheck"
      />
    </dl>
    <!-- Filters and Feed Area -->
    <div class="space-y-4">
      <div class="flex items-center justify-between">
        <h2 class="text-lg font-medium text-gray-900 dark:text-white">
          Recent Telemetry
        </h2>
        <!-- Two-way binding utilizing defineModel! -->
        <RiskFilter v-model="logisticsStore.selectedFilter" />
      </div>
      <!-- Feed List Component -->
      <PackageList :items="filteredItems" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from "vue";
// 1. Inject UI Components (Auto-imported by Nuxt if in /components, but good to understand conceptually)
// Nuxt automatically imports components from `components/` and `components/ui/`.
// 2. Inject Domain Logic (Composables)
const stream = useTelemetryStream();
const analyzer = useRiskAnalyzer(stream.items);
// 3. Inject App State (Pinia)
const logisticsStore = useLogisticsStore();
// 4. Controller Logic: Combine Domain Data + App State to produce View State
const filteredItems = computed(() => {
  if (logisticsStore.selectedFilter === "All") {
    return stream.items.value;
  }
  // We use the computed `highRiskIncidents` if applicable, or filter manually
  return stream.items.value.filter(
    (item) => item.grade === logisticsStore.selectedFilter,
  );
});
</script>
