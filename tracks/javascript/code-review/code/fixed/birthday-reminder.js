export function addDays(date, days) {
  const result = new Date(`${date}T00:00:00Z`)
  result.setUTCDate(result.getUTCDate() + days)
  return result.toISOString().slice(0, 10)
}

export function isDue(date, today) {
  return date <= today
}

export function parseId(text) {
  const id = Number(text)
  if (!Number.isInteger(id) || id <= 0) {
    throw new Error('bad id')
  }
  return id
}
