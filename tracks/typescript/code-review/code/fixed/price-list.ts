export enum Level {
  Basic,
  Silver,
  Gold,
}

export function price(list: Record<string, number>, sku: string, discount?: number): number {
  if (!Object.hasOwn(list, sku)) {
    throw new Error(`unknown sku: ${sku}`)
  }
  const base = list[sku]!
  const percent = discount ?? 5
  return Math.round(base - (base * percent) / 100)
}

export function describe(level?: Level): string {
  if (level === undefined) {
    return 'guest'
  }
  return Level[level]!
}
