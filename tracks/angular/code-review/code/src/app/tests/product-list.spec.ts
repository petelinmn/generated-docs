// Task 01: each problem is shown on the original code and checked on the fixed one.
import { TestBed } from '@angular/core/testing';
import { ProductList as FixedList } from '../fixed/product-list';
import { ProductList as OriginalList } from '../original/product-list';

async function render(component: typeof OriginalList | typeof FixedList) {
  const fixture = TestBed.createComponent(component);
  await fixture.whenStable();
  return fixture;
}

const items = (element: HTMLElement) => [...element.querySelectorAll('li')].map((li) => li.firstChild?.textContent?.trim());

describe('product list', () => {
  it('a push into the signal value is not noticed by the OnPush view', async () => {
    const original = await render(OriginalList);
    original.componentInstance.add('Latte');
    await original.whenStable();
    expect(items(original.nativeElement)).toEqual(['Tea', 'Coffee', 'Teapot']);

    const fixed = await render(FixedList);
    fixed.componentInstance.add('Latte');
    await fixed.whenStable();
    expect(items(fixed.nativeElement)).toEqual(['Tea', 'Coffee', 'Teapot', 'Latte']);
  });

  it('a note stays with the row position when an item is removed', async () => {
    for (const [List, expected] of [[OriginalList, 'note for Tea'], [FixedList, '']] as const) {
      const fixture = await render(List);
      (fixture.nativeElement.querySelector('.note') as HTMLInputElement).value = 'note for Tea';

      fixture.componentInstance.remove('Tea');
      await fixture.whenStable();

      expect(items(fixture.nativeElement)[0]).toBe('Coffee');
      expect((fixture.nativeElement.querySelector('.note') as HTMLInputElement).value).toBe(expected);
    }
  });

  it('the filter runs on every access from the template', async () => {
    const original = await render(OriginalList);
    const fixed = await render(FixedList);

    expect(original.componentInstance.filterRuns).toBe(2);
    expect(fixed.componentInstance.filterRuns).toBe(1);
  });

  it('the fixed list filters case-insensitively', async () => {
    const fixture = TestBed.createComponent(FixedList);
    fixture.componentRef.setInput('query', 'TEA');
    await fixture.whenStable();

    expect(items(fixture.nativeElement)).toEqual(['Tea', 'Teapot']);
    expect(fixture.nativeElement.querySelector('.count').textContent).toBe('2 shown');
  });
});
