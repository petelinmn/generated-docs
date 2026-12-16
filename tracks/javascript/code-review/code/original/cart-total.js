export function cartTotal(items, discount) {
  const percent = discount || 10

  let total = 0
  for (const i in items) {
    const item = items[i]
    total = total + item.price * item.quantity
  }

  const lines = items.sort((a, b) => a.price * a.quantity < b.price * b.quantity)

  return { total: total - (total * percent) / 100, lines }
}

export function addShipping(price, shipping) {
  return price + shipping
}
