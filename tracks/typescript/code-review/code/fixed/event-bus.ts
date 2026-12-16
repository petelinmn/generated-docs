export type Events = {
  login: { userId: string }
  logout: undefined
}

type Handler<K extends keyof Events> = (data: Events[K]) => void

export class Bus {
  private handlers: { [K in keyof Events]: Set<Handler<K>> } = {
    login: new Set(),
    logout: new Set(),
  }

  private readonly onError: (error: unknown) => void

  constructor(onError: (error: unknown) => void = console.error) {
    this.onError = onError
  }

  on<K extends keyof Events>(event: K, handler: Handler<K>): () => void {
    const set = this.handlers[event] as Set<Handler<K>>
    set.add(handler)
    return () => {
      set.delete(handler)
    }
  }

  emit<K extends keyof Events>(event: K, data: Events[K]): void {
    for (const handler of [...(this.handlers[event] as Set<Handler<K>>)]) {
      try {
        handler(data)
      } catch (error) {
        this.onError(error)
      }
    }
  }
}
