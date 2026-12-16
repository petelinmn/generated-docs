const NAME = /[a-zA-Z0-9_]{3,16}/g
const BANNED = ['root', 'admin', 'sys.op']

export function isValidName(name) {
  return NAME.test(name)
}

export function findBanned(name) {
  return BANNED.some((word) => new RegExp(word).test(name))
}

export function welcome(name) {
  return `<h1>Welcome, ${name.replace('<', '&lt;')}!</h1>`
}
