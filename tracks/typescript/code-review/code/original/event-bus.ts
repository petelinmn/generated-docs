export type Events = {
  login: { userId: string }
  logout: undefined
}

type Handler = (data: any) => void

export class Bus {
  private handlers: Record<string, Handler[]> = {}

  on(event: keyof Events, handler: Handler): () => void {
    const list = (this.handlers[event] ??= [])
    list.push(handler)
    return () => {
      list.splice(list.indexOf(handler), 1)
    }
  }

  emit(event: keyof Events, data?: any): void {
    this.handlers[event]?.forEach((handler) => handler(data))
  }
}
