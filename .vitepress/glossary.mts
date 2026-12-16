// Term hints. A track gets them by having `tracks/<track>/glossary.ru.md` and `glossary.en.md`:
// `## Term`, a `<!-- match: … -->` comment with the spellings to look for, then the definition.
// In the comment, `word` in backticks is marked only in inline code, ~word only in plain text and
// =Word only with exactly this case. In inline code `List<int>` and `Add()` match `List` and `Add`.
// `<!-- in: modules/x, tools/y -->` limits one term to those folders; an `only:` front matter line limits them all.
// Terms are marked while the site is built, so the documents themselves stay untouched.
import fs from 'node:fs'
import path from 'node:path'
import { langPrefix, siteLang, splitLang, type Lang } from './sidebar.mts'

export interface Term {
  id: string
  title: string
  prose: string[] // spellings marked in plain text
  code: string[] // spellings marked in inline code
  scope: string[] // folders of the track the term is limited to, empty for none
  html: string // the definition
}

interface Spelling {
  term: Term
  exact: string // the required case, empty for any
}

interface Glossary {
  only: string // folder of the track, empty for the whole track
  terms: Term[]
  pattern: RegExp | null
  byProse: Map<string, Spelling[]> // by lower-cased spelling; terms may share one
  byCode: Map<string, Spelling[]>
}

const root = path.resolve(import.meta.dirname, '..')
const escapeHtml = (s: string) =>
  s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;')
const escapeRegExp = (s: string) => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')

// Definitions use only `code`, **bold** and links.
function inlineHtml(text: string, track: string, lang: Lang, base: string): string {
  return text
    .split(/(`[^`]+`)/)
    .map((part) => {
      if (part.startsWith('`')) return `<code>${escapeHtml(part.slice(1, -1))}</code>`
      return escapeHtml(part)
        .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
        .replace(/\[([^\]]+)\]\(([^)]+)\)/g, (_m, label, href: string) => {
          if (/^https?:/.test(href)) return `<a href="${href}" target="_blank" rel="noreferrer">${label}</a>`
          const [file, hash] = href.split('#')
          const target = path.posix.normalize(path.posix.join('tracks', track, file)).replace(/\.(ru|en)\.md$/, '')
          return `<a href="${base}${langPrefix(lang).slice(1)}${siteLang ? '' : '/'}${target}${hash ? '#' + hash : ''}">${label}</a>`
        })
    })
    .join('')
}

export function glossaryFile(track: string, lang: Lang): string {
  return path.join(root, 'tracks', track, `glossary.${lang}.md`)
}

/** Page path prefixes that have hints, for the switch in the navigation bar. */
export function glossaryScopes(): string[] {
  return glossaryTracks().map((track) => {
    const { only } = parse(track, 'ru', '/')
    return `/tracks/${track}/${only ? only + '/' : ''}`
  })
}

function glossaryTracks(): string[] {
  const dir = path.join(root, 'tracks')
  return fs.readdirSync(dir).filter((t) => fs.existsSync(glossaryFile(t, 'ru'))).sort()
}

