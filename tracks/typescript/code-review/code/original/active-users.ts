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
  const all: User[] = []
  let cursor = ''

  do {
    const page = await getPage(cursor)
    all.concat(page.items)
    all.push(...page.items)
    cursor = page.next!
  } while (cursor)

  return [...new Set(all)].filter(async (user) => await isActive(user.id))
}
