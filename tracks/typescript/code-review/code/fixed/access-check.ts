export interface Admin {
  role: 'admin'
}

export interface Member {
  role: 'member'
  projects: string[]
}

export type User = Admin | Member

export function isUser(value: unknown): value is User {
  if (typeof value !== 'object' || value === null || !('role' in value)) {
    return false
  }
  if (value.role === 'admin') {
    return true
  }
  return (
    value.role === 'member' &&
    'projects' in value &&
    Array.isArray(value.projects) &&
    value.projects.every((p) => typeof p === 'string')
  )
}

export async function canEdit(value: unknown, project: string): Promise<boolean> {
  if (!isUser(value)) {
    return false
  }
  switch (value.role) {
    case 'admin':
      return true
    case 'member':
      return value.projects.includes(project)
  }
}
