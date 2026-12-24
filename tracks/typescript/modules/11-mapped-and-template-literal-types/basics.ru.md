---
title: "Отображаемые и шаблонные литеральные типы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Отображаемые и шаблонные литеральные типы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Типы сверяются помощником `Equal`/`Expect`: при несовпадении пример не скомпилируется.

## О чём этот модуль

Часто структура одного типа повторяет структуру другого: настройки и их обработчики, поля формы и их ошибки, ключи объекта и имена методов. Писать такие пары руками — значит рано или поздно получить расхождение. Отображаемые типы (mapped types) перебирают ключи объекта и строят новый тип, а шаблонные литеральные типы (template literal types) собирают строковые типы из частей. Сквозной пример — хранилище настроек магазина с обработчиками изменений. Строится на `keyof`-ограничениях из [модуля 06](../06-generics/basics.ru.md), служебных типах `Partial`/`Record`, которые сами являются отображаемыми ([модуль 09](../09-utility-types/basics.ru.md)), и условных типах ([модуль 10](../10-conditional-types/basics.ru.md)).

К концу модуля читатель умеет:

- получать ключи и типы значений через `keyof`, `T[K]` и `typeof`;
- строить объединение значений из массива `as const`;
- писать отображаемые типы с модификаторами `readonly` и `?` и переименованием ключей через `as`;
- собирать строковые типы шаблонами `` `on${...}` `` и `Capitalize`;
- понимать границу между типами и значениями.

## keyof и индексированный доступ

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface User { id: number; name: string }

type K = keyof User;                       // "id" | "name"
type V = User[keyof User];                 // string | number
type N = User["name"];                     // string
type _1 = Expect<Equal<K, "id" | "name">>;
type _2 = Expect<Equal<V, string | number>>;
type _3 = Expect<Equal<N, string>>;

const user: User = { id: 1, name: "Ann" };
const k: K = "name";
console.log(user[k]);
```

```text
Ann
```

## typeof и as const

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
const config = { host: "localhost", port: 8080, tls: false };
type Config = typeof config;
type Keys = keyof typeof config;
type _1 = Expect<Equal<Config, { host: string; port: number; tls: boolean }>>;
type _2 = Expect<Equal<Keys, "host" | "port" | "tls">>;

const roles = ["admin", "user"] as const;
type Role = (typeof roles)[number];              // "admin" | "user"
type _3 = Expect<Equal<Role, "admin" | "user">>;
const r: Role = "admin";
console.log(r, config.port);
```

```text
admin 8080
```

`typeof` берёт тип *значения*, а `as const` превращает массив в `readonly`-кортеж литералов, из которого `(typeof roles)[number]` строит объединение.

## Отображаемые типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Flags<T> = { [K in keyof T]: boolean };
interface Features { dark: string; beta: number }

type F = Flags<Features>;                  // { dark: boolean; beta: boolean }
type _1 = Expect<Equal<F, { dark: boolean; beta: boolean }>>;
const f: F = { dark: true, beta: false };
console.log(f);

type Getters<T> = { [K in keyof T]: () => T[K] };
type G = Getters<Features>;
const g: G = { dark: () => "x", beta: () => 1 };
console.log(g.beta());
```

```text
{ dark: true, beta: false }
1
```

Отображаемый тип обходит каждый ключ `K` из `keyof T` и строит новое свойство.

## Модификаторы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
interface U { id: number; name?: string; readonly tag: string }

type Mutable<T> = { -readonly [K in keyof T]: T[K] };
type Req<T> = { [K in keyof T]-?: T[K] };
type Opt<T> = { [K in keyof T]+?: T[K] };

type _1 = Expect<Equal<Mutable<U>, { id: number; name?: string; tag: string }>>;
type _2 = Expect<Equal<Req<U>, { id: number; name: string; readonly tag: string }>>;
type _3 = Expect<Equal<Opt<U>, { id?: number; name?: string; readonly tag?: string }>>;
console.log("ok");
```

```text
ok
```

Префиксы `+`/`-` добавляют или снимают модификаторы; без префикса `+` подразумевается.

## Шаблонные литеральные типы

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Greeting = `Hello, ${string}!`;
const g1: Greeting = "Hello, Ann!";

type Color = "red" | "green";
type Size = "s" | "m";
type Variant = `${Color}-${Size}`;
type _1 = Expect<Equal<Variant, "red-s" | "red-m" | "green-s" | "green-m">>;

