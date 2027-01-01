// The build keeps every page in memory several times over: the parsed Vue component of each page stays in
// the cache of the Vue plugin, and the code of every written file stays in the build result. With thousands
// of pages that is more than a GitHub runner has, and the runner dies. Nothing of this is read again
// during a build, so it is dropped as soon as it has been used.
import * as sfc from 'vue/compiler-sfc'
import type { Plugin } from 'vitepress'

const isPage = (file?: string) => !!file?.endsWith('.md')
const parsed = new Map<string, any[]>() // page file -> objects made by the compiler
let building = false // `docs:dev` reads the components again, so there they stay

const remember = (file: string, value: any) => {
  if (!building || !isPage(file)) return
  const list = parsed.get(file)
  if (list) list.push(value)
  else parsed.set(file, [value])
}

/** The Vue compiler that remembers what it has made for the pages. */
export const compiler = {
  ...sfc,
  parse(source: string, options: any) {
    const result = sfc.parse(source, options)
    remember(options?.filename, result.descriptor)
    return result
  },
  compileScript(descriptor: any, options: any) {
    const script = sfc.compileScript(descriptor, options)
    remember(descriptor.filename, script)
    return script
  },
}

export function releaseMemory(): Plugin {
  return {
    name: 'release-memory',
    apply: 'build',
    enforce: 'post',
    configResolved() {
      building = true
    },
    transform(_code, id) {
      const values = parsed.get(id)
      if (!values) return null
      parsed.delete(id)
      // The compiler's own cache would hand the emptied objects to the server build.
      sfc.parseCache.clear()
      for (const value of values) {
        for (const key of ['source', 'template', 'script', 'scriptSetup', 'content', 'loc', 'map', 'scriptAst', 'scriptSetupAst']) {
          if (key in value) value[key] = null
        }
      }
      return null
    },
    writeBundle: {
      order: 'post',
      sequential: true,
      handler(_options, bundle) {
        // The names and the imports of the chunks are still needed to render the pages.
        for (const file of Object.values(bundle)) {
          if (file.type !== 'chunk' || !isPage(file.facadeModuleId ?? undefined)) continue
          file.code = ''
          file.map = null
          file.modules = {}
        }
      },
    },
  }
}
