const NAME = /^[a-zA-Z0-9_]{3,16}$/
const BANNED = ['root', 'admin', 'sys.op']
const ENTITIES = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }

export function isValidName(name) {
  return typeof name === 'string' && NAME.test(name)
}

export function findBanned(name) {
  const lower = name.toLowerCase()
  return BANNED.some((word) => lower.includes(word))
}

export function welcome(name) {
  return `<h1>Welcome, ${name.replace(/[&<>"']/g, (c) => ENTITIES[c])}!</h1>`
}
