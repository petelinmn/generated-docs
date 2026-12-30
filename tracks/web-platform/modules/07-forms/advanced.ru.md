---
title: "Формы: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Формы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## API проверки

У поля есть объект `validity` с флагами, строка `validationMessage` и методы `checkValidity()`, `reportValidity()`, `setCustomValidity()`.

```js
el.zip.setCustomValidity('We do not deliver there');
console.log('valid: ' + form.checkValidity() + ', message: ' + el.zip.validationMessage);
el.zip.setCustomValidity('');
```

```text
valid: false, message: We do not deliver there
```

Своё сообщение держит поле недействительным, пока его не сбросят пустой строкой.

## Событие submit

Для формы из базовой теории:

```js
let log = [];
form.addEventListener('invalid', e => log.push('invalid ' + e.target.name), true);
form.addEventListener('submit', e => { e.preventDefault(); log.push('submit, submitter=' + e.submitter?.value + ', data=' + new URLSearchParams(new FormData(form, e.submitter)).toString()); });
el.email.value = '';
form.requestSubmit(); el.email.value = 'a@b.co'; form.requestSubmit(form.querySelector('button'));
console.log(log.join('\n'));
```

```text
invalid email
submit, submitter=buy, data=email=a%40b.co&qty=2&zip=&gift=on&delivery=post&action=buy
```

- При недействительной форме `submit` не возникает: вместо него `invalid` у поля.
- `FormData(form, submitter)` добавляет пару нажатой кнопки.
- `requestSubmit()` ведёт себя как нажатие кнопки; `form.submit()` пропускает проверку и событие.

## Числа

`value` поля всегда строка; `valueAsNumber` даёт число. Текст, который не является числом, присвоить нельзя: Edge пишет в консоль предупреждение, и `value` становится пустым.

## Отправка скриптом

```js
form.addEventListener('submit', async e => {
  e.preventDefault();
  const response = await fetch(form.action, { method: form.method, body: new URLSearchParams(new FormData(form, e.submitter)) });
  if (!response.ok) document.querySelector('#status').textContent = 'Order failed';
});
```

Без скрипта форма продолжает работать — это прогрессивное улучшение. Передавая `FormData` напрямую, получают `multipart/form-data`.

## Стили состояния

`:user-invalid` срабатывает после взаимодействия пользователя, поэтому пустая форма не краснеет сразу; `:invalid` действует с первой отрисовки.

## Лучшие практики

- Правильный `type`, `autocomplete`, `inputmode`.
- Ошибка — текстом рядом с полем, связана через `aria-describedby`.
- Не блокировать кнопку отправки до «идеального» ввода.

## Частые ошибки

- ❌ Вешать обработчик на `click` кнопки, а не на `submit`.
- ❌ Забыть сбросить `setCustomValidity`.

## Связанные материалы

- [JavaScript](../../../javascript/overview.ru.md)

## Источники

- [MDN: FormData() constructor](https://developer.mozilla.org/en-US/docs/Web/API/FormData/FormData)
- [MDN: requestSubmit](https://developer.mozilla.org/en-US/docs/Web/API/HTMLFormElement/requestSubmit)
- [MDN: :user-invalid](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Selectors/:user-invalid)
