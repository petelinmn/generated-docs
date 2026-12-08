<!--
  Replaces the default theme's VPSidebarGroup (see the alias in config.mts): the sidebar is rendered
  only in the browser. Server-rendered into every page, it was about two thirds of all HTML and pushed
  the site to the 1 GB GitHub Pages limit.
  Based on VitePress 1.6.4; compare with the original when upgrading VitePress.
-->
<script lang="ts">
// Shared by all instances: after the first mount, client-side navigation renders the items at once,
// so the sidebar keeps its scroll position.
let hydrated = false
</script>

<script setup lang="ts">
import type { DefaultTheme } from 'vitepress/theme'
import VPSidebarItem from 'vitepress/dist/client/theme-default/components/VPSidebarItem.vue'
import { onBeforeUnmount, onMounted, ref } from 'vue'

defineProps<{
  items: DefaultTheme.SidebarItem[]
}>()

const ready = ref(hydrated)
const disableTransition = ref(true)

let timer: ReturnType<typeof setTimeout> | null = null

onMounted(() => {
  hydrated = true
  ready.value = true
  timer = setTimeout(() => {
    timer = null
    disableTransition.value = false
  }, 300)
})

onBeforeUnmount(() => {
  if (timer != null) {
    clearTimeout(timer)
    timer = null
  }
})
</script>

<template>
  <template v-if="ready">
    <div
      v-for="item in items"
      :key="item.text"
      class="group"
      :class="{ 'no-transition': disableTransition }"
    >
      <VPSidebarItem :item="item" :depth="0" />
    </div>
  </template>
</template>

<style scoped>
.no-transition :deep(.caret-icon) {
  transition: none;
}

.group + .group {
  border-top: 1px solid var(--vp-c-divider);
  padding-top: 10px;
}

@media (min-width: 960px) {
  .group {
    padding-top: 10px;
    width: calc(var(--vp-sidebar-width) - 64px);
  }
}
</style>
