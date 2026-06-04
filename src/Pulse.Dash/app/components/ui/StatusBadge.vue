<template>
  <span
    class="inline-flex items-center gap-1.5 rounded-md px-2 py-1 text-xs font-medium ring-1 ring-inset"
    :class="colorClasses"
  >
    <span class="size-1.5 rounded-full" :class="dotClasses"></span>
    {{ status }}
  </span>
</template>

<script setup lang="ts">
import { computed } from "vue";
import type { ConnectionStatus } from "~/types/logistics";
const props = defineProps<{
  status: ConnectionStatus;
}>();
// We map the status to Tailwind v4 classes for styling
const colorClasses = computed(() => {
  switch (props.status) {
    case "OPEN":
      return "bg-emerald-50 text-emerald-700 ring-emerald-600/20 dark:bg-emerald-500/10 dark:text-emerald-400 dark:ring-emerald-500/20";
    case "CONNECTING":
      return "bg-amber-50 text-amber-700 ring-amber-600/20 dark:bg-amber-500/10 dark:text-amber-400 dark:ring-amber-500/20";
    case "ERROR":
      return "bg-red-50 text-red-700 ring-red-600/20 dark:bg-red-500/10 dark:text-red-400 dark:ring-red-500/20";
    default:
      return "bg-gray-50 text-gray-700 ring-gray-600/20 dark:bg-gray-500/10 dark:text-gray-400 dark:ring-gray-500/20";
  }
});
const dotClasses = computed(() => {
  switch (props.status) {
    case "OPEN":
      return "bg-emerald-500";
    case "CONNECTING":
      return "bg-amber-500 animate-pulse";
    case "ERROR":
      return "bg-red-500";
    default:
      return "bg-gray-500";
  }
});
</script>
