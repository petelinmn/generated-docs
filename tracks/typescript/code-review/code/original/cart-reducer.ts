export interface Item {
  id: string
  quantity: number
}

export interface State {
  readonly items: Item[]
}

export type Action = { type: 'add'; id: string } | { type: 'remove'; id: string } | { type: 'clear' }

export function reduce(state: State, action: Action): State {
  switch (action.type) {
    case 'add': {
      const found = state.items.find((i) => i.id === action.id)
      if (found) {
        found.quantity++
        return state
      }
      state.items.push({ id: action.id, quantity: 1 })
      return { ...state }
    }
    case 'remove': {
      state.items.splice(state.items.findIndex((i) => i.id === action.id), 1)
      return { ...state }
    }
    default:
      return state
  }
}
