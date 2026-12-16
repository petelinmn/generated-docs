export function createSearch(fetch, show, delay = 300) {
  let timer

  return function onInput(query) {
    clearTimeout(timer)
    timer = setTimeout(async () => {
      const response = await fetch('/search?q=' + query)
      const data = await response.json()
      show(data.items || [])
    }, delay)
  }
}
