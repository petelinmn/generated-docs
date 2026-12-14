// Paragraph translations. Every page exists in two languages with the same structure, so the
// translation of a paragraph is the paragraph with the same number on the other language's page.
// The build only numbers the paragraphs; theme/ParagraphTranslation.vue does the rest.
import fs from 'node:fs'

// Headings, fences and paragraphs in order. If two versions of a page differ here, numbers would
// point at unrelated paragraphs, so such a page gets no translations at all.
function outline(tokens: any[]) {
  const blocks: { key: string; text: string; token?: any }[] = []
  tokens.forEach((token, i) => {
    if (token.type === 'heading_open') blocks.push({ key: token.tag, text: '' })
    else if (token.type === 'fence') blocks.push({ key: 'code', text: '' })
    // paragraphs of tight lists are hidden: there is no <p> to mark
    else if (token.type === 'paragraph_open' && !token.hidden) {
      blocks.push({ key: `p${token.level}`, text: tokens[i + 1].content, token })
    }
  })
  return blocks
}

/** Sets `data-tr="N"` on the paragraphs that have a counterpart in the other language. */
export function paragraphNumbers(md: any, sourceOf: (relativePath: string) => string | null) {
  // runs before term hints, which change the inline tokens
  md.core.ruler.push('paragraph-numbers', (state: any) => {
    const source = sourceOf(state.env?.relativePath ?? '')
    const lang = source?.match(/\.(ru|en)\.md$/)?.[1]
    if (!source || !lang) return
    const other = source.replace(/\.(ru|en)\.md$/, lang === 'ru' ? '.en.md' : '.ru.md')
    if (!fs.existsSync(other)) return
    const text = fs.readFileSync(other, 'utf8').replace(/\r\n/g, '\n').replace(/^---\n[\s\S]*?\n---\n/, '')
    const own = outline(state.tokens)
    // an empty env: the rules above skip this nested parse
    const theirs = outline(md.parse(text, {}))
    if (own.length !== theirs.length || own.some((b, i) => b.key !== theirs[i].key)) return
    let n = 0
    own.forEach((block, i) => {
      if (!block.token) return
      // the language switcher, the level navigation and paragraphs equal in both languages need no translation
      if (block.text !== theirs[i].text && !/^(🌐|\*\*(Уровни|Levels):)/.test(block.text)) block.token.attrSet('data-tr', String(n))
      n++
    })
  })
}
