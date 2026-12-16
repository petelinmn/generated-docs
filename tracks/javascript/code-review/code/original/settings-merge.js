export const DEFAULTS = {
  theme: { color: 'blue', size: 12 },
  flags: { beta: false },
}

function merge(target, source) {
  for (const key in source) {
    if (typeof source[key] === 'object') {
      target[key] = merge(target[key] || {}, source[key])
    } else {
      target[key] = source[key]
    }
  }
  return target
}

export function buildSettings(overrides) {
  return merge({ ...DEFAULTS }, overrides)
}

export function isEnabled(settings, name) {
  return name in settings.flags
}
