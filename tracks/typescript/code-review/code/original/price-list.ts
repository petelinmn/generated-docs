export enum Level {
  Basic,
  Silver,
  Gold,
}

export function price(list: Record<string, number>, sku: string, discount?: number): number {
  const base = list[sku]
  const percent = discount || 5
  return base - (base * percent) / 100
}

export function describe(level?: Level): string {
  if (!level) {
    return 'guest'
  }
  return Level[level]
}
