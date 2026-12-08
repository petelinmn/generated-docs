---
title: "Квиз: 01 · Observable и подписки"
lang: ru
track: rxjs
kind: module
doc: quiz
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 01 · Observable и подписки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сделает `new Observable(fn)` без подписки?

- A) Выбросит ошибку
- B) Ничего
- C) Вызовет `fn` один раз
- D) Вызовет `fn` асинхронно

<details><summary>Ответ</summary>

**B.** Производитель запускается подпиской.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Два `subscribe` на холодный поток:

- A) Второй получает кеш
- B) Ошибка
- C) Два выполнения
- D) Одно общее

<details><summary>Ответ</summary>

**C.** Каждая подписка независима.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `next(3)` после `complete()`:

- A) Доставляется
- B) Вызывает `error`
- C) Перезапускает поток
- D) Игнорируется

<details><summary>Ответ</summary>

**D.** Поток уже закрыт.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Порядок вывода: `log('a'); of('b').subscribe(log); log('c')`.

- A) a b c
- B) a c b
- C) b a c
- D) c a b

<details><summary>Ответ</summary>

**A.** `of` отдаёт синхронно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `throwError(...).subscribe()` внутри `try`:

- A) Вернётся `undefined` и всё
- B) `catch` не сработает
- C) `catch` поймает
- D) Ошибка потеряется

<details><summary>Ответ</summary>

**B.** Выброс отложен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `lastValueFrom` от бесконечного потока:

- A) Отклонится сразу
- B) Вернёт `undefined`
- C) Никогда не разрешится
- D) Вернёт первое

<details><summary>Ответ</summary>

**C.** Ждёт `complete`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Повторный `unsubscribe()`:

- A) Выбрасывает ошибку
- B) Повторяет teardown
- C) Переподписывает
- D) Ничего не делает

<details><summary>Ответ</summary>

**D.** Подписка уже закрыта.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Производитель в цикле без проверки `closed`, стоит `take(1)`:

- A) Цикл выполнится целиком
- B) Остановится после первого
- C) Выбросит ошибку
- D) Зависнет всегда

<details><summary>Ответ</summary>

**A.** JavaScript не прерывает функцию.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Отписка от `from(fetchPromise)`:

- A) Повторяет запрос
- B) Не отменяет запрос
- C) Отменяет запрос
- D) Отклоняет промис

<details><summary>Ответ</summary>

**B.** Промис не отменяется.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `source$.subscribe(() => sub.unsubscribe())` на синхронном источнике:

- A) Ничего не получит
- B) Отпишется до первого значения
- C) `sub` ещё не объявлен, будет ошибка
- D) Работает

<details><summary>Ответ</summary>

**C.** Присваивание происходит после возврата `subscribe`.
→ [Экспертная теория](expert.ru.md)

</details>
