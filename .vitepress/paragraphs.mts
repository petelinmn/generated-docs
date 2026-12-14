// Translations of blocks of text: paragraphs, headings, list items, table cells and the questions in
// <summary>. Every page exists in two languages with the same structure, so the translation of a block
// is the block with the same number on the other language's page.
// The build only numbers the blocks; theme/ParagraphTranslation.vue does the rest.
import fs from 'node:fs'

interface Block {
  key: string // what has to be the same in both languages
  text: string // empty if there is nothing to translate
  mark?: (n: number) => void
}

const summary = /<summary>(.*?)<\/summary>/g

// Two words at least: a single word, a number or a piece of code is not worth a button.
function sentence(markdown: string) {
  const text = markdown
    .replace(/`[^`]*`|<code\b.*?<\/code>/g, ' ')
    .replace(/\]\([^)]*\)/g, ']')
    .replace(/<[^>]*>/g, ' ')
  return (text.match(/\p{L}{2,}/gu)?.length ?? 0) > 1 ? text.replace(/\s+/g, ' ') : ''
}

// Headings, fences, paragraphs, table cells and summaries in order. If two versions of a page differ
// here, numbers would point at unrelated blocks, so such a page gets no translations at all.
function outline(state: any, tokens: any[]) {
  const blocks: Block[] = []
  let cards = false
  tokens.forEach((token, i) => {
    const attr = (n: number) => token.attrSet('data-tr', String(n))
    // the tables of tracks on the home pages are cards, each of them one big link
    if (token.type === 'table_open') cards = token.attrGet('class') === 'track-cards'
    else if (token.type === 'fence') blocks.push({ key: 'code', text: '' })
    else if (token.type === 'heading_open' || token.type === 'th_open' || token.type === 'td_open') {
      blocks.push({ key: token.tag, text: cards ? '' : sentence(tokens[i + 1].content), mark: attr })
    } else if (token.type === 'paragraph_open') {
      const inline = tokens[i + 1]
      // paragraphs of tight lists are hidden: there is no <p> to mark, so their content gets a <span>
      const wrap = (n: number) => {
        const html = (content: string) => Object.assign(new state.Token('html_inline', '', 0), { content })
        inline.children = [html(`<span data-tr="${n}">`), ...inline.children, html('</span>')]
      }
      blocks.push({
        key: `p${token.level}`,
        // the language switcher and the level navigation need no translation
        text: /^(🌐|\*\*(Уровни|Levels):)/.test(inline.content) ? '' : token.hidden ? sentence(inline.content) : inline.content,
        mark: token.hidden ? wrap : attr,
      })
    } else if (token.type === 'html_block') {
      Array.from(token.content.matchAll(summary) as Iterable<RegExpMatchArray>).forEach((m, at) => {
        const mark = (n: number) => {
          let seen = 0
          token.content = token.content.replace(summary, (whole: string) =>
            seen++ === at ? whole.replace('<summary>', `<summary data-tr="${n}">`) : whole,
          )
        }
        blocks.push({ key: 'summary', text: sentence(m[1]), mark })
      })
    }
  })
  return blocks
}

/** Sets `data-tr="N"` on the blocks of text that have a counterpart in the other language. */
export function paragraphNumbers(md: any, sourceOf: (relativePath: string) => string | null) {
  // runs before term hints, which change the inline tokens
  md.core.ruler.push('paragraph-numbers', (state: any) => {
    const source = sourceOf(state.env?.relativePath ?? '')
    const lang = source?.match(/\.(ru|en)\.md$/)?.[1]
    if (!source || !lang) return
    const other = source.replace(/\.(ru|en)\.md$/, lang === 'ru' ? '.en.md' : '.ru.md')
    if (!fs.existsSync(other)) return
    const text = fs.readFileSync(other, 'utf8').replace(/\r\n/g, '\n').replace(/^---\n[\s\S]*?\n---\n/, '')
    const own = outline(state, state.tokens)
    // an empty env: the rules above skip this nested parse
    const theirs = outline(state, md.parse(text, {}))
    if (own.length !== theirs.length || own.some((b, i) => b.key !== theirs[i].key)) return
    own.forEach((block, i) => {
      // nothing to translate if the block is the same in both languages
      if (block.text && block.text !== theirs[i].text) block.mark?.(i)
    })
  })
}
