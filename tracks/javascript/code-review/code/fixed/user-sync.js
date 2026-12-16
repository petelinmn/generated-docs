export async function syncUsers(users, save, limit = 3) {
  let saved = 0
  const failed = []
  const queue = users.values()

  async function worker() {
    for (const user of queue) {
      try {
        await save(user)
        saved++
      } catch {
        failed.push(user.id)
      }
    }
  }

  await Promise.all(Array.from({ length: limit }, worker))
  return { saved, failed }
}
