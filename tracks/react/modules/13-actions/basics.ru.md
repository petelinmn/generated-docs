---
title: "Actions: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 13-actions
part: 3
tags: [react, actions, forms, optimistic-updates, transitions]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Actions: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [формы](../05-forms/overview.ru.md), [transitions](../12-concurrent-features/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Формы из [модуля 05](../05-forms/basics.ru.md) собирали данные в состоянии и отправляли их вручную через `onSubmit`. Каждая отправка тянула за собой флаги «идёт отправка», «ошибка», «успех». React 19 добавил действия (actions): функции, которые обрабатывают отправку формы и сами управляют ожиданием. К концу модуля читатель умеет:

- передавать функцию в `<form action>` и получать `FormData`;
- показывать ожидание (`useFormStatus`) и результат (`useActionState`);
- показывать ожидаемый результат сразу (`useOptimistic`) и откатывать его при ошибке.

## Модель: заказ в окошко

Действие — заказ, который сдают в окошко: форма передаёт данные функции и ждёт. Пока функция выполняется, React держит форму в состоянии «ожидание» (**pending**) и не блокирует остальной экран, потому что отправка идёт как [переход](../12-concurrent-features/basics.ru.md). Три помощника: `useFormStatus` — табло «идёт отправка» для кнопки внутри формы; `useActionState` — «результат последнего заказа» (состояние, которое возвращает функция); `useOptimistic` — временная «предполагаемая картина», которая заменяется настоящей, когда заказ выполнен или отклонён.

```mermaid
sequenceDiagram
  participant U as User
  participant F as form action
  participant S as Server
  U->>F: submit
  F->>F: pending = true, optimistic row shown
  F->>S: saveComment(text)
  alt success
    S-->>F: ok
    F->>F: state updated, optimistic row replaced
  else failure
    S-->>F: error
    F->>F: optimistic row removed, error shown
  end
```

## Функция в качестве action формы

```tsx
async function save(data: FormData) {
  await send(String(data.get('name')));
}

<form action={save}>
  <input name="name" />
  <button>Save</button>
</form>
// while save is running the input keeps "Ann"; after it finishes the input is empty
```

Функция получает `FormData` с именованными полями. `preventDefault` не нужен. Когда она завершается без исключения, React сбрасывает неуправляемые поля.

## Показ хода выполнения

```tsx
function Submit() {
  const { pending, data } = useFormStatus();   // from 'react-dom'
  return <button disabled={pending}>{pending ? `Saving ${data?.get('name')}` : 'Save'}</button>;
}
<form action={save}><input name="name" /><Submit /></form>
```

`useFormStatus` возвращает `pending`, `data`, `method` и `action` **родительской** формы. Вызывайте его в компоненте, отрисованном внутри формы:

```tsx
function Form() {
  const { pending } = useFormStatus();   // always false: the form is not a parent
  return <form action={save}><button disabled={pending}>Save</button></form>;
}
```

## Несколько кнопок

```tsx
<form action={publish}>
  <button>Publish</button>
  <button formAction={saveDraft}>Save draft</button>
</form>
```

`formAction` кнопки заменяет `action` формы для этой кнопки.

## Сценарий: комментарий с оптимистичным обновлением

Форма комментария вызывает «серверную» функцию, которая отвечает за 40 мс и отклоняет пустой текст. Нужно: блокировать кнопку на время отправки, сразу показать комментарий в списке, а при ошибке убрать его и показать сообщение. Пример работает без `act`, как в браузере; `FormData` берётся из `jsdom` ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;   // run like in a browser, without act()
(globalThis as any).FormData = window.FormData;          // React builds FormData from the form: use the jsdom class
import { useActionState, useOptimistic, useState } from 'react';
import { useFormStatus } from 'react-dom';
import { createRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A fake server call: rejects empty text
async function saveComment(text: string): Promise<void> {
  await sleep(40);
  if (!text.trim()) throw new Error('comment is empty');
}

function SubmitButton() {
  const { pending, data } = useFormStatus();                 // status of the PARENT form
  return <button disabled={pending}>{pending ? `Sending "${data?.get('text')}"...` : 'Send'}</button>;
}

function Comments() {
  const [comments, setComments] = useState<string[]>([]);
  // Optimistic list: shows the new comment at once, reverts if the action fails
  const [shown, addOptimistic] = useOptimistic(comments, (list, text: string) => [...list, `${text} (sending)`]);

  const [error, formAction] = useActionState(async (_previous: string, data: FormData) => {
    const text = String(data.get('text'));
    addOptimistic(text);
    try {
      await saveComment(text);
      setComments((list) => [...list, text]);
      return '';
    } catch (e) {
      return (e as Error).message;                           // becomes the next value of `error`
    }
  }, '');

  return (
    <form action={formAction}>
      <input name="text" />
      <SubmitButton />
      <p role="alert">{error}</p>
      <ul>{shown.map((c, i) => <li key={i}>{c}</li>)}</ul>
    </form>
  );
}

const view = () => {
  const btn = document.querySelector('button')!;
  const items = [...document.querySelectorAll('li')].map((li) => li.textContent).join(' | ') || '-';
  return `button="${btn.textContent}" disabled=${btn.disabled} error="${document.querySelector('p')!.textContent}" list=[${items}]`;
};
const setText = (value: string) => { (document.querySelector('input') as HTMLInputElement).value = value; };
const submit = () => (document.querySelector('form') as HTMLFormElement).requestSubmit();

const root = createRoot(document.body.appendChild(document.createElement('div')));
root.render(<Comments />);
await sleep(10);
console.log('start:      ', view());
setText('nice shop'); submit();
await sleep(15);
console.log('sending:    ', view());
await sleep(80);
console.log('done:       ', view());
setText('   '); submit();
await sleep(15);
console.log('sending:    ', view());
await sleep(80);
console.log('failed:     ', view());
```

```text
start:       button="Send" disabled=false error="" list=[-]
sending:     button="Sending "nice shop"..." disabled=true error="" list=[nice shop (sending)]
done:        button="Send" disabled=false error="" list=[nice shop]
sending:     button="Sending "   "..." disabled=true error="" list=[nice shop |     (sending)]
failed:      button="Send" disabled=false error="comment is empty" list=[nice shop]
```

### Разбор

- `<form action={formAction}>` передаёт форму функции: React собирает `FormData` из полей с `name` и вызывает её сам, без `onSubmit` и `preventDefault`. Пока асинхронная функция выполняется, форма находится в состоянии «ожидание» (это переход).
- `useActionState(action, initial)` возвращает значение, которое вернула функция (`error`), и функцию для `<form>`. В примере успех возвращает `''`, а ошибка — текст: он попадает в `<p role="alert">`.
- `useFormStatus()` в `SubmitButton` показывает `pending` и данные формы: кнопка заблокирована и пишет `Sending "nice shop"...`. Он работает только в компоненте **внутри** `<form>`.
- `useOptimistic` показывает ожидаемый результат до ответа сервера: строка `nice shop (sending)` появилась сразу. После успеха в списке остался `nice shop` (настоящее состояние), а после ошибки оптимистичная строка исчезла: список вернулся к `comments`. В выводе это видно на втором отправлении, где в списке остался лишь первый комментарий.
- Ошибки сервера, которые ожидаются (валидация), возвращают как значение, неожиданные — бросают, и их ловит граница ошибок ([модуль 12](../12-concurrent-features/basics.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| отправка формы на сервер с ожиданием и ошибкой | `<form action>` + `useActionState` | `onSubmit` с тремя `useState` |
| показать ожидание в кнопке | `useFormStatus` в дочернем компоненте формы | флаг в родителе |
| мгновенная реакция (лайк, комментарий) | `useOptimistic` | ждать ответ сервера |
| проверка поля при вводе | управляемое поле ([модуль 05](../05-forms/basics.ru.md)) | действие (оно срабатывает при отправке) |
| форма без JavaScript (прогрессивное улучшение) | серверные действия фреймворка ([модуль 14](../14-server-rendering/basics.ru.md)) | клиентский `fetch` |
| сложная форма с проверкой схемы | библиотека форм + действие | ручные проверки |

Сравнение с аналогами: `onSubmit` с `fetch` работает всегда, но требует вручную вести `isPending`, `error` и откат. Действия делают то же стандартно и работают вместе с серверными компонентами и прогрессивным улучшением. Библиотеки запросов ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) дают мутации с оптимистичными обновлениями и повторами; для приложения без фреймворка они часто удобнее. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет кнопка, если вынести `useFormStatus` в тот же компонент, где находится `<form>`?
2. Что останется в списке, если сервер вернёт ошибку при отправке «ok»?
3. Как реагируют неуправляемые поля формы после успешной отправки?

<details>
<summary>Ответы</summary>

1. Всегда `pending = false`: хук читает состояние **родительской** формы, а форма в этом компоненте — не родитель; кнопка не блокируется. Нужен дочерний компонент.
2. Оптимистичная строка «ok (sending)» исчезнет, а настоящий список `comments` не изменится: останется то, что было до отправки; сообщение об ошибке появится в `error`.
3. React сбрасывает неуправляемые поля формы после успешного действия: поле снова пустое. Если нужно сохранить текст, используют управляемое поле или возвращают значение из действия.

</details>

## Ошибки новичка

- ❌ Поля без `name` → ✅ их нет в `FormData`.
- ❌ `useFormStatus` рядом с тегом `<form>` → ✅ в потомке формы.
- ❌ Ждать, что текст в полях останется → ✅ они сбрасываются.

## Итоги

- `<form action={fn}>` вызывает функцию с `FormData` и держит форму в состоянии «ожидание», пока она выполняется.
- `useFormStatus` в компоненте внутри формы даёт `pending` и данные; `useActionState` возвращает результат действия (ошибку, сообщение).
- `useOptimistic` показывает ожидаемый результат сразу и откатывается к настоящему состоянию после ответа.
- Поля должны иметь `name`: иначе их нет в `FormData`; неуправляемые поля сбрасываются после успеха.
- Ожидаемые ошибки возвращают значением, неожиданные бросают и ловят границей ошибок.

**Дальше:** что меняется, когда часть интерфейса отрисовывается на сервере, — в [модуле 14](../14-server-rendering/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: `useActionState`](https://react.dev/reference/react/useActionState)
- [React: `useOptimistic`](https://react.dev/reference/react/useOptimistic)
- [React: `useFormStatus`](https://react.dev/reference/react-dom/hooks/useFormStatus)
- [React: `<form>`](https://react.dev/reference/react-dom/components/form)
- [React: `useTransition`](https://react.dev/reference/react/useTransition)
