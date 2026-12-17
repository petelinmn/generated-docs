import { ChangeDetectionStrategy, Component, input, signal } from '@angular/core';

@Component({
  selector: 'app-product-list',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <p class="count">{{ filtered().length }} shown</p>
    <ul>
      @for (name of filtered(); track $index) {
        <li>{{ name }} <input class="note" /></li>
      }
    </ul>
  `,
})
export class ProductList {
  readonly query = input('');
  readonly names = signal(['Tea', 'Coffee', 'Teapot']);
  filterRuns = 0;

  filtered() {
    this.filterRuns++;
    return this.names().filter((name) => name.toLowerCase().includes(this.query().toLowerCase()));
  }

  add(name: string) {
    this.names().push(name);
  }

  remove(name: string) {
    this.names.update((names) => names.filter((n) => n !== name));
  }
}
