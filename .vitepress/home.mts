import fs from 'node:fs'
import path from 'node:path'
import type MarkdownIt from 'markdown-it'

const iconsDir = path.resolve(import.meta.dirname, '../public/icons')

export const isHomePage = (rel: string) => /^((ru|en)\/)?index\.md$/.test(rel)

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
      const file = fs.existsSync(path.join(iconsDir, `${slug}.svg`)) ? slug : 'default'
      const icon = new state.Token('html_inline', '', 0)
      // A background image, not <img>: Vite would try to import an <img src> as an asset.
      icon.content = `<span class="track-icon" style="background-image: url(${base}icons/${file}.svg)" aria-hidden="true"></span>`
      children.splice(at, 0, icon)
      table.attrSet('class', 'track-cards')
    }
  })
}
