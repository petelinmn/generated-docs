export type Status = 'new' | 'paid' | 'shipped' | 'cancelled'

const LABELS: Record<string, string> = {
  new: 'New',
  paid: 'Paid',
  shipped: 'Shipped',
}

export function label(status: Status): string {
  return LABELS[status]
}

export function canCancel(status: Status): boolean {
  return status !== 'shipped'
}

export function parseStatus(text: string): Status {
  return text as Status
}
