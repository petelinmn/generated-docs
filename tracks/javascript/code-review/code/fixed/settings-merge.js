export const DEFAULTS = {
  theme: { color: 'blue', size: 12 },
  flags: { beta: false },
}

const isPlainObject = (value) => value !== null && typeof value === 'object' && !Array.isArray(value)

function merge(target, source) {
  for (const [key, value] of Object.entries(source)) {
    if (key === '__proto__' || key === 'constructor' || key === 'prototype') continue
    if (isPlainObject(value)) {
      target[key] = merge(isPlainObject(target[key]) ? target[key] : {}, value)
    } else {
      target[key] = value
    }
  }
  return target
}

export function buildSettings(overrides) {
  return merge(structuredClone(DEFAULTS), overrides)
}

export function isEnabled(settings, name) {
  return Object.hasOwn(settings.flags, name) && settings.flags[name] === true
}
