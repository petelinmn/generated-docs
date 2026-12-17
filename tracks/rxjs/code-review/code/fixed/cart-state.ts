import { Observable, scan, shareReplay, startWith, tap } from 'rxjs';

export type Action = { type: 'add' | 'remove'; sku: string };

export function cartState(actions$: Observable<Action>, onAction: (action: Action) => void): Observable<string[]> {
  return actions$.pipe(
    tap(onAction),
    scan((items, action) => {
      if (action.type === 'add') {
        return [...items, action.sku];
      }
      return items.includes(action.sku) ? items.filter((sku) => sku !== action.sku) : items;
    }, [] as string[]),
    startWith([] as string[]),
    shareReplay({ bufferSize: 1, refCount: true }),
  );
}
