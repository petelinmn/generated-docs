export interface Config {
  port: number
  debug: boolean
}

export async function loadConfig(
  read: () => Promise<string>,
  env: Record<string, string | undefined>,
): Promise<Config> {
  const debug = env.DEBUG === 'true'
  let text: string
  try {
    text = await read()
  } catch (error) {
    if ((error as NodeJS.ErrnoException).code === 'ENOENT') {
      return { port: 3000, debug }
    }
    throw error
  }
  return parse(text, debug)
}

function parse(text: string, debug: boolean): Config {
  const data: unknown = JSON.parse(text)
  const port = (data as { port?: unknown } | null)?.port ?? 3000
  if (typeof port !== 'number' || !Number.isInteger(port) || port < 1 || port > 65535) {
    throw new Error(`invalid port: ${String(port)}`)
  }
  return { port, debug }
}
