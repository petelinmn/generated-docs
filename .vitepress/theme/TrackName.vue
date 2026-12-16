<script setup lang="ts">
// The name of the current track in the navigation bar: track pages look alike, and without it
// the only way to tell them apart is the address bar.
import { useData, useRoute, withBase } from 'vitepress'
import { computed } from 'vue'

const route = useRoute()
const { theme } = useData()

const track = computed(() => {
  // [1] is the address of the track: it has a language folder when one site holds both languages
  const m = route.path.match(/^(.*\/tracks\/([^/]+))\//)
  const title = m && (theme.value.trackTitles as Record<string, string> | undefined)?.[m[2]]
  if (!m || !title) return null
  const icon = (theme.value.trackIcons as Record<string, string>)[m[2]]
  const parent = (theme.value.trackParents as Record<string, { title: string; link?: string }> | undefined)?.[m[2]]
  return { title, icon, link: `${m[1]}/overview`, parent: parent && { ...parent, link: parent.link && withBase(parent.link) } }
})
</script>

<template>
  <span v-if="track" class="track-name">
    <template v-if="track.parent">
      <component :is="track.parent.link ? 'a' : 'span'" class="parent" :href="track.parent.link">{{ track.parent.title }}</component>
      <span class="parent" aria-hidden="true"> › </span>
    </template>
    <a :href="track.link" :title="track.title">
      <span class="track-icon small" :style="{ backgroundImage: `url(${track.icon})` }" aria-hidden="true" />{{ track.title }}
    </a>
  </span>
</template>

<style>
.track-name {
  flex-shrink: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  padding: 0 10px 0 4px;
  border: 1px solid var(--vp-c-brand-soft);
  border-radius: 6px;
  background-color: var(--vp-c-brand-soft);
  color: var(--vp-c-brand-1);
  font-size: 14px;
  font-weight: 600;
  line-height: 26px;
}
.track-name .parent {
  font-weight: 400;
}
.track-name a.parent:hover {
  text-decoration: underline;
}
@media (max-width: 767px) {
  .track-name .parent {
    display: none;
  }
}
.track-name:hover {
  border-color: var(--vp-c-brand-1);
}

/* Let the name shrink instead of pushing the buttons off a narrow screen. */
.VPNavBar:has(.track-name) .container > .content {
  min-width: 0;
}

@media (min-width: 960px) {
  .VPNavBar.has-sidebar .track-name {
    margin-left: 16px;
  }
}

/* The hints switch is also in the mobile menu, so it gives up its place here. */
@media (max-width: 767px) {
  .VPNavBar:has(.track-name) .content-body .term-toggle {
    display: none;
  }
}

/* Below the sidebar breakpoint there is no room for both names: the logo still leads home. */
@media (max-width: 959px) {
  .VPNavBar:has(.track-name) .VPNavBarTitle .title > span {
    display: none;
  }
  .track-name {
    margin-right: auto;
  }
}
</style>
