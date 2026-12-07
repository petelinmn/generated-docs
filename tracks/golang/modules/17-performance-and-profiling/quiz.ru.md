---
title: "Квиз: 17 · Производительность и профилирование"
lang: ru
track: golang
kind: module
doc: quiz
slug: 17-performance-and-profiling
part: 3
tags: [golang, performance, benchmarking, profiling, pprof, pgo]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 17 · Производительность и профилирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `allocs/op` показывает:

- A) Число итераций
- B) Число выделений в куче на итерацию
- C) Байты на итерацию
- D) Число горутин

<details><summary>Ответ</summary>

**B.** Байты — это `B/op`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Функция с большим `cum` и нулевым `flat`:

- A) Сама самая медленная
- B) Простаивает на вводе-выводе
- C) Тратит время в вызываемых ею
- D) Не выполняется

<details><summary>Ответ</summary>

**C.** Собственных инструкций почти нет.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Частые сборки мусора. Смотреть:

- A) `inuse_space`
- B) `threadcreate`
- C) `mutex`
- D) `alloc_space`

<details><summary>Ответ</summary>

**D.** Частоту задаёт скорость выделения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Запросы медленные, CPU простаивает:

- A) Трассировка и профили `block`, `mutex`
- B) Только CPU-профиль
- C) PGO
- D) `-gcflags=-m`

<details><summary>Ответ</summary>

**A.** CPU-профиль не видит ожидания.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `import _ "net/http/pprof"` в сервере с `DefaultServeMux`:

- A) Ускоряет сервер
- B) Публикует отладочные адреса
- C) Ничего не делает
- D) Включает профиль в файл

<details><summary>Ответ</summary>

**B.** Пакет регистрирует обработчики при импорте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Один прогон показал +3%:

- A) Ошибка компилятора
- B) Нужно `-race`
- C) Это может быть шумом
- D) Доказанное ускорение

<details><summary>Ответ</summary>

**C.** Повторите с `-count` и `benchstat`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Файл для PGO по умолчанию:

- A) `go.pgo` в корне системы
- B) `pgo.yaml`
- C) `go.sum`
- D) `default.pgo` в пакете `main`

<details><summary>Ответ</summary>

**D.** `-pgo=auto` ищет его там.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Профиль для PGO лучше брать:

- A) Из production или близкой нагрузки
- B) Из юнит-тестов
- C) Из пустого запуска
- D) Из профиля кучи

<details><summary>Ответ</summary>

**A.** Нужны настоящие горячие пути.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Профиль кучи по умолчанию:

- A) Включает память C
- B) Выборочный
- C) Учитывает каждое выделение
- D) Показывает стек горутин

<details><summary>Ответ</summary>

**B.** Частота — `MemProfileRate`.
→ [Экспертная теория](expert.ru.md)

</details>
