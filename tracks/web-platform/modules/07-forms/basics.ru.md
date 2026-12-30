---
title: "Формы: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Формы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-html-semantics/overview.ru.md), [модуль 06](../06-responsive-design/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Каталог «Лавки чая» показан, осталось принять заказ: адрес почты, количество, способ доставки. Всё это делает элемент `form`. Без понимания его правил данные «пропадают», кнопка отправляет не то, а проверку пишут заново на скрипте.

К концу модуля читатель может собрать форму заказа, предсказать, что получит сервер, и включить встроенную проверку.

## Модель: бланк и конверт

Форма — это бланк. Графы с названиями (`name`) переписываются в конверт, графы без названия остаются на столе. Метод решает, написать содержимое на конверте (`GET`, в адресе) или вложить внутрь (`POST`, в теле).

```mermaid
sequenceDiagram
  participant U as user
  participant B as browser
  participant S as server
  U->>B: press submit button
  B->>B: check constraints
  B->>B: collect name=value pairs
  B->>S: GET with query, or POST with body
  S->>B: new page
```

## Что уйдёт на сервер

Три формы и маленький сервер, который печатает запрос:

```html
<form action="/order"><input name="q" value="зелёный чай"><button>go</button></form>
<form action="/order" method="post"><input name="q" value="green tea & more"><button>go</button></form>
<form action="/order" method="post"><input type="file" name="f"><button>go</button></form>
```

Нажатие кнопки в каждой даёт (в третьей выбран файл `a.txt`):

```text
GET /order?q=%D0%B7%D0%B5%D0%BB%D1%91%D0%BD%D1%8B%D0%B9+%D1%87%D0%B0%D0%B9 | type=- | body=
POST /order | type=application/x-www-form-urlencoded | body=q=green+tea+%26+more
POST /order | type=application/x-www-form-urlencoded | body=f=a.txt
```

- `GET`: пары в строке запроса; русские буквы закодированы байтами UTF-8, пробел стал `+`. Такой адрес можно сохранить и переслать — годится для поиска.
- `POST`: те же правила, но в теле; `&` внутри значения экранирован как `%26`.
- Третья форма потеряла файл: отправлено только имя. Для файлов нужен `enctype="multipart/form-data"`.

## Какие поля собираются

```html
<!doctype html>
<meta charset="utf-8">
<form id="order" action="/order" method="post">
  <label>Email <input name="email" type="email" required></label>
  <label>Quantity <input name="qty" type="number" min="1" max="10" value="1"></label>
  <label>Zip <input name="zip" pattern="\d{5}" inputmode="numeric"></label>
  <label><input type="checkbox" name="gift"> Gift wrap</label>
  <label><input type="radio" name="delivery" value="post" checked> Post</label>
  <label><input type="radio" name="delivery" value="courier"> Courier</label>
  <input name="note" value="hi" disabled>
  <input value="no name">
  <button name="action" value="buy">Buy</button>
</form>
<script>
const form = document.querySelector('#order');
const el = form.elements;
const data = () => new URLSearchParams(new FormData(form)).toString();
console.log('data: ' + data());
console.log('valid: ' + form.checkValidity());
console.log('email: valueMissing=' + el.email.validity.valueMissing);
el.email.value = 'anna';
console.log('email typeMismatch=' + el.email.validity.typeMismatch);
el.email.value = 'anna@example.com';
el.qty.value = '12'; el.zip.value = '12a';
console.log(`qty rangeOverflow=${el.qty.validity.rangeOverflow}, zip patternMismatch=${el.zip.validity.patternMismatch}`);
el.qty.value = '2'; el.zip.value = ''; el.gift.checked = true;
console.log('valid: ' + form.checkValidity());
console.log('data: ' + data());
</script>
```

`FormData` собирает те же пары, что отправил бы браузер:

```text
data: email=&qty=1&zip=&delivery=post
valid: false
email: valueMissing=true
email typeMismatch=true
qty rangeOverflow=true, zip patternMismatch=true
valid: true
data: email=anna%40example.com&qty=2&zip=&gift=on&delivery=post
```

Разбор:

- Пустые поля входят в отправку с пустым значением.
- Неотмеченный `checkbox` не входит совсем; отмеченный без `value` передаёт `on`.
- Из радиокнопок с общим `name` уходит одна.
- Поле `disabled` и поле без `name` не отправляются.
- Кнопка попадает в данные, только если ею отправляют.
- Пустой `zip` проходит проверку: `pattern` не делает поле обязательным.

## Типы полей

| `type` | Что даёт |
|---|---|
| `text`, `search`, `tel`, `url` | строка; на телефоне подходящая клавиатура |
| `email` | проверка формата |
| `number` | стрелки, `min`, `max`, `step` |
| `password` | скрытый ввод |
| `date`, `time` | выбор даты и времени |
| `checkbox`, `radio` | флажок и выбор одного |
| `file` | выбор файла |

Кроме `input` есть `textarea`, `select` и `button`. Для индекса и номера карты берут `type="text"` с `inputmode="numeric"`: это не числа, и ведущий ноль должен сохраниться.

## Подписи и удобство

```html
<fieldset>
  <legend>Delivery</legend>
  <label><input type="radio" name="delivery" value="post"> Post</label>
  <label><input type="radio" name="delivery" value="courier"> Courier</label>
</fieldset>
<label for="mail">Email</label>
<input id="mail" name="email" type="email" autocomplete="email" required>
```

`fieldset` с `legend` называют группу. `autocomplete` позволяет браузеру подставить сохранённые данные.

## Когда что использовать

| Нужно | Подходит |
|---|---|
| поиск, фильтры | `method="get"` |
| изменение данных | `method="post"` |
| простая проверка | атрибуты |
| проверка связей между полями | `setCustomValidity` |
| отправка без перезагрузки | событие `submit` и `fetch` |

## Попробуйте сами

<details>
<summary>Уберите <code>name</code> у поля email.</summary>

В данных его не будет, хотя проверка `required` останется.

</details>

<details>
<summary>Добавьте чекбоксу <code>value="yes"</code>.</summary>

Отмеченный передаст `gift=yes`.

</details>

<details>
<summary>Добавьте <code>enctype="multipart/form-data"</code> третьей форме.</summary>

Тело будет состоять из частей, и в части `f` окажется содержимое файла.

</details>

## Ошибки новичка

- ❌ Поле без `name`.
- ❌ `placeholder` вместо `label`.
- ❌ Изменение данных через `GET`.
- ❌ Доверять проверке в браузере на сервере.

## Итоги

- Уходят пары `name=value` включённых полей.
- Метод и `enctype` определяют, где и как.
- Атрибуты проверяют без скрипта.
- `label` обязателен.

**Дальше:** форма работает мышью; сможет ли её заполнить каждый — [модуль 08](../08-accessibility/overview.ru.md). Управление проверкой из скрипта — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Сети: HTTP](../../../networks/overview.ru.md)

## Источники

- [MDN: Web forms](https://developer.mozilla.org/en-US/docs/Learn_web_development/Extensions/Forms)
- [HTML: form submission](https://html.spec.whatwg.org/multipage/form-control-infrastructure.html#form-submission-algorithm)
- [MDN: Constraint validation](https://developer.mozilla.org/en-US/docs/Web/HTML/Guides/Constraint_validation)
