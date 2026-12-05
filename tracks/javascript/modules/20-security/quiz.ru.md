---
title: "Квиз: Безопасность"
lang: ru
track: javascript
kind: module
doc: quiz
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-04
---

# Квиз: Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как правильно защититься от SQL-инъекции?

- A) Ограничить длину ввода
- B) Параметризованные запросы
- C) Удалить кавычки из ввода
- D) Перевести ввод в нижний регистр

<details><summary>Ответ</summary>

**B.** Значение передаётся отдельно от текста SQL, поэтому не разбирается как SQL.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что безопаснее для запуска внешней программы с вводом пользователя?

- A) `execSync` со строкой
- B) `spawn` с `shell: true`
- C) `execFile` со списком аргументов
- D) `exec` со строкой

<details><summary>Ответ</summary>

**C.** Без оболочки метасимволы не исполняются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что нужно сделать с пользовательским текстом, выводимым в HTML?

- A) Ничего: браузер защитит
- B) Перевести в JSON
- C) Зашифровать
- D) Экранировать по контексту

<details><summary>Ответ</summary>

**D.** Иначе возможен XSS.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Чем генерировать токен сессии?

- A) `crypto.randomBytes`
- B) `Math.random`
- C) `Date.now()`
- D) Счётчиком

<details><summary>Ответ</summary>

**A.** Нужен криптографически стойкий генератор.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает загрязнение прототипа опасным?

- A) Меняется версия Node.js
- B) Свойство появляется у всех объектов процесса
- C) Падает компилятор
- D) Удаляются файлы

<details><summary>Ответ</summary>

**B.** Запись в `Object.prototype` затрагивает всё приложение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что проверять при защите от SSRF?

- A) Только порт
- B) Ничего: DNS безопасен
- C) Все IP, в которые разрешается имя, и редиректы
- D) Только строку URL регулярным выражением

<details><summary>Ответ</summary>

**C.** Имя может указывать на внутренний адрес, а редирект — переводить на него.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какая проверка пути верна?

- A) `full.startsWith(root)`
- B) `!input.includes("..")`
- C) `input.length < 255`
- D) `full.startsWith(root + path.sep)` после `path.resolve`

<details><summary>Ответ</summary>

**D.** Без разделителя пройдёт соседний каталог `public-secret`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой флаг cookie мешает прочитать её из JavaScript?

- A) `HttpOnly`
- B) `Secure`
- C) `SameSite`
- D) `Path`

<details><summary>Ответ</summary>

**A.** `Secure` — только HTTPS, `SameSite` — межсайтовые запросы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `timingSafeEqual` при буферах разной длины бросает ошибку?

- A) Нужен `await`
- B) Требует одинаковой длины; сравните длины заранее
- C) Сравнение невозможно
- D) Это ошибка Node.js

<details><summary>Ответ</summary>

**B.** Код ошибки `ERR_CRYPTO_TIMING_SAFE_EQUAL_LENGTH`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Является ли `vm.runInNewContext` песочницей для недоверенного кода?

- A) Да, если задать `timeout`
- B) Да, в строгом режиме
- C) Нет: объекты внешнего контекста дают путь к `process`
- D) Да, полностью

<details><summary>Ответ</summary>

**C.** Нужны отдельный процесс, контейнер или изолированная среда.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что произойдёт при чтении файла вне `--allow-fs-read` в режиме `--permission`?

- A) Вернётся пустая строка
- B) Процесс завершится без сообщения
- C) Чтение разрешено
- D) Ошибка `ERR_ACCESS_DENIED`

<details><summary>Ответ</summary>

**D.** Ошибка содержит поле `permission`, например `FileSystemRead`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `JSON.parse('{"__proto__": {"a": 1}}')` сам по себе не загрязняет прототип?

- A) Создаётся собственное свойство; загрязняет последующее небезопасное слияние
- B) `JSON.parse` игнорирует ключ
- C) Прототип заморожен по умолчанию
- D) Это работает только в браузере

<details><summary>Ответ</summary>

**A.** Опасно присваивание по ключу `__proto__` в слиянии.
→ [Экспертная теория](expert.ru.md)

</details>
