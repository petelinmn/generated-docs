export function cartTotal(items, discount) {
  const percent = discount ?? 10
  const cost = (item) => Number(item.price) * Number(item.quantity)

  const total = items.reduce((sum, item) => sum + cost(item), 0)
  const lines = items.toSorted((a, b) => cost(b) - cost(a))

  return { total: Math.round(total - (total * percent) / 100), lines }
}

export function addShipping(price, shipping) {
  return Number(price) + Number(shipping)
}
