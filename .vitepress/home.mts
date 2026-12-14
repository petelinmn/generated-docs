import fs from 'node:fs'
import path from 'node:path'
import type MarkdownIt from 'markdown-it'

const iconsDir = path.resolve(import.meta.dirname, '../public/icons')

export const isHomePage = (rel: string) => /^((ru|en)\/)?index\.md$/.test(rel)

export function trackIconUrl(track: string, base: string) {
  const file = fs.existsSync(path.join(iconsDir, `${track}.svg`)) ? track : 'default'
  return `${base}icons/${file}.svg`
}

// A background image, not <img>: Vite would try to import an <img src> as an asset.
export function trackIcon(track: string, base: string, extraClass = '') {
  const cls = ['track-icon', extraClass].filter(Boolean).join(' ')
  return `<span class="${cls}" style="background-image: url(${trackIconUrl(track, base)})" aria-hidden="true"></span>`
}

// README stays a plain table on GitHub. On the site every table of tracks becomes a grid of cards
// (theme/custom.css) with the icon public/icons/<track>.svg.
export function trackCards(md: MarkdownIt, base: string) {
  // VitePress renders `<table tabindex="0">` and drops other attributes; keep the class.
  md.renderer.rules.table_open = (tokens, idx, options, _env, self) => {
    tokens[idx].attrSet('tabindex', '0')
    return self.renderToken(tokens, idx, options)
  }
  md.core.ruler.push('track-cards', (state) => {
    if (!/^(ru|en)\/index\.md$/.test((state.env as any)?.relativePath ?? '')) return
    let table: (typeof state.tokens)[number] | undefined
    for (const block of state.tokens) {
      if (block.type === 'table_open') table = block
      const children = block.children
      if (!table || !children) continue
      const at = children.findIndex((t) => t.type === 'link_open' && /tracks\/[^/]+\/overview/.test(t.attrGet('href') ?? ''))
      if (at < 0) continue
      const slug = children[at].attrGet('href')!.match(/tracks\/([^/]+)\//)![1]
      const icon = new state.Token('html_inline', '', 0)
      icon.content = trackIcon(slug, base)
      children.splice(at, 0, icon)
      table.attrSet('class', 'track-cards')
    }
  })
}
