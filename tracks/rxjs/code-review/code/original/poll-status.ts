import { interval, Observable, retry, switchMap, takeWhile } from 'rxjs';

export function pollStatus(check: () => Observable<string>): Observable<string> {
  return interval(1000).pipe(
    switchMap(() => check()),
    takeWhile((status) => status !== 'done'),
    retry(3),
  );
}
