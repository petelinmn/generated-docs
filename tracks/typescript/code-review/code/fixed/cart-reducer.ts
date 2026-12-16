export interface Item {
  readonly id: string
  readonly quantity: number
}

export interface State {
  readonly items: readonly Item[]
}

export type Action = { type: 'add'; id: string } | { type: 'remove'; id: string } | { type: 'clear' }

export function reduce(state: State, action: Action): State {
  switch (action.type) {
    case 'add': {
      const exists = state.items.some((i) => i.id === action.id)
      const items = exists
        ? state.items.map((i) => (i.id === action.id ? { ...i, quantity: i.quantity + 1 } : i))
        : [...state.items, { id: action.id, quantity: 1 }]
      return { ...state, items }
    }
    case 'remove': {
      const items = state.items.filter((i) => i.id !== action.id)
      return items.length === state.items.length ? state : { ...state, items }
    }
    case 'clear':
      return { ...state, items: [] }
    default: {
      const unreachable: never = action
      throw new Error(`unknown action: ${JSON.stringify(unreachable)}`)
    }
  }
}
