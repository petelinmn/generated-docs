export interface Admin {
  role: 'admin'
}

export interface Member {
  role: 'member'
  projects: string[]
}

export type User = Admin | Member

export function isUser(value: unknown): value is User {
  return typeof value === 'object' && value !== null && 'role' in value
}

async function inProject(user: Member, project: string): Promise<boolean> {
  return user.projects.includes(project)
}

export async function canEdit(value: unknown, project: string): Promise<boolean> {
  if (!isUser(value)) {
    return false
  }
  if (value.role === 'member') {
    if (!inProject(value, project)) {
      return false
    }
  }
  return true
}
