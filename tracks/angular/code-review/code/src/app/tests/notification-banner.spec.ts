// Task 03: each problem is shown on the original code and checked on the fixed one.
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { Message, MessageService } from '../shared/contracts';
import { Banner as FixedBanner } from '../fixed/notification-banner';
import { Banner as OriginalBanner } from '../original/notification-banner';

class FakeService extends MessageService {
  loads = 0;
  constructor(private readonly texts: string[]) {
    super();
  }

  override load() {
    this.loads++;
    return of<Message[]>(this.texts.map((text, index) => ({ id: index + 1, text, read: false })));
  }
}

function create<T>(component: new () => T, ...texts: string[]) {
  const service = new FakeService(texts);
  TestBed.resetTestingModule();
  TestBed.configureTestingModule({ providers: [{ provide: MessageService, useValue: service }] });
  const fixture = TestBed.createComponent(component);
  fixture.detectChanges();
  return { fixture, service };
}

const text = (fixture: { nativeElement: HTMLElement }, selector: string) => fixture.nativeElement.querySelector(selector)?.textContent;

describe('notification banner', () => {
  afterEach(() => vi.useRealTimers());

  it('the original turns a message into live markup', () => {
    const { fixture } = create(OriginalBanner, '<img src="x" class="injected">');
    expect(fixture.nativeElement.querySelectorAll('.message img.injected')).toHaveLength(1);
  });

  it('the fixed banner shows the message as text', () => {
    const { fixture } = create(FixedBanner, '<img src="x" class="injected">');
    expect(fixture.nativeElement.querySelectorAll('img')).toHaveLength(0);
    expect(text(fixture, '.message')).toBe('<img src="x" class="injected">');
  });

  it('the timer of the original outlives the component', () => {
    vi.useFakeTimers();
    const { fixture, service } = create(OriginalBanner, 'a');
    fixture.destroy();

    vi.advanceTimersByTime(90_000);

    expect(service.loads).toBe(1 + 3);
  });

  it('the fixed banner refreshes while alive and stops after destroy', () => {
    vi.useFakeTimers();
    const { fixture, service } = create(FixedBanner, 'a');
    vi.advanceTimersByTime(60_000);
    expect(service.loads).toBe(1 + 2);

    fixture.destroy();
    vi.advanceTimersByTime(90_000);
    expect(service.loads).toBe(1 + 2);
  });

  it('marking a message read mutates the object and the label does not change', async () => {
    const original = create(OriginalBanner, 'a', 'b').fixture;
    original.componentInstance.markRead(1);
    await original.whenStable();
    expect(text(original, '.unread')).toBe('Unread: 2');

    const fixed = create(FixedBanner, 'a', 'b').fixture;
    fixed.componentInstance.markRead(1);
    await fixed.whenStable();
    expect(text(fixed, '.unread')).toBe('Unread: 1');
  });
});
