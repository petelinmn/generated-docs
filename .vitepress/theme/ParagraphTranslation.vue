<script setup lang="ts">
// Shows a paragraph, list item, table cell, heading or question in the other language (see ../paragraphs.mts). The button is added here rather
// than at build time, so the pages stay small.
import { onContentUpdated, useData, useRoute, withBase } from 'vitepress'
import { nextTick, onMounted, onUnmounted, ref, render, h, watch } from 'vue'

const route = useRoute()
const { theme, lang: pageLang } = useData()
const box = ref<HTMLElement>()
const shown = ref<{ html: string; lang: string }>()
const position = ref({ top: '0px', left: '0px', width: '0px' })
let anchor: HTMLElement | null = null
// the other language's version of the current page, loaded on the first click
let page: { path: string; content: Promise<ParentNode> } | null = null

function close() {
  shown.value = undefined
  anchor = null
}

const currentLang = () => (pageLang.value.startsWith('ru') ? 'ru' : 'en')

function addButtons() {
  const lang = currentLang()
  for (const block of document.querySelectorAll<HTMLElement>('.vp-doc [data-tr]')) {
    if (block.querySelector(':scope > .tr-button')) continue
    const button = document.createElement('button')
    button.type = 'button'
    button.className = 'tr-button'
    button.title = lang === 'ru' ? 'Показать по-английски' : 'Show in Russian'
    button.setAttribute('aria-label', button.title)
    block.append(button)
  }
}

async function load(path: string): Promise<ParentNode> {
  if (import.meta.env.DEV) {
    // the dev server has no rendered HTML: render the page's component off screen
    const source = `${path.replace(/(\.html)?$/, '').replace(/\/$/, '/index')}.md`
    const component = (await import(/* @vite-ignore */ source)).default
    const element = document.createElement('div')
    render(h(component), element)
    return element
  }
  const response = await fetch(path.replace(/(\.html)?$/, '').replace(/\/$/, '/index') + '.html')
  if (!response.ok) throw new Error(`${response.status}`)
  return new DOMParser().parseFromString(await response.text(), 'text/html')
}

async function show(button: HTMLElement) {
  const paragraph = button.parentElement!
  const lang = currentLang() === 'ru' ? 'en' : 'ru'
  // the other language is either a part of this site or a site of its own on the same origin
  const otherSite = theme.value.otherSite
  const path = otherSite
    ? route.path.replace(withBase('/'), otherSite.base)
    : route.path.replace(withBase(`/${currentLang()}/`), withBase(`/${lang}/`))
  anchor = button
  let html: string
  try {
    if (page?.path !== path) page = { path, content: load(path) }
    const found = (await page.content).querySelector(`[data-tr="${paragraph.dataset.tr}"]`)
    if (!found) throw new Error('no block')
    const copy = found.cloneNode(true) as HTMLElement
    copy.querySelectorAll('.tr-button, .header-anchor').forEach((b) => b.remove())
    copy.querySelectorAll('.term').forEach((term) => term.replaceWith(...term.childNodes))
    // links of the other site must not be taken by this site's router
    if (otherSite) copy.querySelectorAll('a').forEach((a) => (a.target = '_self'))
    html = copy.innerHTML
  } catch {
    page = null
    html = currentLang() === 'ru' ? 'Не удалось загрузить перевод.' : 'Could not load the translation.'
  }
  // another button was clicked, or the popup was closed, while loading
  if (anchor !== button) return
  shown.value = { html, lang }
  await place(paragraph, button)
}

// below the button (above when there is no room), as wide as the block
async function place(paragraph: HTMLElement, button: HTMLElement) {
  const text = paragraph.getBoundingClientRect()
  const width = Math.min(Math.max(text.width, 320), document.documentElement.clientWidth - 16)
  const left = Math.max(8, Math.min(text.left, document.documentElement.clientWidth - width - 8))
  position.value = { top: '0px', left: `${left + window.scrollX}px`, width: `${width}px` }
  await nextTick()
  if (!box.value) return
  const rect = button.getBoundingClientRect()
  const height = box.value.offsetHeight
  const fitsBelow = rect.bottom + height + 8 < window.innerHeight
  const top = fitsBelow || rect.top < height + 8 ? rect.bottom + 6 : rect.top - height - 6
  position.value = { ...position.value, top: `${top + window.scrollY}px` }
}

// Without hover (phones, tablets) the button appears on the block that was tapped (see custom.css).
function activate(element: HTMLElement) {
  const block = element.closest('.vp-doc [data-tr]')
  document.querySelectorAll('.vp-doc .tr-active').forEach((b) => b !== block && b.classList.remove('tr-active'))
  block?.classList.add('tr-active')
}

function onClick(event: MouseEvent) {
  const element = event.target as HTMLElement
  // a tap inside the popup keeps the button of its block
  if (!box.value?.contains(element)) activate(element)
  const button = element.closest<HTMLElement>('.tr-button')
  if (button) {
    // in a <summary> the click would also open or close the answer
    event.preventDefault()
    if (button === anchor) close()
    else show(button)
  } else if (!box.value?.contains(element) || element.closest('a')) {
    close()
  }
}

function onKey(event: KeyboardEvent) {
  if (event.key === 'Escape') close()
}

onMounted(() => {
  addButtons()
  document.addEventListener('click', onClick)
  document.addEventListener('keydown', onKey)
  window.addEventListener('resize', close)
})
onContentUpdated(addButtons)
onUnmounted(() => {
  document.removeEventListener('click', onClick)
  document.removeEventListener('keydown', onKey)
  window.removeEventListener('resize', close)
})
watch(() => route.path, close)
</script>

<template>
  <div v-if="shown" ref="box" class="tr-popup" role="dialog" :lang="shown.lang" :style="position">
    <p v-html="shown.html" />
  </div>
</template>

<style scoped>
.tr-popup {
  position: absolute;
  z-index: 60;
  max-height: 60vh;
  overflow: auto;
  padding: 12px 14px;
  border: 1px solid var(--vp-c-divider);
  border-radius: 10px;
  background: var(--vp-c-bg-elv);
  box-shadow: var(--vp-shadow-3);
  font-size: 15px;
  line-height: 1.65;
}
.tr-popup :deep(a) {
  color: var(--vp-c-brand-1);
}
.tr-popup :deep(strong) {
  font-weight: 600;
}
.tr-popup :deep(code) {
  padding: 1px 4px;
  border-radius: 4px;
  background: var(--vp-c-default-soft);
  font-size: 13px;
}
</style>
