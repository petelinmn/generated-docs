export interface Profile {
  name: string
  email?: string
  address?: { city: string }
}

const isObject = (value: unknown): value is Record<string, unknown> =>
  typeof value === 'object' && value !== null && !Array.isArray(value)

export function parseProfile(json: string): Profile {
  const data: unknown = JSON.parse(json)
  if (!isObject(data) || typeof data.name !== 'string') {
    throw new Error('invalid profile: name')
  }
  const { name, email, address } = data
  if (email !== undefined && typeof email !== 'string') {
    throw new Error('invalid profile: email')
  }
  if (address !== undefined && (!isObject(address) || typeof address.city !== 'string')) {
    throw new Error('invalid profile: address')
  }
  return { name, email, address: address as Profile['address'] }
}

export function city(profile: Profile): string {
  return profile.address?.city ?? 'unknown'
}

export function domain(profile: Profile): string | null {
  return profile.email?.split('@')[1] ?? null
}
