<template>
  <div
    class="overflow-hidden bg-white shadow-sm ring-1 ring-gray-900/5 sm:rounded-xl dark:bg-gray-800 dark:ring-white/10"
  >
    <ul role="list" class="divide-y divide-gray-100 dark:divide-gray-800">
      <li
        v-for="pkg in items"
        :key="pkg.packageId"
        class="flex items-center justify-between gap-x-6 px-4 py-5 sm:px-6"
      >
        <div class="min-w-0">
          <div class="flex items-start gap-x-3">
            <p class="text-sm/6 font-semibold text-gray-900 dark:text-white">
              {{ pkg.packageId }}
            </p>
            <span
              class="rounded-md whitespace-nowrap mt-0.5 px-1.5 py-0.5 text-xs font-medium ring-1 ring-inset"
              :class="gradeClasses(pkg.grade)"
            >
              {{ pkg.grade }}
            </span>
          </div>
          <div
            class="mt-1 flex items-center gap-x-2 text-xs/5 text-gray-500 dark:text-gray-400"
          >
            <p class="whitespace-nowrap">
              <time :datetime="pkg.processedAt">{{
                new Date(pkg.processedAt).toLocaleTimeString()
              }}</time>
            </p>
            <svg viewBox="0 0 2 2" class="size-0.5 fill-current">
              <circle cx="1" cy="1" r="1" />
            </svg>
            <p class="truncate">From {{ pkg.origin }}</p>
          </div>
        </div>
        <div class="flex flex-none items-center gap-x-4">
          <div class="text-sm/6 text-gray-900 dark:text-gray-300">
            {{ pkg.weight.toFixed(1) }} kg <br />
            <span
              :class="
                pkg.temperature > 40
                  ? 'text-red-500 font-bold'
                  : 'text-gray-500'
              "
            >
              {{ pkg.temperature.toFixed(1) }} °C
            </span>
          </div>
        </div>
      </li>
      <li
        v-if="items.length === 0"
        class="px-4 py-10 text-center text-sm text-gray-500"
      >
        No packages match the current criteria.
      </li>
    </ul>
  </div>
</template>

<script setup lang="ts">
import type { TelemetryStreamItem, RiskGrade } from "~/types/logistics";
defineProps<{
  items: readonly TelemetryStreamItem[];
}>();
// Simple styling helper for risk grades
function gradeClasses(grade: RiskGrade) {
  switch (grade) {
    case "Standard":
      return "text-green-700 bg-green-50 ring-green-600/20 dark:bg-green-500/10 dark:text-green-400";
    case "HazardHeat":
      return "text-red-700 bg-red-50 ring-red-600/20 dark:bg-red-500/10 dark:text-red-400";
    case "HeavyFreight":
      return "text-blue-700 bg-blue-50 ring-blue-600/20 dark:bg-blue-500/10 dark:text-blue-400";
    case "SecurityCheck":
      return "text-amber-700 bg-amber-50 ring-amber-600/20 dark:bg-amber-500/10 dark:text-amber-400";
  }
}
</script>
