const STATUSES = ['new', 'paid', 'shipped', 'cancelled'] as const

export type Status = (typeof STATUSES)[number]

const LABELS: Record<Status, string> = {
  new: 'New',
  paid: 'Paid',
  shipped: 'Shipped',
  cancelled: 'Cancelled',
}

const CANCELLABLE: readonly Status[] = ['new', 'paid']

export function label(status: Status): string {
  return LABELS[status]
}

export function canCancel(status: Status): boolean {
  return CANCELLABLE.includes(status)
}

export function parseStatus(text: string): Status {
  const status = STATUSES.find((s) => s === text)
  if (status === undefined) {
    throw new Error(`unknown status: ${text}`)
  }
  return status
}
