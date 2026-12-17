// Task 02: each problem is shown on the original code and checked on the fixed one.
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, ParamMap } from '@angular/router';
import { BehaviorSubject, Subject } from 'rxjs';
import { User, UserApi } from '../shared/contracts';
import { UserPage as FixedPage } from '../fixed/user-page';
import { UserPage as OriginalPage } from '../original/user-page';

class FakeApi extends UserApi {
  calls: { id: number; reply: Subject<User> }[] = [];

  override get(id: number) {
    const reply = new Subject<User>();
    this.calls.push({ id, reply });
    return reply;
  }
}

function setup() {
  const api = new FakeApi();
  const params = new BehaviorSubject<ParamMap>(convertToParamMap({ id: '1' }));
  TestBed.configureTestingModule({
    providers: [
      { provide: UserApi, useValue: api },
      {
        provide: ActivatedRoute,
        // `snapshot` is frozen at the creation; `paramMap` follows the URL
        useValue: { snapshot: { paramMap: params.value }, paramMap: params.asObservable() },
      },
    ],
  });
  return { api, params };
}

const title = (fixture: { nativeElement: HTMLElement }) => fixture.nativeElement.querySelector('h1')?.textContent;

describe('user page', () => {
  it('the original never repaints: a plain field is assigned outside the template', async () => {
    const { api } = setup();
    const fixture = TestBed.createComponent(OriginalPage);
    await fixture.whenStable();

    api.calls[0].reply.next({ id: 1, name: 'Ann' });
    await fixture.whenStable();

    expect(fixture.componentInstance.user?.name).toBe('Ann');
    expect(title(fixture)).toBe('Loading…');
  });

  it('the original reads the id once', async () => {
    const { api, params } = setup();
    const fixture = TestBed.createComponent(OriginalPage);
    await fixture.whenStable();

    params.next(convertToParamMap({ id: '2' }));
    await fixture.whenStable();

    expect(api.calls.map((c) => c.id)).toEqual([1]);
  });

  it('the fixed page follows the route and ignores a late reply', async () => {
    const { api, params } = setup();
    const fixture = TestBed.createComponent(FixedPage);
    await fixture.whenStable();
    expect(title(fixture)).toBe('Loading…');

    params.next(convertToParamMap({ id: '2' }));
    await fixture.whenStable();
    expect(api.calls.map((c) => c.id)).toEqual([1, 2]);

    api.calls[1].reply.next({ id: 2, name: 'Bob' });
    await fixture.whenStable();
    expect(title(fixture)).toBe('Bob');

    api.calls[0].reply.next({ id: 1, name: 'Ann' });
    await fixture.whenStable();
    expect(title(fixture)).toBe('Bob');
  });

  it('the fixed page reports an error and unsubscribes on destroy', async () => {
    const { api } = setup();
    const fixture = TestBed.createComponent(FixedPage);
    await fixture.whenStable();

    api.calls[0].reply.error(new Error('404'));
    await fixture.whenStable();
    expect(title(fixture)).toBe('Not found');

    TestBed.resetTestingModule();
    const second = setup();
    const other = TestBed.createComponent(FixedPage);
    await other.whenStable();
    expect(second.api.calls[0].reply.observed).toBe(true);
    other.destroy();
    expect(second.api.calls[0].reply.observed).toBe(false);
  });

  it('an error without a handler becomes an unhandled error in the original', async () => {
    vi.useFakeTimers();
    try {
      const { api } = setup();
      const fixture = TestBed.createComponent(OriginalPage);
      fixture.detectChanges();

      api.calls[0].reply.error(new Error('404'));

      expect(() => vi.runAllTimers()).toThrow('404');
    } finally {
      vi.useRealTimers();
    }
  });
});
