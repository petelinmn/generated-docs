export class Tracker {
  counts = {}

  handle(event) {
    this.counts[event.id] = (this.counts[event.id] || 0) + 1
  }

  listen(emitter) {
    emitter.on('click', this.handle)
    return () => emitter.off('click', this.handle.bind(this))
  }

  top(n) {
    return Object.keys(this.counts)
      .sort((a, b) => this.counts[a] - this.counts[b])
      .slice(0, n)
  }
}
