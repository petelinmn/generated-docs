export class Tracker {
  counts = new Map()

  handle = (event) => {
    this.counts.set(event.id, (this.counts.get(event.id) ?? 0) + 1)
  }

  listen(emitter) {
    emitter.on('click', this.handle)
    return () => emitter.off('click', this.handle)
  }

  top(n) {
    return [...this.counts]
      .sort((a, b) => b[1] - a[1])
      .slice(0, n)
      .map(([id]) => id)
  }
}
