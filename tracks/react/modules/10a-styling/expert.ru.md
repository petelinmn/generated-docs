---
title: "Стилизация компонентов: экспертная теория"
lang: ru
track: react
kind: module
doc: expert
slug: 10a-styling
part: 2
tags: [react, css, css-modules, styling, design-tokens]
versions: "React 19.3, Vite 8"
status: draft
updated: 2026-12-29
---

# Стилизация компонентов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`className` записывается в атрибут `class` одной строкой. Для `style` React при обновлении сравнивает старый и новый объект по ключам и меняет только отличающиеся свойства; исчезнувшие свойства очищаются. Объект не нужно мутировать: React сравнивает с предыдущим.

## Стили и метаданные в React 19

React 19 умеет поднимать `<style>` и `<link rel="stylesheet">` из компонентов, если у них есть `precedence`:

```tsx
function Badge() {
  return (
    <>
      <style href="badge" precedence="default">{'.badge { color: green }'}</style>
      <span className="badge">new</span>
    </>
  );
}
renderToStaticMarkup(<div><Badge /><Badge /></div>);
```

```text
<style data-precedence="default" data-href="badge">.badge { color: green }</style><div><span class="badge">new</span><span class="badge">new</span></div>
```

Два `Badge` дали один `<style>`: повторы убираются по `href`. `precedence` задаёт порядок групп. Без этих атрибутов `<style>` остаётся там, где написан.

## Справочник

| Средство | Замечания |
|---|---|
| `className` | строка |
| `style` | объект camelCase; число → `px`, кроме безразмерных |
| вендорные префиксы | `WebkitLineClamp` → `-webkit-line-clamp` |
| `--name` | передаётся без `px` |
| `*.module.css` | объект имён; Vite и фреймворки |
| `<style href precedence>` | подъём и удаление повторов |
| `<link rel="stylesheet" precedence>` | React ждёт загрузку перед показом содержимого Suspense |
| `useInsertionEffect` | только для авторов CSS-in-JS библиотек |

## Подвохи

### Число в пользовательском свойстве

`'--gap': 8` даёт `--gap:8`. `margin: var(--gap)` с таким значением недействителен, и отступ пропадает без ошибки.

### Порядок классов в атрибуте не важен

`className="red blue"` и `"blue red"` выглядят одинаково: при равной специфичности побеждает правило, объявленное позже в CSS. Поэтому `className` родителя не гарантирует переопределение.

### Порядок CSS-файлов

Порядок правил из разных модулей определяется порядком импортов в графе сборки. Не стройте на нём переопределения; используйте [`@layer`](https://developer.mozilla.org/en-US/docs/Web/CSS/@layer).

## Пример code review

Плохой код:

```tsx
function Price({ sale }: { sale: boolean }) {
  return <p style={{ color: sale ? 'red' : 'black', fontSize: '18' }} className={`price ${sale && 'sale'}`}>7.50</p>;
}
```

Замечания:

1. `fontSize: '18'` строкой: без единицы значение недействительно.
2. `price false` в атрибуте при `sale={false}`.
3. Цвета в `style` не переопределить темой.

Исправленный:

```tsx
function Price({ sale }: { sale: boolean }) {
  return <p className={sale ? 'price price--sale' : 'price'}>7.50</p>;
}
```

```text
<p class="price">7.50</p>
```

## Чек-лист code review

- [ ] Нет `false`/`undefined` в `className`.
- [ ] `style` используется только для динамических значений.
- [ ] Компонент принимает и добавляет внешний `className`.
- [ ] Цвета и отступы берутся из токенов.
- [ ] Utility-классы не склеиваются из частей.
- [ ] Состояние, уже выраженное атрибутом, не дублируется классом.

## Компромиссы и альтернативы

CSS Modules просты, но не дают общей шкалы значений. Utility-подход даёт шкалу и маленький CSS, но разметка шумная. CSS-in-JS связывает стили с props, но платит работой в браузере.

## Вопросы с собеседований

**1. Почему `className`, а не `class`?**

<details><summary>Ответ</summary>

Имя следует DOM-свойству `className`; `class` — зарезервированное слово JavaScript.

</details>

**2. Что получится из `style={{ zIndex: 10, width: 10 }}`?**

<details><summary>Ответ</summary>

`z-index:10;width:10px`.

</details>

**3. Чем плох `style` для всего оформления?**

<details><summary>Ответ</summary>

Нет псевдоклассов и медиазапросов, нет переиспользования, высокая специфичность.

</details>

**4. Как CSS Modules изолируют стили?**

<details><summary>Ответ</summary>

Переименовывают классы при сборке и отдают соответствие объектом. Селекторы по тегам внутри модуля остаются глобальными.

</details>

**5. Как переключить тему без перерисовки?**

<details><summary>Ответ</summary>

Пользовательскими свойствами CSS и атрибутом на корне.

</details>

**6. Почему `'text-' + color` ломает Tailwind?**

<details><summary>Ответ</summary>

Классы ищутся в исходниках как целые слова.

</details>

**7. Что делает `precedence`?**

<details><summary>Ответ</summary>

Позволяет React поднять стиль, убрать повторы по `href` и упорядочить группы.

</details>

**8. Как позволить родителю менять отступы компонента?**

<details><summary>Ответ</summary>

Принять `className` и добавить его к своим, либо обернуть в контейнер раскладки.

</details>

**9. Когда нужен `useInsertionEffect`?**

<details><summary>Ответ</summary>

Библиотекам, вставляющим стили во время работы, чтобы правила появились до layout-эффектов.

</details>

**10. Почему порядок классов в `className` не задаёт приоритет?**

<details><summary>Ответ</summary>

Каскад смотрит на специфичность и порядок правил в CSS, а не в атрибуте.

</details>

## Шпаргалка

- Классы — для вида, `style` — для чисел из данных.
- CSS Modules по умолчанию.
- Темы — на `--свойствах`.

## Связанные материалы

- [Производительность рендера](../11-performance/expert.ru.md)

## Источники

- [react.dev: style](https://react.dev/reference/react-dom/components/style)
- [react.dev: link](https://react.dev/reference/react-dom/components/link)
- [react.dev: useInsertionEffect](https://react.dev/reference/react/useInsertionEffect)
