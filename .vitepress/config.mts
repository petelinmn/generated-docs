import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vitepress'
import { withMermaid } from 'vitepress-plugin-mermaid'
import { glossaryModule, glossaryScopes, termHints } from './glossary.mts'
import { groupTracks, parentTrack, umbrellaOf } from './groups.mts'
import { isHomePage, trackCards, trackIcon, trackIconUrl } from './home.mts'
import { paragraphNumbers } from './paragraphs.mts'
import { localeSearchIndex } from './search.mts'
import { langPrefix, listTracks, siteLang as only, splitLang, trackSidebar, trackTitle, type Lang } from './sidebar.mts'

const tracks = listTracks()

// Two published sites, one per language: the whole site does not fit into the 1 GB limit of GitHub Pages.
// `SITE_LANG=en|ru` builds one of them; without it (`docs:dev`) one site holds both languages.
const siteBases: Record<Lang, string> = { en: '/generated-docs/', ru: '/generated-docs-ru/' }
if (only && !(only in siteBases)) throw new Error(`SITE_LANG must be en or ru, not ${only}`)
const langs: Lang[] = only ? [only] : ['ru', 'en']
const base = process.env.DOCS_BASE ?? siteBases[only ?? 'en']
// The other language's site. Both are on one origin, so they share localStorage and can fetch each other.
const origin = process.env.SITE_ORIGIN ?? 'https://petelinmn.github.io'
const other: Lang | undefined = only === 'en' ? 'ru' : only === 'ru' ? 'en' : undefined
const otherSite = other && { lang: other, base: siteBases[other], url: origin + siteBases[other] }

// `tracks/x/name.md` (rewritten page path, under ru/ or en/ when both languages are built) ->
// `tracks/x/name.ru.md` (file in the repo)
function originalSource(rel: string): string | null {
  if (rel === 'progress.md') return 'PROGRESS.md'
  const at = splitLang(rel)
  if (at?.page === 'index.md') return `README.${at.lang}.md`
  const doc = at?.page.match(/^(tracks\/.*)\.md$/)
  if (doc) return `${doc[1]}.${at!.lang}.md`
  return rel === 'index.md' ? 'README.md' : null
}

const repoUrl = 'https://github.com/petelinmn/generated-docs'
const repoRoot = path.resolve(import.meta.dirname, '..')

