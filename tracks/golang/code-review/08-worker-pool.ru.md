---
title: "08 · Пул обработчиков"
lang: ru
track: golang
kind: code-review
doc: task
slug: 08-worker-pool
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 08 · Пул обработчиков 🟡

🌐 **Русский** · [English](08-worker-pool.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Функция обрабатывает задания несколькими горутинами. Требования:

- Результаты — в порядке заданий.
- Одновременно работает не больше `workers` горутин; `workers` меньше 1 считается за 1.
- Первая ошибка возвращается вызывающему; после неё новые задания не начинаются.
- Функция не оставляет работающих горутин и не зависает ни при каких входных данных.

## Код

`workerpool.go`:

```go
package workerpool

import "sync"

func Process(jobs []int, workers int, work func(int) (int, error)) ([]int, error) {
	input := make(chan int)
	errs := make(chan error)
	var results []int
	var wg sync.WaitGroup

	for i := 0; i < workers; i++ {
		go func() {
			wg.Add(1)
			defer wg.Done()
			for job := range input {
				result, err := work(job)
				if err != nil {
					errs <- err
					return
				}
				results = append(results, result)
			}
		}()
	}

	for _, job := range jobs {
		input <- job
	}
	close(input)
	wg.Wait()

	select {
	case err := <-errs:
		return nil, err
	default:
		return results, nil
	}
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · блокер · отправка ошибки блокируется навсегда**

Канал без буфера, а читают из него только после `wg.Wait`. Обработчик зависает на отправке, `Done` не вызывается — взаимная блокировка. И даже с буфером все обработчики после ошибки уходят, а отправка заданий зависает. Храни первую ошибку через `sync.Once`.

**Комментарий к PR:** «Блокер: deadlock на первой же ошибке»

</details>

<details><summary>Проблема 2</summary>

**Строка 11 · важно · при `workers < 1` функция зависает**

Обработчиков нет, и первая отправка в `input` блокируется навсегда. Ограничь снизу: `max(workers, 1)`.

**Комментарий к PR:** «`max(workers, 1)`»

</details>

<details><summary>Проблема 3</summary>

**Строка 13 · блокер · `Add` внутри горутины**

`Wait` может выполниться раньше, чем горутина успеет вызвать `Add`, и вернуться до окончания работы. `Add` вызывают до `go`, а в новом коде удобнее `wg.Go`.

**Комментарий к PR:** «Блокер: гонка `Add`/`Wait`, используй `wg.Go`»

</details>

<details><summary>Проблема 4</summary>

**Строка 21 · блокер · гонка данных и произвольный порядок**

Несколько горутин одновременно делают `append` в один срез: результаты теряются. Порядок зависит от скорости. Выдели `results` длиной `len(jobs)` и пиши по индексу задания.

**Комментарий к PR:** «Блокер: гонка на `results`; пиши по индексу»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 29.** Канал закрывает отправитель, и делает это один раз после всех отправок — так обработчики выходят из `range`. Это правильно.

</details>

<details><summary>Замечания вне счёта</summary>

Переменная `i` в цикле запуска горутин не используется внутри них; с Go 1.22 захват переменной цикла и так безопасен. Нет `context` для отмены.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/workerpool/workerpool.go](code/fixed/workerpool/workerpool.go), [code/tests/workerpool/workerpool_test.go](code/tests/workerpool/workerpool_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/workerpool
```

</details>

<details><summary>Связанные материалы</summary>

- [09 · Горутины и каналы](../modules/09-goroutines-and-channels/overview.ru.md)
- [16 · Планировщик и модель памяти](../modules/16-scheduler-and-memory-model/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [sync.WaitGroup](https://pkg.go.dev/sync#WaitGroup)
- [Go Concurrency Patterns: Pipelines](https://go.dev/blog/pipelines)

</details>
