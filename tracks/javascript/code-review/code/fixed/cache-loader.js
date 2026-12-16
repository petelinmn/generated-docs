export function createCache(load, { ttl = 1000, max = 100, now = Date.now } = {}) {
  const entries = new Map()

  return function get(key) {
    const entry = entries.get(key)
    if (entry && now() - entry.time < ttl) {
      return entry.promise
    }

    const fresh = { time: now() }
    fresh.promise = Promise.resolve()
      .then(() => load(key))
      .catch((error) => {
        if (entries.get(key) === fresh) entries.delete(key)
        throw error
      })
    entries.delete(key)
    entries.set(key, fresh)

    if (entries.size > max) {
      entries.delete(entries.keys().next().value)
    }
    return fresh.promise
  }
}
