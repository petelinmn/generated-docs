---
title: "Алертинг: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 06-alerting
part: 2
tags: [observability, alerting, alertmanager, prometheus, promtool]
versions: "Prometheus 3.17, Alertmanager 0.35, OpenTelemetry Python 1.46, Collector 0.167"
status: draft
updated: 2026-12-16
---

# Алертинг: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Путь алерта

Prometheus вычисляет правила с интервалом `evaluation_interval` и отправляет активные алерты в Alertmanager. Тот:

1. **группирует** по `group_by` и ждёт `group_wait`, чтобы собрать соседние;
2. **подавляет** по `inhibit_rules` и применяет **silences**;
3. выбирает получателя по дереву маршрутов: первый подходящий дочерний маршрут, если не задано `continue: true`;
4. повторяет каждые `repeat_interval`, пока алерт активен.

## Отсутствие данных

Если ряд исчез, выражение ничего не возвращает и алерт гаснет. Для «метрики пропали» нужен `absent()`.

## Высокая доступность

Несколько Prometheus шлют одно и то же всем экземплярам Alertmanager; те объединяются в кластер и устраняют дубликаты.

## Справочник

| Параметр | Смысл |
|---|---|
| `for`, `keep_firing_for` | задержка срабатывания и снятия |
| `group_wait` | пауза перед первым уведомлением группы |
| `group_interval` | пауза перед уведомлением о новых алертах группы |
| `repeat_interval` | повтор напоминания |
| `inhibit_rules` | подавить следствия при активной причине |
| silence | временное отключение по меткам |

| Команда | Действие |
|---|---|
| `promtool check rules` | синтаксис |
| `promtool test rules` | юнит-тесты |
| `amtool check-config` | конфигурация Alertmanager |
| `amtool config routes test` | получатель для меток |

## Подвохи

### Подвох 1. Алерт без `for`

Одиночный всплеск будит человека.

### Подвох 2. Слишком длинный `for`

При мигающем условии счётчик сбрасывается, и алерт не срабатывает никогда.

### Подвох 3. Алерт на причины, а не симптомы

Высокий CPU без влияния на пользователей — шум.

## Чек-лист code review

- [ ] Алерт требует действия
- [ ] Есть ссылка на runbook
- [ ] Выдержка подобрана
- [ ] Правила покрыты тестами
- [ ] Маршрут проверен `amtool`
- [ ] Есть алерт на пропажу данных

## Вопросы с собеседований

**1. Что такое pending и firing?**

<details><summary>Ответ</summary>

Условие истинно, но `for` не прошёл; и прошёл.

</details>

**2. Зачем Alertmanager отдельно?**

<details><summary>Ответ</summary>

Группировка, подавление, маршруты, дедупликация.

</details>

**3. Что такое inhibition?**

<details><summary>Ответ</summary>

Подавление одних алертов при наличии других.

</details>

**4. Чем silence отличается?**

<details><summary>Ответ</summary>

Временный и ручной.

</details>

**5. Подвох: что будет, если метрика пропала?**

<details><summary>Ответ</summary>

Обычный алерт погаснет; нужен `absent`.

</details>

**6. Как протестировать правило?**

<details><summary>Ответ</summary>

`promtool test rules`.

</details>

**7. Какой алерт хороший?**

<details><summary>Ответ</summary>

О симптоме, требующий действия, с инструкцией.

</details>

**8. Что делает `group_by`?**

<details><summary>Ответ</summary>

Объединяет алерты в одно уведомление.

</details>

**9. Что в `labels`, а что в `annotations`?**

<details><summary>Ответ</summary>

Идентификация и маршрут против описания.

</details>

**10. Что такое alert fatigue?**

<details><summary>Ответ</summary>

Привыкание к шуму, при котором пропускают важное.

</details>

## Шпаргалка

```text
alert = expr + for + labels + annotations
promtool test rules; amtool config routes test
Alertmanager: group, inhibit, silence, route, repeat
page on symptoms, not causes
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Prometheus: Alerting rules](https://prometheus.io/docs/prometheus/latest/configuration/alerting_rules/)
- [Prometheus: Unit testing rules](https://prometheus.io/docs/prometheus/latest/configuration/unit_testing_rules/)
- [Alertmanager](https://prometheus.io/docs/alerting/latest/alertmanager/)
- [Alertmanager configuration](https://prometheus.io/docs/alerting/latest/configuration/)
