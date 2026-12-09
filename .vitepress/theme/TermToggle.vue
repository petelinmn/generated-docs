<script setup lang="ts">
// The switch for term hints; shown only on pages that have hints. The choice is remembered.
import { useData, useRoute } from 'vitepress'
import { computed, onMounted, ref } from 'vue'

const route = useRoute()
const { theme, lang } = useData()
const on = ref(true)

const visible = computed(() => (theme.value.glossaryScopes as string[]).some((s) => route.path.includes(s)))

function apply(value: boolean) {
  on.value = value
  document.documentElement.classList.toggle('terms-off', !value)
}

function toggle() {
  apply(!on.value)
  localStorage.setItem('term-hints', on.value ? 'on' : 'off')
}

onMounted(() => apply(localStorage.getItem('term-hints') !== 'off'))
</script>

<template>
  <button
    v-if="visible"
    type="button"
    class="term-toggle"
    :class="{ off: !on }"
    :aria-pressed="on"
    :title="lang === 'ru' ? 'Подсвечивать понятия и показывать объяснение по клику' : 'Highlight terms and explain them on click'"
    @click="toggle"
  >
    {{ lang === 'ru' ? 'Подсказки' : 'Hints' }}: {{ on ? (lang === 'ru' ? 'вкл' : 'on') : lang === 'ru' ? 'выкл' : 'off' }}
  </button>
</template>

<style scoped>
.term-toggle {
  margin-left: 12px;
  padding: 2px 10px;
  border: 1px solid var(--vp-c-divider);
  border-radius: 999px;
  color: var(--vp-c-text-2);
  font-size: 12px;
  line-height: 22px;
  white-space: nowrap;
}
.term-toggle:hover {
  color: var(--vp-c-text-1);
}
.term-toggle.off {
  opacity: 0.6;
}
</style>
