import { exhaustMap, Observable, retry, takeWhile, timer } from 'rxjs';

export function pollStatus(check: () => Observable<string>): Observable<string> {
  return timer(0, 1000).pipe(
    exhaustMap(() => check().pipe(retry({ count: 3, delay: 2000 }))),
    takeWhile((status) => status !== 'done', true),
  );
}
