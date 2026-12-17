import { debounceTime, mergeMap, Observable } from 'rxjs';

export function suggestions(
  query$: Observable<string>,
  search: (query: string) => Observable<string[]>,
): Observable<string[]> {
  return query$.pipe(
    debounceTime(300),
    mergeMap((query) => search(query)),
  );
}
