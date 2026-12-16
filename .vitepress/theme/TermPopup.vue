<script setup lang="ts">
// The popup of a marked term (see ../glossary.mts). One for the whole site: clicks are delegated.
import { useData, useRoute } from 'vitepress'
import { nextTick, onMounted, onUnmounted, ref, watch } from 'vue'

const route = useRoute()
const { lang: pageLang } = useData()
const box = ref<HTMLElement>()
const term = ref<{ title: string; html: string; more: string; label: string }>()
const position = ref({ top: '0px', left: '0px' })
let anchor: HTMLElement | null = null

function close() {
  term.value = undefined
  anchor = null
}

async function show(target: HTMLElement) {
  const page = route.path.match(/^(.*\/tracks\/([^/]+))\//)
  if (!page) return
  const [, address, track] = page
  const lang = pageLang.value.startsWith('ru') ? 'ru' : 'en'
  const data = (await import('virtual:glossary')).default
  const terms = await data[`${lang}/${track}`]?.()
  const found = terms?.default[target.dataset.term!]
  if (!found) return
  anchor = target
  term.value = {
    ...found,
    more: `${address}/glossary#${target.dataset.term}`,
    label: lang === 'ru' ? 'Весь словарь' : 'All terms',
  }
  await nextTick()
  // below the term, or above it when there is no room; never past the window edges
  const rect = target.getBoundingClientRect()
  const { offsetWidth: width, offsetHeight: height } = box.value!
  const fitsBelow = rect.bottom + height + 8 < window.innerHeight
  const top = fitsBelow || rect.top < height + 8 ? rect.bottom + 6 : rect.top - height - 6
  const left = Math.max(8, Math.min(rect.left, document.documentElement.clientWidth - width - 8))
  position.value = { top: `${top + window.scrollY}px`, left: `${left + window.scrollX}px` }
}

const hintsOff = () => document.documentElement.classList.contains('terms-off')

function onClick(event: MouseEvent) {
  const element = event.target as HTMLElement
  const target = element.closest<HTMLElement>('.term')
  if (target && !hintsOff()) {
    if (target === anchor) close()
    else show(target)
  } else if (!box.value?.contains(element) || element.closest('a')) {
    close()
  }
}

function onKey(event: KeyboardEvent) {
  const element = event.target as HTMLElement
  if (event.key === 'Escape') close()
  else if ((event.key === 'Enter' || event.key === ' ') && element.classList?.contains('term') && !hintsOff()) {
    event.preventDefault()
    show(element)
  }
}

onMounted(() => {
  document.addEventListener('click', onClick)
  document.addEventListener('keydown', onKey)
  window.addEventListener('resize', close)
})
onUnmounted(() => {
  document.removeEventListener('click', onClick)
  document.removeEventListener('keydown', onKey)
  window.removeEventListener('resize', close)
})
watch(() => route.path, close)
</script>

<template>
  <div v-if="term" ref="box" class="term-popup" role="dialog" :aria-label="term.title" :style="position">
    <p class="term-popup-title">{{ term.title }}</p>
    <p v-html="term.html" />
    <a class="term-popup-more" :href="term.more">{{ term.label }} →</a>
  </div>
</template>

<style scoped>
.term-popup {
  position: absolute;
  z-index: 60;
  width: min(360px, calc(100vw - 16px));
  padding: 12px 14px;
  border: 1px solid var(--vp-c-divider);
  border-radius: 10px;
  background: var(--vp-c-bg-elv);
  box-shadow: var(--vp-shadow-3);
  font-size: 14px;
  line-height: 1.55;
}
.term-popup-title {
  margin-bottom: 4px;
  font-weight: 600;
}
.term-popup :deep(a) {
  color: var(--vp-c-brand-1);
}
.term-popup :deep(code) {
  padding: 1px 4px;
  border-radius: 4px;
  background: var(--vp-c-default-soft);
  font-size: 13px;
}
.term-popup-more {
  display: inline-block;
  margin-top: 6px;
  font-size: 12px;
}
</style>
