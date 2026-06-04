<template>
  <div
    class="overflow-hidden rounded-lg bg-white shadow-sm ring-1 ring-gray-900/5 dark:bg-gray-800 dark:ring-white/10"
  >
    <div class="px-4 py-5 sm:p-6">
      <dt class="truncate text-sm font-medium text-gray-500 dark:text-gray-400">
        {{ title }}
      </dt>
      <dd
        class="mt-1 text-3xl font-semibold tracking-tight text-gray-900 dark:text-white"
      >
        <!-- If a value is provided via prop, show it. Otherwise, render whatever is inside the <slot> -->
        <template v-if="value !== undefined">
          {{ value }}
        </template>
        <slot v-else></slot>
      </dd>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{
  title: string;
  value?: string | number;
}>();
</script>
