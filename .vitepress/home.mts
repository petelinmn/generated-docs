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

const isTrackLink = (t: { type: string; attrGet(name: string): string | null }) =>
  t.type === 'link_open' && /tracks\/[^/]+\/overview/.test(t.attrGet('href') ?? '')

// README stays a plain table on GitHub. On the site every table of tracks becomes a grid of cards
// (theme/custom.css) with the icon public/icons/<track>.svg.
export function trackCards(md: MarkdownIt, base: string) {
  // VitePress renders `<table tabindex="0">` and drops other attributes; keep the class.
  md.renderer.rules.table_open = (tokens, idx, options, _env, self) => {
    tokens[idx].attrSet('tabindex', '0')
    return self.renderToken(tokens, idx, options)
  }
  md.core.ruler.push('track-cards', (state) => {
    if (!isHomePage((state.env as any)?.relativePath ?? '')) return
    let table: (typeof state.tokens)[number] | undefined
    for (const block of state.tokens) {
      if (block.type === 'table_open') table = block
      const children = block.children
      if (!table || !children) continue
      const at = children.findIndex(isTrackLink)
      if (at < 0) continue
      table.attrSet('class', 'track-cards')
      const html = (content: string) => Object.assign(new state.Token('html_inline', '', 0), { content })
      const icon = (link: (typeof children)[number]) => html(trackIcon(link.attrGet('href')!.match(/tracks\/([^/]+)\//)![1], base))
      // the first cell is the title of the card: one link, the icon goes before it
      const breaks = children.flatMap((t, i) => (t.type === 'html_inline' && /^<br\s*\/?>$/.test(t.content) ? [i] : []))
      if (!breaks.length) {
        children.splice(at, 0, icon(children[at]))
        continue
      }
      // child tracks: "<br>↳ [Name](…): description" each. The card shows the name and the first topics only.
      const rows = breaks.flatMap((from, n) => {
        const segment = children.slice(from + 1, breaks[n + 1])
        const open = segment.findIndex(isTrackLink)
        const close = segment.findIndex((t) => t.type === 'link_close')
        if (open < 0 || close < 0) return segment
        const rest = segment.slice(close + 1).map((t) => t.content).join('')
        const short = new state.Token('text', '', 0)
        short.content = rest.replace(/^:\s*/, '').split(', ').slice(0, 3).join(', ')
        return [html('<span class="track-child">'), icon(segment[open]), ...segment.slice(open, close + 1),
          html('<span class="track-child-desc">'), short, html('</span></span>')]
      })
      block.children = [...children.slice(0, breaks[0]), ...rows]
    }
  })
}
