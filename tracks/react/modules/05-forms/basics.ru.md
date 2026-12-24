---
title: "Формы: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 05-forms
part: 1
tags: [react, forms, controlled-components, validation, form-data]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Формы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние и события](../03-state-and-events/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Состояние из [модуля 03](../03-state-and-events/basics.ru.md) уже умеет хранить число. Форма — главный способ получить данные от пользователя: почта, адрес доставки, согласие с условиями. К концу модуля читатель умеет:

- строить управляемые поля (значение хранится в состоянии) и неуправляемые (значение хранит браузер, данные читаются через `FormData`);
- работать с флажками, радиокнопками, списками и текстовыми областями;
- связывать поля с подписями (`label`, `useId`) и вычислять ошибки из состояния.

## Модель: бланк с двумя способами заполнения

**Управляемое** поле — бланк, который переписывает секретарь: каждое нажатие клавиши проходит через обработчик, и секретарь (состояние) решает, что показать. **Неуправляемое** поле — бланк, который заполняет сам посетитель; данные забирают при отправке. Первый вариант даёт полный контроль (проверка на лету, форматирование, блокировка кнопки), второй проще и дешевле. Значение, которое можно вычислить из состояния (ошибка, доступность кнопки), не хранят отдельно.

```mermaid
flowchart LR
  K[keystroke] --> H["onChange handler"]
  H --> S["state: email"]
  S --> R["render: show value, error, button state"]
  R --> I["input shows the state value"]
```

## Управляемые поля

```tsx
function Upper() {
  const [v, setV] = useState('');
  return <input value={v} onChange={e => setV(e.target.value.toUpperCase())} />;
}
// typing "abc" shows "ABC"
```

Значение хранит состояние; каждое нажатие проходит через `onChange`, и поле показывает то, что говорит состояние. Обновляйте его синхронно, иначе курсор может прыгать.

## Неуправляемые поля

```tsx
function Search() {
  function submit(e: SubmitEvent<HTMLFormElement>) {     // SubmitEvent from 'react'
    e.preventDefault();
    const data = new FormData(e.currentTarget);
    console.log(data.get('q'));
  }
  return <form onSubmit={submit}><input name="q" defaultValue="" /><button>go</button></form>;
}
```

Значение хранит браузер. `defaultValue` задаёт только начальное. Чтобы поле попало в `FormData`, ему нужен `name`.

## Все элементы

```tsx
<input type="checkbox" checked={agree} onChange={e => setAgree(e.target.checked)} />
<input type="radio" name="plan" value="pro" checked={plan === 'pro'} onChange={e => setPlan(e.target.value)} />
<select value={city} onChange={e => setCity(e.target.value)}>...</select>
<select multiple value={tags} onChange={e => setTags(Array.from(e.target.selectedOptions, o => o.value))}>...</select>
<textarea value={bio} onChange={e => setBio(e.target.value)} />
```

Флажки и переключатели используют `checked`; `select` и `textarea` — `value` (без атрибута `selected` и без текста между тегами). Список с `multiple` принимает массив.

## Подписи

Каждому полю нужна подпись: оберните поле в `<label>` или свяжите по id. `useId` делает идентификаторы, не пересекающиеся, когда компонент встречается несколько раз.

```tsx
function Field({ label }: { label: string }) {
  const id = useId();
  return <><label htmlFor={id}>{label}</label><input id={id} /></>;
}
// <label for="_R_1_">A</label><input id="_R_1_"/><label for="_R_2_">B</label><input id="_R_2_"/>
```

## Сценарий: форма оформления заказа

Форма заказа содержит текстовое поле, список и флажок. Ошибка и доступность кнопки вычисляются из состояния при отрисовке ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useId, useState, type FormEvent } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

function Field({ label, children }: { label: string; children: (id: string) => React.ReactNode }) {
  const id = useId();                     // a unique id: the label and the input are linked
  return <div><label htmlFor={id}>{label}</label>{children(id)}</div>;
}

function Checkout({ onOrder }: { onOrder: (order: object) => void }) {
  const [email, setEmail] = useState('');
  const [delivery, setDelivery] = useState('post');
  const [agree, setAgree] = useState(false);

  // Derived data is computed during render: no separate "errors" state
  const emailError = email.includes('@') ? '' : 'enter a valid email';
  const canSubmit = !emailError && agree;

  function submit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();                   // no page reload
    onOrder({ email, delivery, agree });
  }

  return (
    <form onSubmit={submit}>
      <Field label="Email">{(id) => <input id={id} value={email} onChange={(e) => setEmail(e.target.value)} />}</Field>
      <p role="alert">{email && emailError}</p>
      <Field label="Delivery">
        {(id) => (
          <select id={id} value={delivery} onChange={(e) => setDelivery(e.target.value)}>
            <option value="post">Post</option>
            <option value="courier">Courier</option>
          </select>
        )}
      </Field>
      <Field label="I agree">{(id) => <input id={id} type="checkbox" checked={agree} onChange={(e) => setAgree(e.target.checked)} />}</Field>
      <button disabled={!canSubmit}>Order</button>
    </form>
  );
}

