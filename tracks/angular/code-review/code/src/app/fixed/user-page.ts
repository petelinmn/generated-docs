import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { catchError, map, Observable, of, startWith, switchMap } from 'rxjs';
import { User, UserApi } from '../shared/contracts';

type State = { status: 'loading' } | { status: 'ready'; user: User } | { status: 'error' };

@Component({
  selector: 'app-user-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @let current = state();
    @if (current.status === 'ready') {
      <h1>{{ current.user.name }}</h1>
    } @else if (current.status === 'error') {
      <h1>Not found</h1>
    } @else {
      <h1>Loading…</h1>
    }
  `,
})
export class UserPage {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(UserApi);

  readonly state = toSignal(
    this.route.paramMap.pipe(
      map((params) => Number(params.get('id'))),
      switchMap((id): Observable<State> =>
        this.api.get(id).pipe(
          map((user): State => ({ status: 'ready', user })),
          catchError(() => of<State>({ status: 'error' })),
          startWith<State>({ status: 'loading' }),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as State },
  );
}
