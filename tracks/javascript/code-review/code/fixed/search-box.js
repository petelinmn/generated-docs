export function createSearch(fetch, show, delay = 300, onError = console.error) {
  let timer
  let controller

  return function onInput(query) {
    clearTimeout(timer)
    controller?.abort()
    timer = setTimeout(async () => {
      controller = new AbortController()
      const { signal } = controller
      try {
        const response = await fetch('/search?' + new URLSearchParams({ q: query }), { signal })
        if (!response.ok) throw new Error(`HTTP ${response.status}`)
        const data = await response.json()
        if (!signal.aborted) show(data.items ?? [])
      } catch (error) {
        if (!signal.aborted) onError(error)
      }
    }, delay)
  }
}
