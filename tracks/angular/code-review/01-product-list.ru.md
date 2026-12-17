---
title: "01 · Список товаров с фильтром"
lang: ru
track: angular
kind: code-review
doc: task
slug: 01-product-list
part: 1
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# 01 · Список товаров с фильтром 🟢

🌐 **Русский** · [English](01-product-list.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Компонент показывает названия товаров, отфильтрованные по входному параметру `query`. Требования:

- Показываются товары, название которых содержит `query` без учёта регистра; надпись «N shown» совпадает со списком.
- `add(name)` и `remove(name)` вызываются снаружи (из службы, а не из шаблона) и должны обновлять экран.
- У каждой строки есть поле «заметка»; набранная заметка принадлежит товару.
- Фильтрация выполняется один раз на изменение данных или запроса, а не при каждом обращении из шаблона.

## Код

`product-list.ts`:

```typescript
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
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 1 блокер, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 9 · важно · `track $index` для строк с собственным состоянием**

Angular переиспользует элементы по ключу отслеживания. С `$index` после удаления первой строки её DOM-узлы достаются второй, и набранная заметка «переезжает» к другому товару. Отслеживай по идентификатору элемента (`track name`).

**Комментарий к PR:** «`track name` вместо `$index`»

</details>

<details><summary>Проблема 2</summary>

**Строка 20 · мелочь · метод вместо `computed`**

Шаблон вызывает `filtered()` дважды (счётчик и цикл), и фильтрация выполняется дважды на каждое обновление. `computed` вычисляется лениво, один раз, и пересчитывается только при смене `names` или `query`.

**Комментарий к PR:** «`computed` вместо метода в шаблоне»

</details>

<details><summary>Проблема 3</summary>

**Строка 26 · блокер · мутация значения сигнала**

Сигнал уведомляет подписчиков только тогда, когда ему присвоено **новое** значение (`set`/`update`). `push` меняет тот же массив: шаблон с `OnPush` не узнаёт об изменении, и экран остаётся прежним, пока что-нибудь другое не вызовет проверку. Всегда создавай новый массив: `names.update(list => [...list, name])`.

**Комментарий к PR:** «Блокер: нужен `update` с новым массивом»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 29.** Здесь `names.update(...)` с `filter` возвращает новый массив — это верный способ: `remove` в оригинале не содержит ошибки, в отличие от `add`.

</details>

<details><summary>Замечания вне счёта</summary>

`add` не защищает от повторов, а в исправленном варианте повтор игнорируется: это решение стоит согласовать с требованиями. Для больших списков `@for` с `track` по идентификатору существенно дешевле.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/app/fixed/product-list.ts](code/src/app/fixed/product-list.ts), [code/src/app/tests/product-list.spec.ts](code/src/app/tests/product-list.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/product-list.spec.ts
```

</details>

<details><summary>Связанные материалы</summary>

- [03 · Сигналы](../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../modules/12-change-detection/overview.ru.md)
- [02 · Шаблоны](../modules/02-templates/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Signals](https://angular.dev/guide/signals)
- [Control flow: @for and track](https://angular.dev/guide/templates/control-flow#track-for-collection-iteration)
- [Skipping component subtrees (OnPush)](https://angular.dev/best-practices/skipping-subtrees)

</details>
