---
title: "02 · Страница пользователя по маршруту"
lang: ru
track: angular
kind: code-review
doc: task
slug: 02-user-page
part: 2
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# 02 · Страница пользователя по маршруту 🟡

🌐 **Русский** · [English](02-user-page.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Страница `/users/:id` загружает пользователя. Служба (не меняется) и маршрутизатор настроены так, что при переходе между пользователями Angular **переиспользует тот же экземпляр компонента**:

```ts
export interface User { id: number; name: string }

export abstract class UserApi {
  abstract get(id: number): Observable<User>;
}
```

Требования:

- Пока пользователь грузится — «Loading…», затем его имя; при ошибке — «Not found».
- При переходе на другой `id` страница загружает нового пользователя, не показывая прежнего.
- Ответ на более ранний запрос не должен перекрыть ответ на более поздний.
- После удаления страницы подписок не остаётся.

## Код

`user-page.ts`:

```typescript
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { User, UserApi } from '../shared/contracts';

@Component({
  selector: 'app-user-page',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<h1>{{ user?.name ?? 'Loading…' }}</h1>`,
})
export class UserPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(UserApi);
  user?: User;

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.api.get(id).subscribe((user) => (this.user = user));
  }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 16 · блокер · `snapshot` читается один раз**

Когда маршрут меняется с `/users/1` на `/users/2`, тот же экземпляр компонента сохраняется, а `snapshot` остался прежним, поэтому `ngOnInit` второй раз не вызывается. Нужно подписаться на `route.paramMap` (или использовать входные параметры маршрута). Для замены запроса при смене параметра нужен `switchMap`: он отписывается от предыдущего, и поздний ответ не перекрывает новый.

**Комментарий к PR:** «Блокер: нужны `paramMap` и `switchMap`»

</details>

<details><summary>Проблема 2</summary>

**Строка 17 · блокер · обычное поле в компоненте `OnPush`**

Значение записывается в обычное свойство вне шаблона, а `OnPush`-компонент перерисовывается только по событию шаблона, смене входа или сигнала. Данные пришли, но экран навсегда остаётся «Loading…». Состояние должно быть сигналом (`toSignal`) либо потоком с `async`-каналом.

**Комментарий к PR:** «Блокер: данные приходят, а экран не меняется»

</details>

<details><summary>Проблема 3</summary>

**Строка 17 · важно · нет обработки ошибки**

У `subscribe` нет обработчика ошибки, поэтому сбой запроса становится необработанной ошибкой, а страница остаётся в загрузке. Нужны `catchError` и состояние «не найдено».

**Комментарий к PR:** «Обработай ошибку: `catchError`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 12.** Получение зависимости через `inject()` в инициализаторе поля — современный и правильный способ; конструктор с параметрами не нужен. Абстрактный класс `UserApi` служит токеном внедрения.

</details>

<details><summary>Замечания вне счёта</summary>

Подписка в `ngOnInit` без отписки — отдельная утечка, если поток долгоживущий; здесь запрос завершается сам, но привычка важнее. `toSignal` отписывается автоматически при уничтожении компонента.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/app/fixed/user-page.ts](code/src/app/fixed/user-page.ts), [code/src/app/tests/user-page.spec.ts](code/src/app/tests/user-page.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/user-page.spec.ts
```

</details>

<details><summary>Связанные материалы</summary>

- [07 · Маршрутизация](../modules/07-routing/overview.ru.md)
- [10 · RxJS в Angular](../modules/10-rxjs-in-angular/overview.ru.md)
- [03 · Сигналы](../modules/03-signals/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Reading route state](https://angular.dev/guide/routing/read-route-state)
- [RxJS interop: toSignal](https://angular.dev/ecosystem/rxjs-interop)
- [switchMap](https://rxjs.dev/api/operators/switchMap)

</details>