// Relative markdown link (resolved against the repo directory of the current file) -> site URL.
// VitePress adds `base` to absolute links itself. Anything that is not a published page
// (CLAUDE.md, code/, src/, tools/) points to GitHub.
function siteUrl(href: string, dir: string): string | null {
  const m = href.match(/^([^#?]*)(#.*)?$/)
  if (!m || !m[1] || /^[a-z][a-z0-9+.-]*:/i.test(m[1]) || m[1].startsWith('/')) return null
  const resolved = path.posix.normalize(path.posix.join(dir, m[1])).replace(/\/$/, '')
  const hash = m[2] ?? ''
  if (resolved === 'PROGRESS.md') return `/progress${hash}`
  if (resolved === 'README.md') return `/${hash}`
  const lang = resolved.match(/^README\.(ru|en)\.md$/)
  if (lang) return pageUrl(lang[1] as Lang, hash)
  const doc = resolved.match(/^(tracks\/.*)\.(ru|en)\.md$/)
  if (doc && !/\/(notes|review)\.(ru|en)\.md$/.test(resolved)) return pageUrl(doc[2] as Lang, `${doc[1]}${hash}`)
  const full = path.join(repoRoot, resolved)
  if (fs.existsSync(full)) {
    return `${repoUrl}/${fs.statSync(full).isDirectory() ? 'tree' : 'blob'}/main/${resolved}`
  }
  return null
}

// A page of this site, or of the other one when its language is not built here.
const pageUrl = (lang: Lang, page: string) => (lang === other ? otherSite!.url + page : `${langPrefix(lang)}/${page}`)

// A link to a markdown file that does not exist yet (a planned material in a roadmap, README or PROGRESS).
// Such links are rendered red on the site (see theme/custom.css).
function isPlanned(href: string, dir: string): boolean {
  const m = href.match(/^([^#?]*)/)
  if (!m || !m[1] || /^[a-z][a-z0-9+.-]*:/i.test(m[1]) || m[1].startsWith('/')) return false
  const resolved = path.posix.normalize(path.posix.join(dir, m[1]))
  return /\.md$/.test(resolved) && !resolved.startsWith('..') && !fs.existsSync(path.join(repoRoot, resolved))
}

const escapeHtml = (s: string) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')

// Review comments refer to line numbers, so the code under review is numbered. Snippets inside the
// spoilers are not. The flag is added here: in the markdown it would break highlighting on GitHub.
function reviewLineNumbers(md: any) {
  const codeFences = ['csharp', 'python', 'javascript', 'typescript', 'tsx', 'go', 'rust', 'sql', 'yaml', 'dockerfile']
  md.core.ruler.push('review-line-numbers', (state: any) => {
    if (!/\/code-review\/\d/.test(state.env?.relativePath ?? '')) return
    for (const token of state.tokens) {
      if (token.type === 'html_block' && token.content.startsWith('<details')) return
      if (token.type === 'fence' && codeFences.includes(token.info)) token.info += ':line-numbers'
    }
  })
}

// Markdown is not parsed inside a raw HTML line like `<details><summary>…</summary>`, so
// `Foo<T>` in backticks would reach Vue as an unclosed <T> tag. Turn code spans into <code>.
function summaryCodeSpans() {
  return {
    name: 'summary-code-spans',
    enforce: 'pre' as const,
    transform(code: string, id: string) {
      if (!id.endsWith('.md')) return null
      let changed = false
      const out = code.replace(/^.*<summary>.*<\/summary>.*$/gm, (line) => {
        const fixed = line.replace(/`([^`]+)`/g, (_m, c) => `<code v-pre>${escapeHtml(c)}</code>`)
        if (fixed !== line) changed = true
        return fixed
      })
      return changed ? { code: out, map: null } : null
    },
  }
}

function localeThemeConfig(lang: Lang) {
  const sidebar: Record<string, any> = {}
  for (const t of tracks) sidebar[`${langPrefix(lang)}/tracks/${t}/`] = trackSidebar(t, lang)
  const parents = Object.fromEntries(tracks.flatMap((t) => {
    const p = parentTrack[t]
    if (p) return [[t, { title: trackTitle(p, lang), link: `${langPrefix(lang)}/tracks/${p}/overview` }]]
    const umbrella = umbrellaOf(t)
    return umbrella ? [[t, { title: umbrella }]] : []
  }))
  return {
    nav: [
      { text: lang === 'ru' ? 'Треки' : 'Tracks', items: groupTracks(tracks, lang).map((g) => ({
        text: g.title,
        // The menu renders `text` as HTML.
        items: g.tracks.map((t) => {
          const label = trackIcon(t, base, 'small') + escapeHtml(trackTitle(t, lang))
          return { text: parentTrack[t] ? `<span class="nav-child">${label}</span>` : label, link: `${langPrefix(lang)}/tracks/${t}/overview` }
        }),
      })) },
      { text: lang === 'ru' ? 'Прогресс' : 'Progress', link: '/progress' },
    ],
    sidebar,
    trackParents: parents,
    trackTitles: Object.fromEntries(tracks.map((t) => [t, trackTitle(t, lang)])),
    trackIcons: Object.fromEntries(tracks.map((t) => [t, trackIconUrl(t, base)])),
    outline: { level: [2, 3], label: lang === 'ru' ? 'На этой странице' : 'On this page' },
    docFooter: lang === 'ru' ? { prev: 'Назад', next: 'Дальше' } : { prev: 'Previous', next: 'Next' },
    darkModeSwitchLabel: lang === 'ru' ? 'Тема' : 'Theme',
    sidebarMenuLabel: lang === 'ru' ? 'Меню' : 'Menu',
    returnToTopLabel: lang === 'ru' ? 'Наверх' : 'Back to top',
    langMenuLabel: lang === 'ru' ? 'Язык' : 'Language',
  }
}

// Files `name.ru.md` / `name.en.md` live side by side in the repo. A single-language site serves them without
// the suffix; with both languages they go to the /ru/ and /en/ trees.
const rewrites: Record<string, string> = only
  ? {
      [`README.${only}.md`]: 'index.md',
      'PROGRESS.md': 'progress.md',
      [`tracks/:path*/:name.${only}.md`]: 'tracks/:path*/:name.md',
    }
  : {
      'README.ru.md': 'ru/index.md',
      'README.en.md': 'en/index.md',
      'README.md': 'index.md',
      'PROGRESS.md': 'progress.md',
      'tracks/:path*/:name.ru.md': 'ru/tracks/:path*/:name.md',
      'tracks/:path*/:name.en.md': 'en/tracks/:path*/:name.md',
    }

// Addresses that had a language folder before: the site's own, and on the main site also the Russian ones
// from the time of the single site. They all end up on the 404 page, which runs the same script.
const oldAddresses = only
  ? [[`${base}${only}/`, base], ...(only === 'en' ? [[`${base}ru/`, otherSite!.url]] : [])]
  : []

export default withMermaid(
  defineConfig({
    title: 'Generated Docs',
    description: 'Knowledge base for learning technologies / База знаний для изучения технологий',
    base,
    ...(only && { lang: only }),
    head: [
      ['link', { rel: 'icon', type: 'image/svg+xml', href: `${base}favicon.svg` }],
      ...(oldAddresses.length
        ? [['script', {}, `for (const [from, to] of ${JSON.stringify(oldAddresses)}) if (location.pathname.startsWith(from)) location.replace(to + location.pathname.slice(from.length) + location.search + location.hash)`] as [string, Record<string, string>, string]]
        : []),
    ],
    // Keep site data (all sidebars, page hashes) in one shared script instead of every HTML file:
    // without this the site exceeds the 1 GB GitHub Pages limit.
    metaChunk: true,
    cleanUrls: true,
    lastUpdated: false,
    // Roadmaps intentionally link to materials that are not created yet; code/ and src/ are folders.
    // Real broken links are caught by tools/check-docs.ps1.
    ignoreDeadLinks: true,
    srcExclude: [
      '.claude/**',
      '_templates/**',
      'tools/**',
      'node_modules/**',
      'labs/work/**',
      'labs/.venv/**',
      'CLAUDE.md',
      'PLAN.md',
      '**/notes.md',
      '**/review.md',
      'tracks/**/code/**',
      'tracks/**/projects/*/src/**',
      // the root README only chooses a language, a single-language site starts with its own one
      ...(other ? [`**/*.${other}.md`, 'README.md'] : []),
    ],
    rewrites,
    transformPageData(page) {
      // The home pages are wide: no outline on the right, room for the track cards.
      if (isHomePage(page.relativePath)) Object.assign(page.frontmatter, { aside: false, pageClass: !only && page.relativePath === 'index.md' ? 'home-page root-page' : 'home-page' })
    },
    vite: {
      // `docs:dev` only: Mermaid imports a CommonJS package, which has to be pre-bundled with it.
      optimizeDeps: { include: ['mermaid'] },
      plugins: [summaryCodeSpans(), localeSearchIndex(only), glossaryModule(base, langs)],
      resolve: {
        // Render sidebar items in the browser only, see theme/SidebarGroup.vue.
        alias: [
          {
            find: /^.*\/VPSidebarGroup\.vue$/,
            replacement: fileURLToPath(new URL('./theme/SidebarGroup.vue', import.meta.url)),
          },
        ],
      },
    },
    markdown: {
      // Same heading ids as on GitHub, so `file.md#anchor` links work both there and on the site.
      anchor: {
        slugify: (s: string) =>
          s
            .trim()
            .toLowerCase()
            .replace(/[^\p{L}\p{N}\p{M} _-]/gu, '')
            .replace(/ /g, '-'),
      },
      config(md) {
        // Links between `name.ru.md` / `name.en.md` files must point to the /ru/ and /en/ site trees.
        md.core.ruler.push('lang-links', (state) => {
          const rel: string = (state.env as any)?.relativePath ?? ''
          const source = originalSource(rel)
          if (!source) return
          const dir = path.posix.dirname(source)
          for (const block of state.tokens) {
            for (const tok of block.children ?? []) {
              if (tok.type !== 'link_open') continue
              const href = tok.attrGet('href')
              if (href && isPlanned(href, dir)) {
                tok.attrJoin('class', 'link-planned')
                tok.attrSet('title', rel.startsWith('ru/') ? 'Материал ещё не создан' : 'Not created yet')
              }
              const target = href && siteUrl(href, dir)
              if (target) tok.attrSet('href', target)
              // Same tab, and past the router, which would treat a page of the same origin as its own.
              if (otherSite && target?.startsWith(otherSite.url)) tok.attrSet('target', '_self')
            }
          }
        })
        trackCards(md, base)
        paragraphNumbers(md, originalSource)
        termHints(md, base)
        reviewLineNumbers(md)
        // `{{ … }}` in inline code (Go templates, C# interpolation) must not be treated as a Vue expression.
        const inline = md.renderer.rules.code_inline!
        md.renderer.rules.code_inline = (tokens, idx, options, env, self) =>
          inline(tokens, idx, options, env, self).replace(/^<code/, '<code v-pre')
      },
    },
    locales: Object.fromEntries(
      langs.map((l) => [only ? 'root' : l, { label: l === 'ru' ? 'Русский' : 'English', lang: l, link: `${langPrefix(l)}/`, themeConfig: localeThemeConfig(l) }]),
    ),
    themeConfig: {
      glossaryScopes: glossaryScopes(),
      otherSite,
      search: {
        provider: 'local',
        options: {
          locales: {
            [only === 'ru' ? 'root' : 'ru']: {
              translations: {
                button: { buttonText: 'Поиск', buttonAriaLabel: 'Поиск' },
                modal: {
                  noResultsText: 'Ничего не найдено',
                  resetButtonTitle: 'Сбросить',
                  footer: { selectText: 'выбрать', navigateText: 'перейти', closeText: 'закрыть' },
                },
              },
            },
          },
        },
      },
      logo: '/favicon.svg',
      socialLinks: [{ icon: 'github', link: 'https://github.com/petelinmn/generated-docs' }],
    },
    mermaid: {},
    mermaidPlugin: { class: 'mermaid' },
  }),
)
