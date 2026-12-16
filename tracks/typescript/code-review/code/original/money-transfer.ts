export interface Store {
  get(id: string): Promise<number | undefined>
  set(id: string, balance: number): Promise<void>
}

export async function transfer(store: Store, from: string, to: string, amount: number): Promise<boolean> {
  const source = (await store.get(from))!
  const target = (await store.get(to)) || 0

  if (source < amount) {
    return false
  }

  await store.set(from, source - amount)
  await store.set(to, target + amount)
  return true
}
