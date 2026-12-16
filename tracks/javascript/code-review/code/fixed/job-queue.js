export function createQueue({ timeout = 1000 } = {}) {
  const jobs = []
  let running = false

  async function drain() {
    running = true
    while (jobs.length > 0) {
      const { job, resolve, reject } = jobs.shift()
      let timer
      try {
        const limit = new Promise((_, fail) => {
          timer = setTimeout(() => fail(new Error('timeout')), timeout)
        })
        resolve(await Promise.race([job(), limit]))
      } catch (error) {
        reject(error)
      } finally {
        clearTimeout(timer)
      }
    }
    running = false
  }

  return function push(job) {
    return new Promise((resolve, reject) => {
      jobs.push({ job, resolve, reject })
      if (!running) drain()
    })
  }
}
