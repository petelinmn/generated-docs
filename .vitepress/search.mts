import fs from 'node:fs'
import path from 'node:path'
import MiniSearch from 'minisearch'
import { createMarkdownRenderer, type Plugin, type SiteConfig } from 'vitepress'

// VitePress picks the search index of a page by its source path (`tracks/x/name.ru.md`), not by the
// rewritten one (`ru/tracks/x/name.md`). Every page lands in the `root` index, while pages under
// /ru/ and /en/ look for `ru` and `en` indexes, so search finds nothing. This plugin takes over the
// virtual index modules and builds one index per language.
const ID = '/@localSearchIndex'

const heading = /<h(\d*).*?>(.*?<a.*? href="#.*?".*?>.*?<\/a>)<\/h\1>/gi
const headingContent = /(.*?)<a.*? href="#(.*?)".*?>.*?<\/a>/i
const stripTags = (s: string) => s.replace(/<[^>]*>/g, '')

// Same splitting as VitePress does: one search document per heading.
function* sections(html: string) {
  const parts = html.split(heading)
  parts.shift()
  let parents: string[] = []
  for (let i = 0; i < parts.length; i += 3) {
    const level = parseInt(parts[i]) - 1
    const match = headingContent.exec(parts[i + 1])
    const title = stripTags(match?.[1] ?? '').trim()
    const content = parts[i + 2]
    if (!title || !content) continue
    const titles = parents.slice(0, level)
    titles[level] = title
    const clean = titles.filter(Boolean)
    yield { anchor: match?.[2] ?? '', titles: clean, text: stripTags(content) }
    if (level === 0) parents = [title]
    else parents[level] = title
  }
}

async function buildIndexes(site: SiteConfig, only?: string) {
  const md = await createMarkdownRenderer(site.srcDir, site.markdown, site.site.base, site.logger)
  const indexes = new Map(
    (only ? [only] : ['ru', 'en']).map((lang) => [lang, new MiniSearch({ fields: ['title', 'titles', 'text'], storeFields: ['title', 'titles'] })]),
  )
  for (const page of site.pages) {
    const target = site.rewrites.map[page] || page
    // A single-language site has no language folders: its pages are the home page and the tracks.
    const lang = only ? (/^(index\.md$|tracks\/)/.test(target) ? only : '') : target.split('/')[0]
    const index = indexes.get(lang)
    if (!index) continue // progress, labs and the language chooser
    const file = path.join(site.srcDir, page)
    const html = md.render(fs.readFileSync(file, 'utf-8'), { path: file, relativePath: page, cleanUrls: site.cleanUrls })
    let url = path.posix.join(site.site.base, target).replace(/(^|\/)index\.md$/, '$1')
    url = url.replace(/\.md$/, site.cleanUrls ? '' : '.html')
    const seen = new Set<string>()
    for (const { anchor, titles, text } of sections(html)) {
      const id = anchor ? `${url}#${anchor}` : url
      if (seen.has(id)) continue
      seen.add(id)
      index.add({ id, text, title: titles.at(-1), titles: titles.slice(0, -1) })
    }
  }
  return indexes
}

export function localeSearchIndex(only?: string): Plugin {
  let site: SiteConfig
  let indexes: ReturnType<typeof buildIndexes> | undefined
  return {
    name: 'locale-search-index',
    enforce: 'pre',
    configResolved(config) {
      site = (config as unknown as { vitepress: SiteConfig }).vitepress
    },
    resolveId(id) {
      if (id.startsWith(ID.slice(1))) return `/${id}`
    },
    async load(id) {
      if (!id.startsWith(ID)) return
      const built = await (indexes ??= buildIndexes(site, only))
      const lang = id.slice(ID.length)
      if (lang) return `export default ${JSON.stringify(JSON.stringify(built.get(lang) ?? {}))}`
      // VitePress looks the index up by locale. A single-language site has only the `root` one; with both
      // languages `root` is for the pages outside /ru/ and /en/ and reuses the Russian index.
      const entries = (only ? ['root'] : [...built.keys(), 'root']).map(
        (l) => `${l}: () => import('@localSearchIndex${l === 'root' ? (only ?? 'ru') : l}')`,
      )
      return `export default {${entries.join(',')}}`
    },
  }
}
