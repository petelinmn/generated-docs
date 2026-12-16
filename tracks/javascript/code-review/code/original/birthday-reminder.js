export function addDays(date, days) {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return `${result.getFullYear()}-${result.getMonth()}-${result.getDate()}`
}

export function isDue(date, today) {
  return new Date(date) == new Date(today) || new Date(date) < new Date(today)
}

export function parseId(text) {
  const id = parseInt(text)
  if (id == NaN) {
    throw new Error('bad id')
  }
  return id
}
