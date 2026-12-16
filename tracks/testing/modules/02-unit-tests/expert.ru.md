---
title: "Юнит-тесты: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 02-unit-tests
part: 1
tags: [unit-testing, pytest, xunit, parametrized-tests, fixtures]
versions: "pytest 9, xUnit v3, .NET 11, Python 3.15"
status: draft
updated: 2026-12-16
---

# Юнит-тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как pytest находит фикстуры

Имя параметра теста — это имя фикстуры. pytest строит граф зависимостей (`session` зависит от `server`), создаёт объекты в порядке зависимостей, кэширует их на время `scope` и вызывает уборку в обратном порядке. Фикстура с широким `scope` не может зависеть от фикстуры с узким.

## Параллельность в xUnit

Тесты **одного класса** выполняются по очереди, классы из разных коллекций — параллельно. Класс без `[Collection]` сам образует коллекцию. Поэтому общее статическое состояние даёт нестабильные падения. Отменять долгие операции помогает `TestContext.Current.CancellationToken`.

pytest по умолчанию выполняет тесты по одному; параллельность добавляет плагин `pytest-xdist` (`-n auto`), где у каждого процесса свои фикстуры `session`.

## Справочник

| Задача | pytest | xUnit v3 |
|---|---|---|
| параметры | `@pytest.mark.parametrize` | `[Theory]` + `[InlineData]`, `[MemberData]`, `[ClassData]` |
| пропуск | `@pytest.mark.skip`, `skipif` | `[Fact(Skip = "…")]`, `Assert.Skip(…)` |
| метки | `@pytest.mark.slow`, `-m` | `[Trait("Category", "Slow")]` |
| ожидаемое падение | `@pytest.mark.xfail` | — |
| таймаут | плагин `pytest-timeout` | `[Fact(Timeout = 5000)]` для async-тестов |
| вывод из теста | `print`, `-s` | `ITestOutputHelper` |
| коллекции | `assert a == b` | `Assert.Equal`, `Assert.Contains`, `Assert.Single`, `Assert.Empty` |
| все проверки сразу | плагины | `Assert.Multiple(…)` |

Запуск: `pytest -k withdraw`, `pytest -x` (стоп на первом), `pytest --lf` (только упавшие), `dotnet test`.

## Подвохи

### Подвох 1. Изменяемый объект в фикстуре `module`

Тесты начинают влиять друг на друга. Широкий `scope` — только для неизменяемого или дорогого и сбрасываемого.

### Подвох 2. `pytest.raises` вокруг нескольких строк

Исключение из подготовки тоже «пройдёт» тест. Внутри блока оставляйте одну строку.

### Подвох 3. `async void` в xUnit v3

Не поддерживается: тест падает сразу. Возвращайте `Task` или `ValueTask`.

## Чек-лист code review

- [ ] Один тест — одно поведение
- [ ] Похожие случаи параметризованы
- [ ] Фикстуры с минимальным `scope`
- [ ] Уборка через `yield` / `Dispose`
- [ ] Нет `if` и циклов в теле теста
- [ ] Нет общего статического состояния

## Вопросы с собеседований

**1. Что такое фикстура?**

<details><summary>Ответ</summary>

Подготовленное окружение теста и его уборка.

</details>

**2. Зачем параметризация?**

<details><summary>Ответ</summary>

Одна проверка на многих входах с отдельным результатом по каждому.

</details>

**3. Чем `[Fact]` отличается от `[Theory]`?**

<details><summary>Ответ</summary>

`Theory` получает данные и выполняется по разу на набор.

</details>

**4. Когда выполняется код после `yield`?**

<details><summary>Ответ</summary>

После окончания `scope` фикстуры, и при падении теста тоже.

</details>

**5. Подвох: общие ли поля у тестов одного класса xUnit?**

<details><summary>Ответ</summary>

Нет, на каждый тест новый экземпляр.

</details>

**6. Для чего `conftest.py`?**

<details><summary>Ответ</summary>

Общие фикстуры и настройки папки.

</details>

**7. Как проверить вывод в консоль?**

<details><summary>Ответ</summary>

`capsys` в pytest; в C# лучше внедрить `TextWriter`.

</details>

**8. Что такое `IClassFixture<T>`?**

<details><summary>Ответ</summary>

Один экземпляр `T` на все тесты класса.

</details>

**9. Выполняются ли тесты параллельно?**

<details><summary>Ответ</summary>

xUnit — разные коллекции параллельно; pytest — только с xdist.

</details>

**10. Нужно ли тестировать приватные методы?**

<details><summary>Ответ</summary>

Проверяйте через публичный API; потребность тестировать приватное говорит о дизайне.

</details>

## Шпаргалка

```text
pytest: fixture, yield, parametrize, tmp_path, monkeypatch, capsys, conftest.py
pytest -k name | -x | --lf | -m mark
xUnit v3: [Fact], [Theory]+[InlineData|MemberData], ctor/Dispose, IClassFixture<T>
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [pytest: How to use fixtures](https://docs.pytest.org/en/stable/how-to/fixtures.html)
- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [xUnit.net: Shared context between tests](https://xunit.net/docs/shared-context)
- [xUnit.net: What is new in v3](https://xunit.net/docs/getting-started/v3/whats-new)
