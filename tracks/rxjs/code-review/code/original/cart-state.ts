import { Observable, scan, startWith, tap } from 'rxjs';

export type Action = { type: 'add' | 'remove'; sku: string };

const empty: string[] = [];

export function cartState(actions$: Observable<Action>, onAction: (action: Action) => void): Observable<string[]> {
  return actions$.pipe(
    tap(onAction),
    scan((items, action) => {
      if (action.type === 'add') {
        items.push(action.sku);
      } else {
        items.splice(items.indexOf(action.sku), 1);
      }
      return items;
    }, empty),
    startWith(empty),
  );
}
