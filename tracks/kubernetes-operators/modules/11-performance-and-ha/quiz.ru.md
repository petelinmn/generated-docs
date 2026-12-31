---
title: "Квиз: 11 · Производительность и отказоустойчивость"
lang: ru
track: kubernetes-operators
kind: module
doc: quiz
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Производительность и отказоустойчивость

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько запросов к API-серверу создаст 200 вызовов `Get` клиентом менеджера для уже кэшированного типа?

- A) 200
- B) 1
- C) 0
- D) зависит от числа потоков

<details>
<summary>Ответ</summary>


**C.** Чтение идёт из памяти. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Код обновил магазин и сразу прочитал старое значение. Это ошибка сервера?

<details>
<summary>Ответ</summary>


Нет: кэш ещё не получил событие об изменении. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Включено 10 потоков. Могут ли два из них одновременно обрабатывать магазин `main`?

<details>
<summary>Ответ</summary>


Нет: очередь не выдаёт ключ, пока он в работе. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Запустили три реплики, скорость не изменилась. Почему?

<details>
<summary>Ответ</summary>


Активна только та, что держит аренду; остальные ждут. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `MatchingFields` работает с клиентом менеджера и не работает с `APIReader`?

<details>
<summary>Ответ</summary>


Индекс есть только в кэше; сервер такого поля отбора не знает. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 После одного `r.Get` для `Secret` память выросла вдесятеро. Почему?

<details>
<summary>Ответ</summary>


Кэш загрузил все `Secret`, до которых дотянулся. Нужен отбор или отключение кэша для этого типа. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Кэш ограничен меткой. `Get` говорит `NotFound`, а `Create` — `AlreadyExists`. Что произошло?

<details>
<summary>Ответ</summary>


Объект есть, но без метки: кэш его не видит. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 По каким метрикам отличить долгую очередь от долгого прохода?

<details>
<summary>Ответ</summary>


`workqueue_depth` и время ожидания против `controller_runtime_reconcile_time_seconds`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему выбор лидера не заменяет проверку `resourceVersion`?

<details>
<summary>Ответ</summary>


Замерший лидер может отправить запрос уже после смены; отклонит его только проверка версии. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что делает `SyncPeriod`?

<details>
<summary>Ответ</summary>


Повторно отправляет в очередь объекты из кэша; сервер заново не читается. → [Экспертная теория](expert.ru.md)


</details>
