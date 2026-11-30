---
title: "MobX: экспертная теория"
lang: ru
track: react
kind: library
doc: expert
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Observable-свойства сообщают системе о чтении и записи. Во время выполнения реакции (`autorun`, рендер `observer`) MobX собирает всё прочитанное и строит граф зависимостей. Запись внутри action накапливается, а реакции запускаются после завершения самого внешнего action.

## Что нового в MobX 7

| Было в MobX 6 | Стало |
|---|---|
| `observable.ref`, `.shallow`, `.struct` | `observableRef`, `observableShallow`, `observableStruct` |
| `computed.struct`, `action.bound`, `flow.bound` | `computedStruct`, `actionBound`, `flowBound` |
| `comparer.structural` | `compareStructural` |
| декораторы TypeScript experimental | только декораторы Stage 3: `@observable accessor x`, без `makeObservable(this)` |
| `useProxies`, `{ proxy: false }` | удалены, нужен `Proxy` |
| `trace` | удалён; есть `getDependencyTree`, `getObserverTree`, `spy` |
| `useLocalStore`, `useObserver`, `Provider`/`inject` | удалены; `useLocalObservable`, `observer`, context |

## Справочник

| Аннотация | Смысл |
|---|---|
| `observable` | глубоко наблюдаемое |
| `observableRef` | отслеживается только переприсваивание |
| `observableShallow` | наблюдаема коллекция, но не элементы |
| `observableStruct` | структурно равное значение игнорируется |
| `computed`, `computedStruct` | вычисляемое |
| `action`, `actionBound` | изменение; `Bound` привязывает `this` |
| `flow`, `flowBound` | асинхронный генератор с отменой |
| `false` | не аннотировать |

```ts
import { action, actionBound, autorun, isObservable, makeObservable, observable, observableRef, observableStruct, toJS } from 'mobx';

class S {
  raw = { a: 1 }; pos = { x: 0 }; list = [{ n: 1 }]; count = 0;
  constructor() {
    makeObservable(this, { raw: observableRef, pos: observableStruct, list: observable,
                           count: observable, inc: actionBound, move: action });
  }
  inc() { this.count++; }
  move(x: number) { this.pos = { x }; }
}

const s = new S();
let runs = 0;
const d = autorun(() => { s.pos; runs++; });
s.move(0); s.move(0); s.move(1);
console.log('struct runs', runs, isObservable(s.raw), isObservable(s.list[0]));
const inc = s.inc; inc();
console.log(s.count);
const copy = toJS(s.list);
console.log(isObservable(copy), copy, Array.isArray(s.list));
d();
```

```text
struct runs 2 false true
1
false [ { n: 1 } ] true
```

`configure`: `enforceActions` (`'observed'` по умолчанию, `'never'`, `'always'`), `computedRequiresReaction`, `reactionRequiresObservable`, `observableRequiresReaction`, `disableErrorBoundaries`, `isolateGlobalState` (все `false`), `safeDescriptors` (`true`), `reactionScheduler`. Предупреждения `enforceActions` появляются только в разработке и изменение не блокируют. `observableRequiresReaction` с React 19.2+ даёт много предупреждений.

`mobx-react-lite` поддерживает функциональные компоненты (`observer`, `Observer`, `useLocalObservable`, `enableStaticRendering` для SSR); `mobx-react` добавляет классовые.

## Подвохи

### Поле, добавленное после makeAutoObservable

```ts
import { isObservableProp, makeAutoObservable, observable, runInAction } from 'mobx';

const late = makeAutoObservable({} as any);
late.added = 1;
console.log(isObservableProp(late, 'added'));    // false

const dyn = observable({} as any);
runInAction(() => (dyn.x = 1));
console.log(isObservableProp(dyn, 'x'));         // true
```

### makeAutoObservable и наследование

В классе с родителем: `'makeAutoObservable' can only be used for classes that don't have a superclass`. Используйте `makeObservable` с картой аннотаций.

### Компонент без observer

Показывает значение на момент своего последнего рендера и не обновляется.

### observer и memo-потомок

Передавая потомку примитив (`<Row qty={item.qty} />`), прочитайте его в observer-родителе: тогда родитель перерендерится и передаст новое значение. Если передать объект `item`, читающий его потомок тоже должен быть `observer`.

### enforceActions не ловит ненаблюдаемое

Изменение значения, на которое никто не подписан, проходит без предупреждения.

## Компромиссы и альтернативы

| | MobX | [Redux Toolkit](../redux/overview.ru.md) | [Zustand](../zustand/overview.ru.md) |
|---|---|---|---|
| Стиль | объекты и классы | действия и редьюсеры | функции |
| Код | мало | больше | мало |
| Отладка | граф зависимостей | журнал действий | простая |
| Риск | неявные связи | шаблонный код | селекторы вручную |

## Вопросы с собеседований

**1. Как MobX узнаёт, что перерендерить?**

<details><summary>Ответ</summary>

Запоминает свойства, прочитанные во время рендера `observer`.

</details>

**2. Зачем action?**

<details><summary>Ответ</summary>

Группирует изменения: реакции видят согласованный результат один раз.

</details>

**3. `autorun` против `reaction`?**

<details><summary>Ответ</summary>

`reaction` разделяет отслеживаемые данные и эффект и не запускает эффект сразу.

</details>

**4. Что такое computed и когда кэшируется?**

<details><summary>Ответ</summary>

Производное значение; кэшируется, пока наблюдается.

</details>

**5. Подвох: почему после `await` предупреждение?**

<details><summary>Ответ</summary>

Продолжение выполняется вне action.

</details>

**6. `observableRef` — когда?**

<details><summary>Ответ</summary>

Большие неизменяемые данные, важна только замена ссылки.

</details>

**7. Почему деструктуризация ломает реактивность?**

<details><summary>Ответ</summary>

Значение читается вне реакции и копируется.

</details>

**8. Нужен ли `memo` вместе с `observer`?**

<details><summary>Ответ</summary>

Нет: `observer` сам применяет мемоизацию по props.

</details>

**9. MobX против Redux?**

<details><summary>Ответ</summary>

Мутабельная реактивность против неизменяемого состояния с явными действиями.

</details>

**10. Как отменить асинхронное действие?**

<details><summary>Ответ</summary>

`flow` и `cancel()`.

</details>

## Шпаргалка

- `makeAutoObservable(this)`; `observer`.
- После `await` — `runInAction`, либо `flow`.
- Читайте свойства внутри реакции.
- Отключайте `autorun`/`reaction`.

## Связанные материалы

- [Redux Toolkit](../redux/overview.ru.md)
- [Серверный рендеринг](../../modules/14-server-rendering/overview.ru.md)

## Источники

- [Migrating from 6 to 7](https://mobx.js.org/migrating-from-6-to-7.html)
- [Configuration](https://mobx.js.org/configuration.html)
- [MobX API](https://mobx.js.org/api.html)
