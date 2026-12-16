---
title: "Расследование инцидентов: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Расследование инцидентов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Метод

Симптом → гипотеза → проверка, которая может её опровергнуть → следующий шаг. Записывайте хронологию по ходу: потом она не восстановится.

## Ловушки

- совпадение по времени не доказывает причину (проверьте контрольную группу: здесь — версия 1.8.2);
- подтверждающее искажение: ищут только доказательства своей версии;
- несколько изменений сразу мешают понять, что помогло.

## Постмортем

Влияние, хронология, причины и способствующие факторы, что помогло и мешало, действия с владельцами и сроками. Формулировки — о системе, а не о людях.

## Справочник

| Метрика процесса | Смысл |
|---|---|
| время обнаружения | от начала до алерта |
| время реакции | от алерта до человека |
| время восстановления | до возвращения сервиса |

| Артефакт | Назначение |
|---|---|
| runbook | что делать при конкретном алерте |
| хронология | что и когда происходило |
| постмортем | выводы и задачи |

## Подвохи

### Подвох 1. Искать причину вместо смягчения

Пользователи страдают, пока идёт отладка.

### Подвох 2. Все меняют всё одновременно

Непонятно, что сработало, и появляются новые поломки.

### Подвох 3. Постмортем с виноватым

В следующий раз об ошибке промолчат.

## Чек-лист code review

- [ ] Есть ведущий
- [ ] Сначала смягчение
- [ ] Хронология записывается
- [ ] Статус сообщается регулярно
- [ ] Восстановление подтверждено метриками
- [ ] Действия из постмортема имеют владельцев

## Вопросы с собеседований

**1. Что делать первым?**

<details><summary>Ответ</summary>

Оценить влияние и смягчить.

</details>

**2. Кто такой incident commander?**

<details><summary>Ответ</summary>

Координатор, а не главный отладчик.

</details>

**3. Что такое runbook?**

<details><summary>Ответ</summary>

Инструкция для алерта.

</details>

**4. Что такое blameless postmortem?**

<details><summary>Ответ</summary>

Разбор без поиска виноватых.

</details>

**5. Подвох: корреляция равна причине?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Что проверить в первую очередь?**

<details><summary>Ответ</summary>

Недавние изменения.

</details>

**7. Как убедиться, что всё починили?**

<details><summary>Ответ</summary>

SLI вернулся к норме.

</details>

**8. Зачем хронология?**

<details><summary>Ответ</summary>

Для разбора и передачи дежурства.

</details>

**9. Когда откатывать?**

<details><summary>Ответ</summary>

Если инцидент совпал с выкаткой и откат безопасен.

</details>

**10. Что такое MTTR?**

<details><summary>Ответ</summary>

Среднее время восстановления; полезно смотреть и на распределение.

</details>

## Шпаргалка

```text
impact -> commander -> mitigate -> communicate -> root cause -> postmortem
ask: what changed?
hypothesis -> test that could disprove it
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
