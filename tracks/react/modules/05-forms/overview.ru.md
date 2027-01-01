---
title: "Формы"
lang: ru
track: react
kind: module
doc: overview
slug: 05-forms
part: 1
levels: [1, 2, 3, 4]
tags: [react, forms, controlled-components, validation, form-data]
versions: "React 19.3"
status: verified
updated: 2026-12-07
---

# Формы

🌐 **Русский** · [English](overview.en.md)

## Коротко

У поля формы уже есть собственное значение внутри браузера. В React вы решаете, кто им владеет. **Управляемое** (controlled) поле берёт значение из состояния, и источник истины — React. **Неуправляемое** (uncontrolled) хранит значение само, а вы читаете его, когда нужно, обычно через `FormData` при отправке.

## Ключевые идеи

- Управляемое: `value` (или `checked`) плюс `onChange`.
- Неуправляемое: `defaultValue` (или `defaultChecked`), читается при отправке.
- Поле не должно переходить из одного режима в другой.
- Значение поля — строка, даже для чисел.
- `FormData` собирает именованные включённые элементы; неотмеченных флажков в нём нет.
- Встроенная проверка браузера выполняется до вашего обработчика отправки.
- `useId` связывает подпись с полем.

## Минимальный пример

```tsx
function Upper() {
  const [v, setV] = useState('');
  return <input value={v} onChange={e => setV(e.target.value.toUpperCase())} />;
}
// typing "abc" shows "ABC"
```

## Когда применять, а когда нет

- ✅ Управляемые: проверка на лету, форматирование, зависимые поля, отключение кнопок.
- ✅ Неуправляемые: простые формы, читаемые только при отправке.
- ❌ Состояние для десятков полей, на которые вы не смотрите во время ввода.
- ❌ Проверка на клиенте как единственная защита: сервер обязан проверять тоже.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | управляемые и неуправляемые поля, все виды элементов, подписи, отправка |
| [2. Продвинутая теория](advanced.ru.md) | числа, `FormData`, проверка, доступные ошибки, `action` |
| [3. Экспертная теория](expert.ru.md) | справочник, предупреждения, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn react 05-forms level 5` |
| 6. Тесты | ещё не создан — `/learn react 05-forms level 6` |

## Связанные материалы

- [Доступность](../10b-accessibility/overview.ru.md)
- Пререквизиты: [03 · Состояние и события](../03-state-and-events/overview.ru.md), [04 · Списки, ключи и идентичность](../04-lists-and-keys/overview.ru.md)
- Формы в DOM: [DOM и события в браузере](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- Проверка на сервере: [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- Дальше: следующий модуль по [дорожной карте React](../../overview.ru.md)
- [10 · Тестирование](../10-testing/overview.ru.md)
- [13 · Actions](../13-actions/overview.ru.md)
- [Рецепт: проверка форм](../../recipes/form-validation/overview.ru.md)
- [Angular: формы](../../../angular/modules/09-forms/overview.ru.md)
- [06 · Формы (Vue)](../../../vue/modules/06-forms/overview.ru.md)
