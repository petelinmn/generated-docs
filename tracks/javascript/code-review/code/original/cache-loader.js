export function createCache(load, { ttl = 1000, max = 100, now = Date.now } = {}) {
  const entries = {}

  return async function get(key) {
    const entry = entries[key]
    if (entry && entry.value && now() - entry.time < ttl) {
      return entry.value
    }

    const value = await load(key)
    entries[key] = { value, time: now() }

    if (Object.keys(entries).length > max) {
      delete entries[0]
    }
    return value
  }
}