type Event = `on${Capitalize<"click" | "hover">}`;
type _2 = Expect<Equal<Event, "onClick" | "onHover">>;
const v: Variant = "green-m";
console.log(g1, v);
```

```text
Hello, Ann! green-m
```

```ts
type Greeting = `Hello, ${string}!`;
const bad: Greeting = "Hi, Ann!";
type Variant = `${"a" | "b"}-${1 | 2}`;
const v: Variant = "a-3";
```

```text
snippet.ts(2,7): error TS2322: Type '"Hi, Ann!"' is not assignable to type '`Hello, ${string}!`'.
snippet.ts(4,7): error TS2322: Type '"a-3"' is not assignable to type '"a-1" | "a-2" | "b-1" | "b-2"'.
```

## Индексированный доступ по кортежам и массивам

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Roles = ["admin", "user", "guest"];
type R = Roles[number];                              // an element of any index
type First = Roles[0];
type Len = Roles["length"];
type _1 = Expect<Equal<R, "admin" | "user" | "guest">>;
type _2 = Expect<Equal<First, "admin">>;
type _3 = Expect<Equal<Len, 3>>;

interface Api { users: { id: number }[]; version: string }
type Item = Api["users"][number];
type _4 = Expect<Equal<Item, { id: number }>>;
console.log("ok");
```

```text
ok
```

## Аналогия: штамп по трафарету

Отображаемый тип — трафарет: берёт каждую строку исходной анкеты (ключ) и на её месте ставит новую строку по правилу — «сделать необязательной», «заменить значение на функцию» или «переименовать в onИмяChange». Шаблонный литеральный тип — набор букв-штампов: из частей `on`, имени поля и `Change` склеивается слово. Но трафарет работает только на бумаге (при компиляции): в готовой программе от него остаётся лишь обычный JavaScript.

```mermaid
flowchart LR
    S["Settings: theme, pageSize, beta"] --> K["keyof Settings"]
    K --> M["mapped: for each K"]
    M --> N["rename: on + Capitalize K + Change"]
    N --> L["Listeners: onThemeChange?, onPageSizeChange?, onBetaChange?"]
```

## Сценарий: настройки и обработчики их изменений

Массив `THEMES` с `as const` — единственный источник допустимых тем: из него выводится `Theme`. Тип `Listeners<T>` по ключам настроек строит необязательные обработчики с именами вида `onThemeChange`. Класс `Store` читает и меняет значения, а `Patch<T>` описывает частичное обновление. Файл `settings.ts` проходит `tsc --strict` и запускается напрямую:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

const THEMES = ["dark", "light"] as const;
type Theme = (typeof THEMES)[number];

interface Settings {
  theme: Theme;
  pageSize: number;
  beta: boolean;
}

// one handler per setting, names derived from the keys
type Listeners<T> = {
  [K in keyof T & string as `on${Capitalize<K>}Change`]?: (value: T[K], old: T[K]) => void;
};

type SettingsListeners = Listeners<Settings>;
type _1 = Expect<Equal<keyof SettingsListeners, "onThemeChange" | "onPageSizeChange" | "onBetaChange">>;

// all settings optional and writable: a patch
type Patch<T> = { -readonly [K in keyof T]?: T[K] };
type Flags<T> = { [K in keyof T]: boolean };
type _2 = Expect<Equal<Flags<Settings>, { theme: boolean; pageSize: boolean; beta: boolean }>>;

class Store {
  private values: Settings = { theme: "dark", pageSize: 20, beta: false };
  private listeners: SettingsListeners;

  constructor(listeners: SettingsListeners) {
    this.listeners = listeners;
  }

  get<K extends keyof Settings>(key: K): Settings[K] {
    return this.values[key];
  }

  set<K extends keyof Settings>(key: K, value: Settings[K]): void {
    const old = this.values[key];
    this.values[key] = value;
    const name = `on${key[0]!.toUpperCase()}${key.slice(1)}Change` as keyof SettingsListeners;
    const listener = this.listeners[name] as ((v: Settings[K], o: Settings[K]) => void) | undefined;
    listener?.(value, old);
  }

  patch(changes: Patch<Settings>): void {
    for (const key of Object.keys(changes) as (keyof Settings)[]) {
      this.set(key, changes[key] as never);
    }
  }
}

const log: string[] = [];
const store = new Store({
  onThemeChange: (value, old) => log.push(`theme ${old} -> ${value}`),
  onPageSizeChange: (value) => log.push(`pageSize = ${value}`),
});

store.set("theme", "light");
store.patch({ pageSize: 50, beta: true });
console.log(log);
console.log(store.get("theme"), store.get("pageSize"), store.get("beta"));
console.log(THEMES);

