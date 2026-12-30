---
title: "Безопасность React-приложения: экспертная теория"
lang: ru
track: react
kind: module
doc: expert
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Безопасность React-приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Текст и атрибуты при серверной отрисовке кодируются, а на клиенте записываются через DOM-свойства, где разбор HTML не происходит. Элементы React помечены символом `$$typeof`; JSON не может содержать символ, поэтому объект из сети не примут за элемент.

## Справочник: где React не защищает

| Место | Риск | Мера |
|---|---|---|
| `dangerouslySetInnerHTML` | выполнение разметки | DOMPurify |
| `href`, `src`, `action` | чужая схема или сайт | список схем и origin |
| `ref` + `innerHTML` | то же | `textContent` |
| `{...data}` | подмена атрибутов | явные поля |
| JSON в `<script>` | выход из тега | `\u003c` |
| `eval`, `new Function` | выполнение кода | не использовать |
| `target="_blank"` | доступ к `opener` в старых браузерах | `rel="noopener"` |
| переменные `VITE_*` | утечка | секреты на сервере |

Текст внутри `<style>` React экранирует по правилам CSS:

```text
<style>a::after{content:"</\73 tyle><script>1</script>"}</style>
```

Это защищает от выхода из тега, но не делает чужой CSS безопасным.

## Подвохи

### `//host` — не относительный путь

`new URL('//evil.example', base)` даёт чужой сайт.

### Очиститель без DOM

На сервере DOMPurify нужен `window` (jsdom). Без него экземпляр не поддерживается и строку не очищает — проверяйте `DOMPurify.isSupported`.

### Изменение после очистки

Любая обработка строки после `sanitize` может восстановить опасную разметку.

## Пример code review

```tsx
function Review({ review }) {
  return (
    <div {...review.attrs}>
      <a href={review.site}>site</a>
      <div dangerouslySetInnerHTML={{ __html: review.text.replace(/<script>/g, '') }} />
    </div>
  );
}
```

Замечания: развёртывание чужого объекта; непроверенный `href`; замена `<script>` не защищает от `onerror`.

```tsx
function Review({ review }) {
  return (
    <div>
      <a href={safeUrl(review.site)} rel="noopener noreferrer">site</a>
      <p>{review.text}</p>
    </div>
  );
}
```

## Чек-лист code review

- [ ] Каждый `dangerouslySetInnerHTML` получает очищенную строку.
- [ ] Ссылки из данных проверены.
- [ ] Нет `{...untrusted}`.
- [ ] Сериализация в HTML экранирует `<`.
- [ ] Server Functions проверяют пользователя, права и типы.
- [ ] В клиентском коде и props нет секретов.

## Компромиссы и альтернативы

Markdown без сырого HTML проще очистки. Строгий CSP мешает сторонним скриптам, зато ограничивает ущерб. Trusted Types запрещают запись строк в опасные места DOM на уровне браузера.

## Вопросы с собеседований

**1. Защищает ли React от XSS?**

<details><summary>Ответ</summary>

Только текст и значения атрибутов.

</details>

**2. Что делает React 19 с `javascript:` в `href`?**

<details><summary>Ответ</summary>

Подменяет на выбрасывающий ошибку.

</details>

**3. А с `data:`?**

<details><summary>Ответ</summary>

Выводит как есть.

</details>

**4. Чем опасен `JSON.stringify` в SSR?**

<details><summary>Ответ</summary>

Не экранирует `</script>`.

</details>

**5. Где хранить токен?**

<details><summary>Ответ</summary>

Обычно в `HttpOnly` cookie с защитой от CSRF.

</details>

**6. Можно ли подделать элемент через JSON?**

<details><summary>Ответ</summary>

Нет: нет символа `$$typeof`.

</details>

**7. Защищает ли скрытая кнопка?**

<details><summary>Ответ</summary>

Нет, запрос можно отправить напрямую.

</details>

**8. Что такое CSP?**

<details><summary>Ответ</summary>

Заголовок, ограничивающий источники и выполнение скриптов.

</details>

**9. Чем опасен spread?**

<details><summary>Ответ</summary>

Данные управляют атрибутами, включая сырой HTML.

</details>

**10. Безопасны ли переменные окружения клиента?**

<details><summary>Ответ</summary>

Нет, они в бандле.

</details>

## Шпаргалка

- Текст — через `{}`.
- HTML — только очищенный.
- Права — на сервере.

## Связанные материалы

- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [react.dev: createElement, `$$typeof`](https://react.dev/reference/react/createElement)
- [OWASP: DOM-based XSS](https://cheatsheetseries.owasp.org/cheatsheets/DOM_based_XSS_Prevention_Cheat_Sheet.html)
- [MDN: Trusted Types](https://developer.mozilla.org/en-US/docs/Web/API/Trusted_Types_API)
