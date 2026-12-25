---
title: "Миграция с монолита: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Миграция с монолита: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): strangler fig, anti-corruption layer, ветвление по абстракции, теневой режим.

## Порядок выноса

Критерии выбора первой части:

| Критерий | Почему |
|---|---|
| частые изменения | быстрее окупается независимый выпуск |
| разные требования к масштабу | отдельное масштабирование |
| чёткие границы | меньше связей придётся рвать |
| небольшой риск | первый опыт на безопасной части |

Не начинают с ядра бизнеса и не с самой запутанной части: сначала нужны опыт и инфраструктура (шлюз, наблюдаемость, развёртывание).

## Вынос данных по шагам

1. Сервис читает данные монолита через слой перевода.
2. Заводят собственное хранилище, данные копируют (первичная загрузка и непрерывная синхронизация, например по событиям).
3. Сверяют: обе копии дают одинаковые ответы.
4. Переключают запись на сервис; монолит читает через API сервиса.
5. Удаляют данные из монолита.

На шагах 2–4 возможна двойная запись; её лучше строить через outbox и события ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)), а не двумя независимыми записями.

## Теневой режим и сравнение

Реальные запросы дублируются в новую реализацию, результаты сравниваются, расхождения логируются и анализируются. Побочные эффекты нового кода в теневом режиме отключают (не отправлять письма, не списывать деньги).

## Паттерн «перехват»

Для сложных мест вместо фасада перед монолитом иногда ставят перехватчик внутри: через события или базу монолита. Это временная мера; она растёт в долг, если не удалить.

## Теневое сравнение на модели

Перед переключением новый код получает те же запросы, что и старый, но отвечает по-прежнему старый.

```python
# Shadow mode: the old code answers, the new one is only compared with it.
def old_total(items, coupon):
    total = sum(items)
    if coupon and total >= 100:         # a rule nobody wrote down
        total -= total * 10 // 100
    return total

def new_total(items, coupon):
    total = sum(items)
    if coupon:
        total -= total * 10 // 100
    return total

mismatches = []

def handle(request):
    answer = old_total(*request)
    try:
        candidate = new_total(*request)
        if candidate != answer:
            mismatches.append((request, answer, candidate))
    except Exception as error:          # the new code must not break the request
        mismatches.append((request, answer, repr(error)))
    return answer

requests = [([60, 70], True), ([30, 20], True), ([200], False), ([99], True), ([100], True)]
for r in requests:
    handle(r)
print(f"compared {len(requests)}, differ {len(mismatches)}")
for request, old, new in mismatches:
    print(f"  items={request[0]} coupon={request[1]}: old={old} new={new}")
```

Вывод:

```text
compared 5, differ 2
  items=[30, 20] coupon=True: old=50 new=45
  items=[99] coupon=True: old=99 new=90
```

Расхождения нашли правило, которого нет ни в одном описании: скидка действует только от 100. Запрос с суммой ровно 100 совпал, поэтому граница именно такая. Ошибка нового кода перехватывается: теневой путь не должен влиять на ответ.

Теневой вызов выполняют асинхронно, чтобы не добавлять задержку, и без побочных эффектов: письма, списания и записи новый код в этом режиме не делает. Сравнение нормализуют — порядок элементов, время, сгенерированные идентификаторы различаются всегда. Каждое расхождение разбирают: иногда ошибается как раз старый код, и это решение бизнеса — переносить ошибку или исправлять.

## Когда использовать

| Ситуация | Подход |
|---|---|
| новый сервис должен знать данные монолита | чтение через слой перевода, затем собственное хранилище |
| выпуск нового сервиса рискован | теневой режим без побочных эффектов |
| нужна двойная запись | через outbox и события |
| часть монолита почти не меняется | оставить, не выносить |
| не подходит: две системы пишут одни и те же данные без правил | расхождения и конфликты |

## Попробуйте сами

1. Зачем в теневом режиме отключать побочные эффекты?
2. Что сверяют перед переключением записи?
3. Почему не начинают с ядра бизнеса?

<details><summary>Ответы</summary>

1. Чтобы пробный запуск не отправлял письма и не списывал деньги дважды.
2. Что обе копии данных дают одинаковые ответы на одни и те же запросы.
3. Риск максимален, а инфраструктура и опыт команды ещё не готовы.

</details>

## Типичные ошибки

- ❌ Двойная запись без согласования.
- ❌ Теневой режим с реальными побочными эффектами.
- ❌ Временный перехватчик становится постоянным.

## Связанные материалы

- [Предыдущий модуль: развёртывание](../12-deployment/overview.ru.md)
- Следующий модуль: [14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [Martin Fowler. StranglerFigApplication](https://martinfowler.com/bliki/StranglerFigApplication.html)
- [Microsoft. Strangler Fig pattern](https://learn.microsoft.com/azure/architecture/patterns/strangler-fig)
- [Microsoft. Anti-corruption Layer pattern](https://learn.microsoft.com/azure/architecture/patterns/anti-corruption-layer)
- [Martin Fowler. BranchByAbstraction](https://martinfowler.com/bliki/BranchByAbstraction.html)
