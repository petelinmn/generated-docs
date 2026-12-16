export interface Config {
  port: number
  debug: boolean
}

export async function loadConfig(
  read: () => Promise<string>,
  env: Record<string, string | undefined>,
): Promise<Config> {
  const debug = Boolean(env.DEBUG)
  try {
    return parse(read(), debug)
  } catch (error) {
    return { port: 3000, debug }
  }
}

async function parse(text: Promise<string>, debug: boolean): Promise<Config> {
  const data = JSON.parse(await text)
  return { port: data.port || 3000, debug }
}
