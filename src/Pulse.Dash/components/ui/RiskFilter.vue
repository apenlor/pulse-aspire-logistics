<template>
  <div class="flex flex-wrap gap-2">
    <button
      v-for="option in options"
      :key="option"
      @click="model = option"
      class="px-3 py-1.5 text-sm font-medium rounded-md transition-colors border"
      :class="[
        model === option
          ? 'bg-blue-600 text-white border-blue-600 shadow-sm'
          : 'bg-white text-gray-700 border-gray-300 hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700',
      ]"
    >
      {{ option === "All" ? "All Packages" : option }}
    </button>
  </div>
</template>

<script setup lang="ts">
import type { RiskGrade } from "~/types/logistics";
// This one line replaces `defineProps` and `defineEmits` for two-way binding!
const model = defineModel<RiskGrade | "All">({ required: true });
const options: Array<RiskGrade | "All"> = [
  "All",
  "Standard",
  "HazardHeat",
  "SecurityCheck",
  "HeavyFreight",
];
</script>
