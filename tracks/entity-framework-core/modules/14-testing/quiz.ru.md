---
title: "Квиз: тестирование"
lang: ru
track: entity-framework-core
kind: module
doc: quiz
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
status: draft
updated: 2026-12-15
---

# Квиз: тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что произойдёт при сохранении двух пользователей с одним `Email` на InMemory при уникальном индексе?

- A) `DbUpdateException`
- B) обе строки сохранятся
- C) сохранится одна
- D) `InvalidOperationException`

<details><summary>Ответ</summary>

**B.** Проверено: 2 строки. InMemory не применяет ограничения.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что с `BeginTransaction()` на InMemory?

- A) работает
- B) `InvalidOperationException`
- C) игнорируется
- D) требует пакет

<details><summary>Ответ</summary>

**B.** Проверено: исключение.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что держит SQLite in-memory базу живой?

- A) имя базы
- B) открытое соединение
- C) файл
- D) первый контекст

<details><summary>Ответ</summary>

**B.** Закрыли соединение — база исчезла.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Почему не мокать `DbSet<T>`?

- A) это медленно
- B) LINQ в памяти ведёт себя не как SQL
- C) это запрещено
- D) нет пакета

<details><summary>Ответ</summary>

**B.** Запрос, не транслируемый в SQL, пройдёт на моке.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Как сделать время детерминированным в тесте?

- A) `Thread.Sleep`
- B) принимать `TimeProvider`
- C) `DateTime.Now`
- D) читать из базы

<details><summary>Ответ</summary>

**B.** `FixedClock` в тесте, `TimeProvider.System` в проде.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что показал тест отката: `(1, 0)`?

- A) внутри транзакции 1 строка, после отката 0
- B) вставка не сработала
- C) откат не нужен
- D) база повреждена

<details><summary>Ответ</summary>

**A.** Изоляция без очистки.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько команд у охранного теста для версии с N+1 на трёх пользователях?

- A) 1
- B) 3
- C) 4
- D) 0

<details><summary>Ответ</summary>

**C.** Один запрос пользователей и по одному на каждого.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `Register` при повторной регистрации того же адреса?

- A) `true`
- B) `false`, строка одна
- C) исключение
- D) `null`

<details><summary>Ответ</summary>

**B.** `(true, false, 1)`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Какое условие у стратегии «откат транзакции»?

- A) код не фиксирует свою транзакцию
- B) нужен Docker
- C) только InMemory
- D) нет условий

<details><summary>Ответ</summary>

**A.** Иначе данные останутся в базе.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему `("old@x", "new@x")` после `ExecuteUpdate` из другого контекста?

- A) баг
- B) отслеживаемый экземпляр хранит старое значение, `AsNoTracking` читает базу
- C) кэш второго уровня
- D) нужен `Refresh`

<details><summary>Ответ</summary>

**B.** Решение: новый контекст или `ChangeTracker.Clear()`.
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 В каком порядке очищать таблицы `Users` и `Posts`?

- A) сначала `Users`
- B) сначала `Posts`
- C) любом
- D) параллельно

<details><summary>Ответ</summary>

**B.** Дочерние строки раньше родительских.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что не поймает тест на `EnsureCreated`?

- A) отсутствие таблицы
- B) сломанную миграцию
- C) уникальный индекс
- D) внешний ключ

<details><summary>Ответ</summary>

**B.** `EnsureCreated` не использует миграции.
→ [Экспертная](expert.ru.md)

</details>
