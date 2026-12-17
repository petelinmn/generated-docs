import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';

@Component({
  selector: 'app-product-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <p class="count">{{ filtered().length }} shown</p>
    <ul>
      @for (name of filtered(); track name) {
        <li>{{ name }} <input class="note" /></li>
      }
    </ul>
  `,
})
export class ProductList {
  readonly query = input('');
  readonly names = signal(['Tea', 'Coffee', 'Teapot']);
  filterRuns = 0;

  readonly filtered = computed(() => {
    this.filterRuns++;
    return this.names().filter((name) => name.toLowerCase().includes(this.query().toLowerCase()));
  });

  add(name: string) {
    this.names.update((names) => (names.includes(name) ? names : [...names, name]));
  }

  remove(name: string) {
    this.names.update((names) => names.filter((n) => n !== name));
  }
}
