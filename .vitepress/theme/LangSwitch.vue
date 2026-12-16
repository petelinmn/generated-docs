<script setup lang="ts">
// Link to the same page on the other language's site (see config.mts); nothing when one site holds both.
import { useData, useRoute, withBase } from 'vitepress'
import { computed } from 'vue'

const route = useRoute()
const { theme } = useData()

const link = computed(() => {
  const site = theme.value.otherSite as { lang: 'ru' | 'en'; base: string } | undefined
  if (!site) return null
  const own = withBase(`/${site.lang === 'ru' ? 'en' : 'ru'}/`)
  // pages outside the language folder (progress, labs) lead to the other home page
  const page = route.path.startsWith(own) ? route.path.slice(own.length) : ''
  return { href: `${site.base}${site.lang}/${page}`, text: site.lang === 'ru' ? 'Русский' : 'English', lang: site.lang }
})
</script>

<template>
  <!-- target keeps the router from treating a page of the same origin as its own -->
  <a v-if="link" class="lang-switch" :href="link.href" :hreflang="link.lang" target="_self">{{ link.text }}</a>
</template>

<style scoped>
.lang-switch {
  margin-left: 12px;
  color: var(--vp-c-text-1);
  font-size: 14px;
  font-weight: 500;
  white-space: nowrap;
}
.lang-switch:hover {
  color: var(--vp-c-brand-1);
}
</style>