function parse(track: string, lang: Lang, base: string): Glossary {
  const text = fs.readFileSync(glossaryFile(track, lang), 'utf8').replace(/\r\n/g, '\n')
  const terms: Term[] = []
  for (const section of text.split(/^## /m).slice(1)) {
    const [heading, ...rest] = section.split('\n')
    const body = rest.join('\n')
    const match = body.match(/<!--\s*match:([\s\S]*?)-->/)
    if (!match) continue // an ordinary section such as "Related materials"
    const spellings = match[1].split(',').map((s) => s.trim()).filter(Boolean)
    terms.push({
      id: heading.trim().toLowerCase().replace(/[^\p{L}\p{N} _-]/gu, '').replace(/ /g, '-'),
      title: heading.trim().replace(/`/g, ''),
      prose: spellings.filter((s) => !s.startsWith('`')).map((s) => s.replace(/^~/, '')),
      code: spellings.filter((s) => !s.startsWith('~')).map((s) => s.replace(/`/g, '')),
      scope: body.match(/<!--\s*in:([\s\S]*?)-->/)?.[1].split(',').map((s) => s.trim()).filter(Boolean) ?? [],
      html: inlineHtml(body.replace(/<!--[\s\S]*?-->/g, '').trim().replace(/\s+/g, ' '), track, lang, base),
    })
  }
  const byProse = new Map<string, Spelling[]>()
  const byCode = new Map<string, Spelling[]>()
  const add = (map: Map<string, Spelling[]>, spelling: string, term: Term) => {
    const word = spelling.replace(/^=/, '')
    const key = word.toLowerCase()
    map.set(key, [...(map.get(key) ?? []), { term, exact: spelling.startsWith('=') ? word : '' }])
  }
  for (const term of terms) {
    for (const s of term.prose) add(byProse, s, term)
    for (const s of term.code) add(byCode, s, term)
  }
  const spellings = [...byProse.keys()].sort((a, b) => b.length - a.length).map(escapeRegExp)
  // A whole word, optionally with a Russian ending after a hyphen ("pod-ы"), but not `pod-template-hash`.
  const pattern = spellings.length
    ? new RegExp(
        `(?<![\\p{L}\\p{N}_./-])(${spellings.join('|')})(-[а-яё]{1,4})?(?![\\p{L}\\p{N}_]|[./-][\\p{L}\\p{N}])`,
        'giu',
      )
    : null
  const only = text.match(/^---\n[\s\S]*?^only:\s*(\S+)[\s\S]*?^---$/m)?.[1] ?? ''
  return { only, terms, pattern, byProse, byCode }
}

/** Marks the first occurrence of every term in each `##` section of a track page. */
export function termHints(md: any, base: string) {
  const cache = new Map<string, Glossary>()
  const glossaryFor = (track: string, lang: Lang): Glossary | null => {
    const file = glossaryFile(track, lang)
    if (!fs.existsSync(file)) return null
    const key = `${file}:${fs.statSync(file).mtimeMs}`
    if (!cache.has(key)) cache.set(key, parse(track, lang, base))
    return cache.get(key)!
  }

  md.core.ruler.push('term-hints', (state: any) => {
    const rel: string = state.env?.relativePath ?? ''
    const at = splitLang(rel)
    const page = at?.page.match(/^tracks\/([^/]+)\/(.+)\.md$/)
    if (!at || !page || page[2] === 'glossary') return
    const glossary = glossaryFor(page[1], at.lang)
    if (!glossary?.pattern) return
    if (glossary.only && !page[2].startsWith(`${glossary.only}/`)) return

    const applies = (term: Term) => !term.scope.length || term.scope.some((s) => page[2].startsWith(`${s}/`))
    const find = (map: Map<string, Spelling[]>, word: string) =>
      map.get(word.toLowerCase())?.find((s) => (!s.exact || s.exact === word) && applies(s.term))?.term
    let seen = new Set<string>()
    const html = (content: string) => Object.assign(new state.Token('html_inline', '', 0), { content })
    const text = (content: string) => Object.assign(new state.Token('text', '', 0), { content })
    const open = (term: Term) =>
      html(`<span class="term" data-term="${term.id}" role="button" tabindex="0">`)

    for (let i = 0; i < state.tokens.length; i++) {
      const block = state.tokens[i]
      if (block.type === 'heading_open') {
        if (block.tag === 'h2') seen = new Set()
        i++ // never mark headings: their text becomes the anchor and the outline
        continue
      }
      if (block.type !== 'inline') continue
      let inLink = 0
      const out: any[] = []
      for (const token of block.children) {
        if (token.type === 'link_open') inLink++
        if (token.type === 'link_close') inLink--
        if (!inLink && token.type === 'code_inline') {
          const plain = token.content.replace(/\(\)$/, '')
          const term = find(glossary.byCode, plain) ?? find(glossary.byCode, plain.replace(/<.*>$/, ''))
          if (term && !seen.has(term.id)) {
            seen.add(term.id)
            out.push(open(term), token, html('</span>'))
            continue
          }
        }
        if (!inLink && token.type === 'text') {
          let done = 0
          for (const m of token.content.matchAll(glossary.pattern)) {
            const term = find(glossary.byProse, m[1])
            if (!term || seen.has(term.id)) continue
            seen.add(term.id)
            out.push(text(token.content.slice(done, m.index)), open(term), text(m[0]), html('</span>'))
            done = m.index + m[0].length
          }
          if (done) {
            out.push(text(token.content.slice(done)))
            continue
          }
        }
        out.push(token)
      }
      block.children = out
    }
  })
}

/** `virtual:glossary` — loaders of the definitions: a track's file is fetched when a term is first opened. */
export function glossaryModule(base: string, langs: string[]) {
  const id = 'virtual:glossary'
  return {
    name: 'glossary-module',
    resolveId: (source: string) => (source === id || source.startsWith(`${id}/`) ? '\0' + source : null),
    load(this: any, source: string) {
      if (source === '\0' + id) {
        const loaders = glossaryTracks().flatMap((track) =>
          langs.map((lang) => `  '${lang}/${track}': () => import('${id}/${lang}/${track}'),`),
        )
        return `export default {\n${loaders.join('\n')}\n}`
      }
      if (!source.startsWith(`\0${id}/`)) return null
      const [lang, track] = source.slice(id.length + 2).split('/')
      this.addWatchFile(glossaryFile(track, lang as Lang))
      const terms = parse(track, lang as Lang, base).terms
      return `export default ${JSON.stringify(Object.fromEntries(terms.map((t) => [t.id, { title: t.title, html: t.html }])))}`
    },
  }
}
