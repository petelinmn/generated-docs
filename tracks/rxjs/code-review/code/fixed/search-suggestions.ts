import { catchError, debounceTime, distinctUntilChanged, filter, map, Observable, of, switchMap } from 'rxjs';

export function suggestions(
  query$: Observable<string>,
  search: (query: string) => Observable<string[]>,
): Observable<string[]> {
  return query$.pipe(
    map((query) => query.trim()),
    debounceTime(300),
    distinctUntilChanged(),
    filter((query) => query.length >= 2),
    switchMap((query) => search(query).pipe(catchError(() => of([] as string[])))),
  );
}
