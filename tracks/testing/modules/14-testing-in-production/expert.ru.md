---
title: "Тестирование в production: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Тестирование в production: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что делает проверки безопасными

| Механизм | Что ограничивает |
|---|---|
| доля трафика | число пострадавших |
| автоматический откат | длительность |
| выключатель флага | время реакции |
| изоляция тестовых данных | порчу данных |
| SLO и бюджет ошибок | общий риск |

## Долг флагов

Каждый флаг удваивает пути кода. Временные флаги раскатки удаляют после полного включения, иначе комбинации никто не тестирует.

## Справочник

| Подход | Риск | Когда |
|---|---|---|
| feature flag | низкий при быстрой отмене | постепенное включение |
| canary | доля трафика | новая версия |
| blue-green | переключение целиком | быстрый откат |
| shadow | нет влияния на ответ | переписывание логики |
| synthetic | минимальный | постоянный контроль |
| chaos | контролируемый | устойчивость |

Инструменты: LaunchDarkly, OpenFeature, Argo Rollouts, Flagger, Chaos Mesh, Azure Chaos Studio.

## Подвохи

### Подвох 1. Встроенный `hash()` для корзины

В Python он разный в разных процессах — пользователь будет «прыгать». Берите устойчивый хэш.

### Подвох 2. Теневая запись

Теневой вызов, который пишет в БД или платит, — настоящая операция.

### Подвох 3. Только технические метрики

Ошибок нет, а конверсия упала: смотрите и бизнес-показатели.

## Чек-лист code review

- [ ] Есть быстрый откат или выключатель
- [ ] Метрики и пороги заданы заранее
- [ ] Раскатка поэтапная
- [ ] Тестовые данные помечены
- [ ] Теневой код без побочных эффектов
- [ ] Временные флаги имеют срок удаления

## Вопросы с собеседований

**1. Зачем тестировать в production?**

<details><summary>Ответ</summary>

Трафик и данные не воспроизвести полностью.

</details>

**2. Что такое canary?**

<details><summary>Ответ</summary>

Новая версия на малой доле трафика.

</details>

**3. Чем отличается blue-green?**

<details><summary>Ответ</summary>

Переключение всего трафика между двумя средами.

</details>

**4. Что такое shadow testing?**

<details><summary>Ответ</summary>

Новый код выполняется без влияния на ответ.

</details>

**5. Подвох: заменяет ли это тесты до релиза?**

<details><summary>Ответ</summary>

Нет, это дополнительный слой.

</details>

**6. Что такое feature flag?**

<details><summary>Ответ</summary>

Переключатель поведения без деплоя.

</details>

**7. Принцип chaos engineering?**

<details><summary>Ответ</summary>

Проверять гипотезу об устойчивости контролируемым сбоем.

</details>

**8. Что такое synthetic monitoring?**

<details><summary>Ответ</summary>

Регулярные искусственные сценарии снаружи.

</details>

**9. Как выбрать долю canary?**

<details><summary>Ответ</summary>

Чтобы набралось достаточно запросов и риск был приемлем.

</details>

**10. Почему A/B не то же, что canary?**

<details><summary>Ответ</summary>

Разные цели: продукт и безопасность релиза.

</details>

## Шпаргалка

```text
flags: stable hash -> percent rollout, kill switch
canary: compare with baseline, require enough traffic
shadow: compute, compare, never write
chaos: hypothesis, small blast radius, abort button
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