const orders: object[] = [];
render(<Checkout onOrder={(o) => orders.push(o)} />);
const button = screen.getByText('Order') as HTMLButtonElement;
const status = () => console.log(`button disabled=${button.disabled}, alert="${screen.getByRole('alert').textContent}"`);

status();
fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'ann' } });
status();
fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'ann@shop.test' } });
status();
fireEvent.click(screen.getByLabelText('I agree'));          // a checkbox: checked, not value
fireEvent.change(screen.getByLabelText('Delivery'), { target: { value: 'courier' } });
status();
fireEvent.submit(button.closest('form')!);
console.log('submitted:', JSON.stringify(orders));
```

```text
button disabled=true, alert=""
button disabled=true, alert="enter a valid email"
button disabled=true, alert=""
button disabled=false, alert=""
submitted: [{"email":"ann@shop.test","delivery":"courier","agree":true}]
```

### Разбор

- Все три поля управляемые: значение хранится в состоянии, а `onChange` обновляет его. Поле показывает то, что говорит состояние, поэтому им можно управлять из кода (сброс, форматирование, проверка).
- Ошибка и признак `canSubmit` не хранятся в состоянии: они вычисляются из `email` и `agree` при каждой отрисовке и не могут рассинхронизироваться. Для «ann» сообщение появилось, для «ann@shop.test» — исчезло, кнопка стала доступной только после согласия (флажок читается через `checked`, а не `value`).
- `useId` выдал уникальные идентификаторы, поэтому `getByLabelText` нашёл поля по подписи: связка `label`–`input` нужна и людям с экранными читалками.
- `preventDefault` отменил перезагрузку страницы, а данные ушли в `onOrder`; в выводе виден итоговый заказ со всеми тремя значениями.
- Если данные формы нужны только при отправке, без проверки по мере ввода достаточно неуправляемых полей и `FormData` ([раздел выше](#uncontrolled-fields)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| проверка, форматирование, зависимые поля по мере ввода | управляемые поля | неуправляемые |
| простая форма, данные нужны только при отправке | неуправляемые + `FormData` | десять `useState` |
| сложная форма (десятки полей, вложенные массивы) | библиотека форм (React Hook Form, Formik) | вручную |
| схема проверки общая для клиента и сервера | zod, Valibot | проверки в обработчиках |
| форма с отправкой на сервер и состоянием отправки | действия формы ([модуль 13](../13-actions/basics.ru.md)) | ручной `fetch` в `onSubmit` |

Сравнение с аналогами: Управляемые поля обновляют компонент на каждое нажатие, что для небольших форм незаметно, а для больших замедляет; неуправляемые не перерисовывают его. Библиотеки форм берут на себя регистрацию полей и проверку. Нативные возможности HTML (`required`, `type="email"`, `pattern`) дают проверку без кода и работают вместе с React. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что произойдёт, если оставить `value={email}` без `onChange`?
2. Как узнать в обработчике, отмечен ли флажок?
3. Что изменится, если ошибку хранить в отдельном `useState`?

<details>
<summary>Ответы</summary>

1. Поле станет доступным только для чтения: ввод не меняет состояние, значение остаётся прежним; React предупредит в консоли. Нужен `onChange` или `defaultValue`.
2. Через `e.target.checked`, а не `e.target.value` (у флажка `value` — строка атрибута).
3. Состояние ошибки придётся обновлять вместе с `email` в каждом обработчике; легко забыть, и сообщение разойдётся с полем. Вычисляемое значение хранить не нужно.

</details>

## Ошибки новичка

- ❌ `value` без `onChange` → ✅ добавить обработчик или использовать `defaultValue`.
- ❌ Читать `e.target.value` у флажка → ✅ `e.target.checked`.
- ❌ Поле без подписи → ✅ `<label>` или `htmlFor` с id.
- ❌ Кнопка «отмена» без `type="button"` → ✅ она отправляет форму.

## Итоги

- Управляемое поле: `value` из состояния и `onChange`; неуправляемое: `defaultValue` и чтение через `FormData` или ref.
- Флажки и радиокнопки используют `checked`, списки и текстовые области — `value`; `multiple`-список принимает массив.
- Каждое поле связывают с `label` (`htmlFor` и `useId`), иначе форма недоступна для экранных читалок.
- Ошибки и доступность кнопки вычисляют из состояния при отрисовке.
- `preventDefault` в `onSubmit` отменяет перезагрузку; кнопка «Отмена» без `type="button"` отправит форму.

**Дальше:** как выполнять побочные действия — загрузку данных, подписки, таймеры — после отрисовки, в [модуле 06](../06-effects/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: input](https://react.dev/reference/react-dom/components/input)
- [React: select](https://react.dev/reference/react-dom/components/select)
- [React: textarea](https://react.dev/reference/react-dom/components/textarea)
- [React: form](https://react.dev/reference/react-dom/components/form)
- [React: useId](https://react.dev/reference/react/useId)