type Route = `/${"orders" | "products"}/${number}`;
const ok: Route = "/orders/42";
console.log(ok);
```

```text
[ 'theme dark -> light', 'pageSize = 50' ]
light 50 true
[ 'dark', 'light' ]
/orders/42
```

### Разбор

- `(typeof THEMES)[number]` берёт тип значения `THEMES` (кортеж `readonly ["dark", "light"]`) и индексирует его любым числом: получается объединение `"dark" | "light"`. Без `as const` массив имел бы тип `string[]`, и `Theme` оказался бы просто `string`. Добавление темы в массив автоматически расширяет `Theme`.
- В `Listeners<T>` конструкция `[K in keyof T & string as ...]` перебирает ключи, а часть `as` переименовывает каждый: `theme` → `onThemeChange`. Проверка `Expect<Equal<keyof SettingsListeners, ...>>` фиксирует результат при компиляции. Знак `?` делает обработчики необязательными, поэтому `Store` в сценарии получил обработчики только для двух настроек из трёх.
- Метод `set<K extends keyof Settings>(key: K, value: Settings[K])` связывает ключ и значение ([модуль 06](../06-generics/basics.ru.md)): `set("theme", "blue")` — ошибка `Argument of type '"blue"' is not assignable to parameter of type '"dark" | "light"'`, а `set("color", ...)` — ошибка неизвестного ключа. Обработчики вызываются со старым и новым значением, поэтому лог содержит `theme dark -> light` и `pageSize = 50`; для `beta` обработчика нет, и вызов `listener?.()` ничего не делает.
- Типы существуют только при компиляции, поэтому имя обработчика в `set` приходится собирать строкой заново (`on${...}Change`) и приводить через `as keyof SettingsListeners`; в `patch` значение приходится приводить через `as never`. Это граница между типами и значениями: компилятор не умеет доказать, что строка, собранная во время выполнения, совпадает с типом. Такие приведения должны быть единичными и находиться внутри одного класса, а снаружи — безопасный интерфейс.
- `Route` — шаблонный литеральный тип `` `/${"orders" | "products"}/${number}` ``: значение `"/orders/42"` подходит, а `"/orders/abc"` и `"/users/1"` — нет. Проверяется только форма строки; значение `number` внутри строки компилятор разбирает как число.

## Когда что использовать

| Задача | Конструкция |
|---|---|
| ключи типа | `keyof T` |
| тип поля | `T["name"]`, `T[K]` |
| тип значения | `typeof value` |
| значения массива как объединение | `(typeof arr)[number]` при `as const` |
| преобразовать все поля | `{ [K in keyof T]: ... }` |
| убрать/добавить модификатор | `-readonly`, `-?`, `+?` |
| переименовать ключи | `[K in keyof T as Name<K>]` |
| собрать строковый тип | `` `${A}-${B}` ``, `Capitalize<S>` |

Сравнение: в других языках сопоставимое получают кодогенерацией (C# source generators, аннотации Java) или рефлексией во время выполнения; в TypeScript всё это решается на уровне типов без кода времени выполнения, но и без гарантий: типы не проверяют значения, пришедшие извне ([модуль 13](../13-errors-and-validation/basics.ru.md)). Для простых преобразований достаточно служебных типов ([модуль 09](../09-utility-types/basics.ru.md)); собственный отображаемый тип нужен, когда готового нет.

## Попробуйте сами

1. Присвойте `"/orders/abc"` и `"/users/1"` значению типа `Route`. Что скажет `tsc`?
2. Уберите `as const` у массива ролей `["admin", "user"]` и присвойте `"whatever"` значению `(typeof roles)[number]`.
3. Вызовите `store.set("theme", "blue")` и `store.set("color", "dark")`. Какие ошибки получатся?

<details>
<summary>Ответы</summary>

1. Оба присваивания — `error TS2322: Type '"/orders/abc"' is not assignable to type '`/orders/${number}` | `/products/${number}`'` (и аналогично для `"/users/1"`): шаблон проверяет и префикс, и то, что хвост — число.
2. Ошибки нет: без `as const` тип массива — `string[]`, а `(typeof roles)[number]` — `string`. С `as const` присваивание `"whatever"` отвергается: `Type '"whatever"' is not assignable to type '"admin" | "user"'`.
3. `error TS2345: Argument of type '"blue"' is not assignable to parameter of type '"dark" | "light"'` для первого и `Argument of type '"color"' is not assignable to parameter of type '"theme"'` для второго (в проверочном фрагменте у интерфейса одно поле).

</details>

## Итоги

- `keyof`, `T[K]` и `typeof` дают ключи и типы значений; `as const` превращает массив в кортеж литералов.
- Отображаемый тип `{ [K in keyof T]: ... }` перебирает ключи; модификаторы `+`/`-` добавляют и снимают `readonly` и `?`.
- Предложение `as` переименовывает ключи, шаблонные типы собирают строки из частей.
- Типы стираются: имена, собранные во время выполнения, к типам приходится приводить `as`, и таких мест должно быть мало.
- Типы не проверяют данные извне.

**Дальше:** в сценарии значения настроек были уже в памяти, а вот код, который ждёт ответа сети и файла, возвращает `Promise`: как типизировать асинхронный код — в модуле [«Асинхронные типы»](../12-async-types/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Mapped Types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)
- [TypeScript Handbook: Template Literal Types](https://www.typescriptlang.org/docs/handbook/2/template-literal-types.html)
- [TypeScript Handbook: Indexed Access Types](https://www.typescriptlang.org/docs/handbook/2/indexed-access-types.html)
- [TypeScript Handbook: Typeof Type Operator](https://www.typescriptlang.org/docs/handbook/2/typeof-types.html)
