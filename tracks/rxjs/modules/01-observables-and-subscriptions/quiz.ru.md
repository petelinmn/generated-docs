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
updated: 2026-12-07
---

# Квиз: 01 · Observable и подписки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Два `subscribe` на холодный поток:

- A) Ошибка
- B) Два выполнения
- C) Одно общее
- D) Второй получает кеш

<details><summary>Ответ</summary>

**B.** Каждая подписка независима.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `next(3)` после `complete()`:

- A) Вызывает `error`
- B) Перезапускает поток
- C) Игнорируется
- D) Доставляется

<details><summary>Ответ</summary>

**C.** Поток уже закрыт.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Порядок вывода: `log('a'); of('b').subscribe(log); log('c')`.

- A) a c b
- B) b a c
- C) c a b
- D) a b c

<details><summary>Ответ</summary>

**D.** `of` отдаёт синхронно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `throwError(...).subscribe()` внутри `try`:

- A) `catch` не сработает
- B) `catch` поймает
- C) Ошибка потеряется
- D) Вернётся `undefined` и всё

<details><summary>Ответ</summary>

**A.** Выброс отложен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `lastValueFrom` от бесконечного потока:

- A) Вернёт `undefined`
- B) Никогда не разрешится
- C) Вернёт первое
- D) Отклонится сразу

<details><summary>Ответ</summary>

**B.** Ждёт `complete`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Повторный `unsubscribe()`:

- A) Повторяет teardown
- B) Переподписывает
- C) Ничего не делает
- D) Выбрасывает ошибку

<details><summary>Ответ</summary>

**C.** Подписка уже закрыта.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Производитель в цикле без проверки `closed`, стоит `take(1)`:

- A) Остановится после первого
- B) Выбросит ошибку
- C) Зависнет всегда
- D) Цикл выполнится целиком

<details><summary>Ответ</summary>

**D.** JavaScript не прерывает функцию.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Отписка от `from(fetchPromise)`:

- A) Не отменяет запрос
- B) Отменяет запрос
- C) Отклоняет промис
- D) Повторяет запрос

<details><summary>Ответ</summary>

**A.** Промис не отменяется.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `source$.subscribe(() => sub.unsubscribe())` на синхронном источнике:

- A) Отпишется до первого значения
- B) `sub` ещё не объявлен, будет ошибка
- C) Работает
- D) Ничего не получит

<details><summary>Ответ</summary>

**B.** Присваивание происходит после возврата `subscribe`.
→ [Экспертная теория](expert.ru.md)

</details>
