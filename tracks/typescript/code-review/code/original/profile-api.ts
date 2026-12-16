export interface Profile {
  name: string
  email?: string
  address?: { city: string }
}

export function parseProfile(json: string): Profile {
  const data: Profile = JSON.parse(json)
  return data
}

export function city(profile: Profile): string {
  return profile.address!.city
}

export function domain(profile: Profile): string | null {
  return profile.email?.split('@')[1] as string
}
