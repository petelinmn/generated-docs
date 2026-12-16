const cache = new Map<string, unknown>()

export function memoize<T extends Function>(fn: T): T {
  return (async (...args: any[]) => {
    const key = args.join(',')
    if (cache.has(key)) {
      return cache.get(key)
    }
    const result = await fn(...args)
    cache.set(key, result)
    return result
  }) as any
}
