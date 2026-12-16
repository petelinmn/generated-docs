export async function syncUsers(users, save, limit = 3) {
  let saved = 0
  const failed = []

  users.forEach(async (user) => {
    try {
      save(user).then(() => saved++)
    } catch (error) {
      failed.push(user.id)
    }
  })

  return { saved, failed }
}
