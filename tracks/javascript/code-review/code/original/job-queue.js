export function createQueue({ timeout = 1000 } = {}) {
  const jobs = []
  let running = false

  async function drain() {
    running = true
    while (jobs.length > 0) {
      const { job, resolve } = jobs.shift()
      const timer = new Promise((_, reject) => setTimeout(() => reject(new Error('timeout')), timeout))
      const result = await Promise.race([job(), timer])
      resolve(result)
    }
    running = false
  }

  return function push(job) {
    return new Promise((resolve) => {
      jobs.push({ job, resolve })
      if (!running) drain()
    })
  }
}
