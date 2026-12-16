export interface Store {
  get(id: string): Promise<number | undefined>
  set(id: string, balance: number): Promise<void>
}

const queues = new WeakMap<Store, Promise<unknown>>()

export function transfer(store: Store, from: string, to: string, amount: number): Promise<boolean> {
  const run = async (): Promise<boolean> => {
    if (!Number.isSafeInteger(amount) || amount <= 0) {
      throw new RangeError(`invalid amount: ${amount}`)
    }
    const source = await store.get(from)
    const target = await store.get(to)
    if (source === undefined || target === undefined) {
      throw new Error('unknown account')
    }
    if (source < amount) return false
    if (from === to) return true

    await store.set(from, source - amount)
    try {
      await store.set(to, target + amount)
    } catch (error) {
      await store.set(from, source)
      throw error
    }
    return true
  }

  // One transfer at a time per store; a failure does not block the queue.
  const result = (queues.get(store) ?? Promise.resolve()).then(run, run)
  queues.set(store, result.catch(() => {}))
  return result
}
