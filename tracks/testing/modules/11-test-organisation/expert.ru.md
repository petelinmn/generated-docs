---
title: "Организация тестов: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Организация тестов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как xdist делит работу

`-n 4` запускает 4 процесса-исполнителя; каждый сам собирает тесты, а главный раздаёт их порциями. Фикстуры `session` создаются **в каждом процессе**, поэтому общие ресурсы (порт, база) должны зависеть от `worker_id`.

## Бюджет скорости

Обратная связь локально — секунды, в PR — минуты. Распределение по этапам: быстрые тесты на каждый коммит, интеграционные на PR, E2E и нагрузочные по расписанию или перед релизом. Делить набор на шарды в CI помогает `pytest --splits` (плагины) или матрица job.

## Справочник

| Задача | pytest | dotnet |
|---|---|---|
| выбор по метке | `-m "not slow"` | `--filter-not-trait "Category=Slow"` (MTP) |
| по имени | `-k` | `--filter-method` |
| параллельно | `-n auto` | по умолчанию по коллекциям |
| медленные | `--durations=10` | отчёт TRX |
| покрытие | `--cov=shop` | `dotnet test --coverage` (расширение MTP) |
| общие настройки | `pytest.ini`, `conftest.py` | `Directory.Build.props`, `xunit.runner.json` |

## Подвохи

### Подвох 1. Object Mother на все случаи

Одна огромная фабрика с десятком вариантов становится связующим звеном всех тестов. Билдер с явными переопределениями гибче.

### Подвох 2. Параллельность и общий файл

Тесты, пишущие в один путь, падают только с `-n`.

### Подвох 3. Помощники со скрытыми проверками

Проверка внутри helper без говорящего имени затрудняет разбор. Называйте `assert_order_is_paid`.

## Чек-лист code review

- [ ] Данные создаются билдерами
- [ ] Важные для теста значения видны в тесте
- [ ] Медленные тесты помечены
- [ ] Набор проходит параллельно
- [ ] Структура тестов повторяет структуру кода
- [ ] Мёртвые тесты и пропуски без причины удалены

## Вопросы с собеседований

**1. Что такое test data builder?**

<details><summary>Ответ</summary>

Создание объектов с разумными значениями по умолчанию.

</details>

**2. Где хранить общие фикстуры?**

<details><summary>Ответ</summary>

`conftest.py`, в .NET — fixtures и общий проект.

</details>

**3. Зачем маркеры?**

<details><summary>Ответ</summary>

Выбирать подмножества: быстрые, интеграционные.

</details>

**4. Как ускорить набор?**

<details><summary>Ответ</summary>

Параллельность, меньше медленных тестов, общие тяжёлые ресурсы.

</details>

**5. Подвох: сколько раз выполнится `session`-фикстура с `-n 4`?**

<details><summary>Ответ</summary>

Четыре — по разу в каждом процессе.

</details>

**6. Как называть тесты?**

<details><summary>Ответ</summary>

По поведению и условию.

</details>

**7. Что делать с пропущенными тестами?**

<details><summary>Ответ</summary>

Указать причину и срок или удалить.

</details>

**8. Нужно ли DRY в тестах?**

<details><summary>Ответ</summary>

Умеренно: читаемость важнее.

</details>

**9. Где запускать E2E?**

<details><summary>Ответ</summary>

Отдельным этапом.

</details>

**10. Как найти самые медленные?**

<details><summary>Ответ</summary>

`--durations`.

</details>

## Шпаргалка

```text
builders: defaults + explicit overrides
pytest.ini: markers, --strict-markers
-m "not slow" | -k name | -n auto | --durations=10
session fixtures are per xdist worker
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [pytest: Good integration practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
- [pytest: Marks](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest-xdist](https://pytest-xdist.readthedocs.io/en/stable/)
- [.NET: Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
