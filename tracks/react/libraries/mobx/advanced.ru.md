---
title: "MobX: продвинутая теория"
lang: ru
track: react
kind: library
doc: advanced
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Класс `Cart` — из [базовой теории](basics.ru.md).

## Что именно отслеживается

MobX отслеживает **чтение свойства** во время выполнения реакции, а не переменную:

```ts
const store = makeAutoObservable({ user: { name: 'Ann' } });
const log: string[] = [];
const name = store.user.name;                       // read outside any reaction
autorun(() => log.push('d1 ' + name));
autorun(() => log.push('d2 ' + store.user.name));
const user = store.user;
autorun(() => log.push('d3 ' + user.name));
runInAction(() => { store.user.name = 'Ben'; });
runInAction(() => { store.user = { name: 'Cid' }; });
console.log(log);
```

```text
[ 'd1 Ann', 'd2 Ann', 'd3 Ann', 'd2 Ben', 'd3 Ben', 'd2 Cid' ]
```

- `d1` скопировал строку заранее и не обновится никогда.
- `d3` держит старый объект и не видит замены `user`.
- `d2` читает всю цепочку внутри реакции — только он надёжен.

Зависимости динамические: считаются те, что прочитаны при последнем запуске. Чтение внутри `setTimeout` или после `await` не отслеживается.

## Действия и строгий режим

По умолчанию `enforceActions: 'observed'`: изменение **наблюдаемого** значения вне action даёт предупреждение, но значение всё равно меняется. После `await` код уже вне action:

```ts
class Users {
  names: string[] = [];
  loading = false;
  constructor() { makeAutoObservable(this); }
  async load() {
    this.loading = true;               // inside the action
    const data = await fetchNames();
    runInAction(() => {                // required after await
      this.names = data;
      this.loading = false;
    });
  }
}
```

Альтернатива — `flow`: генератор вместо `async`, с поддержкой отмены.

```ts
import { flowResult, makeAutoObservable, reaction, when } from 'mobx';

const s = makeAutoObservable({
  n: 0, status: 'idle',
  *load() { this.status = 'loading'; const v: number = yield Promise.resolve(5); this.n = v; this.status = 'done'; },
});
const seen: string[] = [];
const stop = reaction(() => s.n > 3, (big, prev) => seen.push(`big ${prev}->${big}`));
const done = when(() => s.status === 'done').then(() => seen.push('done'));
const p = flowResult(s.load());
console.log(s.status);
await p; await done;
console.log(s.status, s.n, seen);
stop();

const again = flowResult(s.load()) as any;
again.cancel();
await again.catch((e: Error) => console.log('cancel', e.message, s.status));
```

```text
loading
done 5 [ 'big false->true', 'done' ]
cancel FLOW_CANCELLED loading
```

Отмена не откатывает уже сделанное: статус остался `loading`.

| Реакция | Когда |
|---|---|
| `autorun(effect)` | сразу и при каждом изменении прочитанного |
| `reaction(data, effect)` | только когда изменился результат `data` |
| `when(cond, effect)` / `await when(cond)` | один раз, когда условие стало истинным |

## Computed

Наблюдаемое computed кэшируется; ненаблюдаемое считается при каждом чтении:

```ts
let n = 0;
const s = makeAutoObservable({ a: 1, get double() { n++; return this.a * 2; } });
s.double; s.double;
console.log('unobserved', n);        // unobserved 2
n = 0;
const d = autorun(() => s.double);
s.double; s.double;
console.log('observed', n);          // observed 1
d();
```

## Локальное хранилище и context

```tsx
const Counter = observer(() => {
  const s = useLocalObservable(() => ({ n: 0, inc() { this.n++; } }));
  return <button onClick={s.inc}>n {s.n}</button>;
});

const CartContext = createContext<Cart | null>(null);
const Items = observer(() => {
  const cart = useContext(CartContext)!;
  return <p>items {cart.items.length}</p>;
});
```

Context передаёт **ссылку** на хранилище, которая не меняется, а обновления доставляет `observer`.

## Лучшие практики

- Передавайте объект и читайте свойство как можно ниже по дереву.
- Производное — через `computed`, а не копии в состоянии.
- Хранилища по доменам, объединённые в корневое и поданные через context.
- Реакции с побочными эффектами отключайте.

## Частые ошибки

- ❌ `const { total } = cart` в начале модуля → ✅ читать внутри компонента-observer.
- ❌ Изменения после `await` без `runInAction`.
- ❌ `useEffect` для вычислений, которые должны быть `computed`.

## Сравнение

[Redux](../redux/overview.ru.md) требует явных действий и селекторов и даёт журнал изменений; MobX пишется короче и точнее подписывается, но поток изменений менее явный.

## Связанные материалы

- [Производительность рендера](../../modules/11-performance/overview.ru.md)
- [Context](../../modules/08-context-and-reducers/overview.ru.md)

## Источники

- [React integration](https://mobx.js.org/react-integration.html)
- [Configuration](https://mobx.js.org/configuration.html)
- [MobX API](https://mobx.js.org/api.html)
