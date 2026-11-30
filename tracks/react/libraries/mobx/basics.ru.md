---
title: "MobX: базовая теория"
lang: ru
track: react
kind: library
doc: basics
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# MobX: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние](../../modules/03-state-and-events/basics.ru.md), классы JavaScript · **Время:** ~3 ч

## Зачем это нужно

MobX делает обычные объекты **наблюдаемыми** (observable): тот, кто прочитал значение, автоматически подписывается на него и обновляется при изменении. Не нужно писать селекторы и зависимости вручную.

Понятия: `observable` — данные; `computed` — вычисляемое из них; `action` — изменение; реакция (reaction) — побочный эффект, в том числе рендер компонента.

```mermaid
flowchart LR
  A["action"] --> O["observable"]
  O --> C["computed"]
  O --> R["reaction / observer"]
  C --> R
```

## Установка и первое хранилище

```bash
npm install mobx mobx-react-lite
```

```ts
import { autorun, makeAutoObservable, runInAction } from 'mobx';

class Cart {
  items: { title: string; price: number; qty: number }[] = [];
  constructor() { makeAutoObservable(this); }
  get total() { return this.items.reduce((s, i) => s + i.price * i.qty, 0); }
  add(title: string, price: number) { this.items.push({ title, price, qty: 1 }); }
}

const cart = new Cart();
const dispose = autorun(() => console.log('total', cart.total));
cart.add('pen', 2);
runInAction(() => { cart.items[0].qty = 3; });
runInAction(() => { cart.items[0].title = 'ink'; });
runInAction(() => { cart.add('a', 1); cart.add('b', 1); });
dispose();
cart.add('c', 100);
console.log('after dispose', cart.total);
```

```text
total 0
total 2
total 6
total 8
after dispose 108
```

- `makeAutoObservable` делает поля observable, геттеры — computed, методы — actions.
- `autorun` выполняется сразу и снова при изменении прочитанного.
- Смена `title` ничего не напечатала: `total` его не читает.
- Два изменения в одном action дали **один** запуск (`8`, а не `7` и `8`).
- После `dispose` реакция отключена.

## React

Оберните компонент в `observer`, и он перерендерится, когда изменится прочитанное:

```tsx
import { observer } from 'mobx-react-lite';

const cart = new Cart();
const Total = observer(() => <p>total {cart.total}</p>);

function App() {
  return <><Total /><button onClick={() => cart.add('x', 5)}>add</button></>;
}
```

После клика обновится только `Total`: `App` не читает данные и не рендерится заново. Компонент **без** `observer` покажет старое значение.

## Ошибки новичка

- ❌ Забыть `observer` → ✅ оборачивать каждый компонент, читающий observable.
- ❌ Менять данные вне action → ✅ методы хранилища или `runInAction`.
- ❌ Не вызывать функцию отключения `autorun` → ✅ вызывать при очистке.

## Связанные материалы

- [Redux Toolkit](../redux/overview.ru.md)
- [Эффекты и очистка](../../modules/06-effects/overview.ru.md)

## Источники

- [MobX API](https://mobx.js.org/api.html)
- [React integration](https://mobx.js.org/react-integration.html)
