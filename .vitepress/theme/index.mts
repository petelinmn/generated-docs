import { h } from 'vue'
import DefaultTheme from 'vitepress/theme'
import LangSwitch from './LangSwitch.vue'
import ParagraphTranslation from './ParagraphTranslation.vue'
import Progress from './Progress.vue'
import TermPopup from './TermPopup.vue'
import TermToggle from './TermToggle.vue'
import TrackName from './TrackName.vue'
import './custom.css'

export default {
  extends: DefaultTheme,
  Layout: () =>
    h(DefaultTheme.Layout, null, {
      'doc-before': () => h(Progress),
      'nav-bar-content-before': () => h(TrackName),
      'nav-bar-content-after': () => [h(LangSwitch), h(TermToggle)],
      'nav-screen-content-after': () => [h(LangSwitch), h(TermToggle)],
      'layout-bottom': () => [h(TermPopup), h(ParagraphTranslation)],
    }),
}
