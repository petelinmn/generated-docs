export function memoize<This, Args extends (string | number | boolean)[], Result>(
  fn: (this: This, ...args: Args) => Promise<Result>,
): (this: This, ...args: Args) => Promise<Result> {
  const cache = new Map<string, Promise<Result>>()

  return function (this: This, ...args: Args): Promise<Result> {
    const key = JSON.stringify(args)
    let result = cache.get(key)
    if (result === undefined) {
      result = fn.apply(this, args).catch((error: unknown) => {
        cache.delete(key)
        throw error
      })
      cache.set(key, result)
    }
    return result
  }
}
