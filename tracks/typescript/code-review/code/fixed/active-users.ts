export interface User {
  id: number
  name: string
}

export interface Page {
  items: User[]
  next: string | null
}

export async function activeUsers(
  getPage: (cursor: string) => Promise<Page>,
  isActive: (id: number) => Promise<boolean>,
): Promise<User[]> {
  const byId = new Map<number, User>()
  const seen = new Set<string>()
  let cursor: string | null = ''

  while (cursor !== null) {
    if (seen.has(cursor)) {
      throw new Error(`repeated cursor: ${cursor}`)
    }
    seen.add(cursor)
    const page: Page = await getPage(cursor)
    for (const user of page.items) {
      if (!byId.has(user.id)) byId.set(user.id, user)
    }
    cursor = page.next
  }

  const users = [...byId.values()]
  const active = await Promise.all(users.map((user) => isActive(user.id)))
  return users.filter((_, index) => active[index])
}
