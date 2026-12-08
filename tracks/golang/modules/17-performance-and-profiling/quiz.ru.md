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
updated: 2026-12-08
---

# Квиз: 17 · Производительность и профилирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Запустить бенчмарки:

- A) `go vet -bench`
- B) `go test -bench=.`
- C) `go bench`
- D) `go run -bench`

<details><summary>Ответ</summary>

**B.** Без `-bench` они пропускаются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `allocs/op` показывает:

- A) Число горутин
- B) Число итераций
- C) Число выделений в куче на итерацию
- D) Байты на итерацию

<details><summary>Ответ</summary>

**C.** Байты — это `B/op`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Функция с большим `cum` и нулевым `flat`:

- A) Не выполняется
- B) Сама самая медленная
- C) Простаивает на вводе-выводе
- D) Тратит время в вызываемых ею

<details><summary>Ответ</summary>

**D.** Собственных инструкций почти нет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Частые сборки мусора. Смотреть:

- A) `alloc_space`
- B) `inuse_space`
- C) `threadcreate`
- D) `mutex`

<details><summary>Ответ</summary>

**A.** Частоту задаёт скорость выделения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Запросы медленные, CPU простаивает:

- A) `-gcflags=-m`
- B) Трассировка и профили `block`, `mutex`
- C) Только CPU-профиль
- D) PGO

<details><summary>Ответ</summary>

**B.** CPU-профиль не видит ожидания.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `import _ "net/http/pprof"` в сервере с `DefaultServeMux`:

- A) Включает профиль в файл
- B) Ускоряет сервер
- C) Публикует отладочные адреса
- D) Ничего не делает

<details><summary>Ответ</summary>

**C.** Пакет регистрирует обработчики при импорте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Один прогон показал +3%:

- A) Доказанное ускорение
- B) Ошибка компилятора
- C) Нужно `-race`
- D) Это может быть шумом

<details><summary>Ответ</summary>

**D.** Повторите с `-count` и `benchstat`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Файл для PGO по умолчанию:

- A) `default.pgo` в пакете `main`
- B) `go.pgo` в корне системы
- C) `pgo.yaml`
- D) `go.sum`

<details><summary>Ответ</summary>

**A.** `-pgo=auto` ищет его там.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Профиль для PGO лучше брать:

- A) Из профиля кучи
- B) Из production или близкой нагрузки
- C) Из юнит-тестов
- D) Из пустого запуска

<details><summary>Ответ</summary>

**B.** Нужны настоящие горячие пути.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Профиль кучи по умолчанию:

- A) Показывает стек горутин
- B) Включает память C
- C) Выборочный
- D) Учитывает каждое выделение

<details><summary>Ответ</summary>

**C.** Частота — `MemProfileRate`.
→ [Экспертная теория](expert.ru.md)

</details>
