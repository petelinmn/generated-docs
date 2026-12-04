---
title: "Квиз: Тестирование с pytest"
lang: ru
track: python
kind: module
doc: quiz
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Квиз: Тестирование с pytest

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какую функцию pytest найдёт в файле `test_calc.py`?

- A) `TestAdd` без префикса у метода
- B) `test_add`
- C) `check_add`
- D) `add_test`

<details><summary>Ответ</summary>

**B.** Функции `test_*`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что проверяет `assert add(0.1, 0.2) == pytest.approx(0.3)`?

- A) Что результат — `float`
- B) Что функция быстрая
- C) Равенство с допуском
- D) Точное равенство

<details><summary>Ответ</summary>

**C.** `0.1 + 0.2 == 0.3` — `False`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как фикстура попадает в тест?

- A) Импорт фикстуры
- B) Глобальная переменная
- C) Вызов `fixture()` в тесте
- D) Параметр теста с именем фикстуры

<details><summary>Ответ</summary>

**D.** pytest внедряет по имени.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько тестов создаст `parametrize` с четырьмя наборами?

- A) Четыре
- B) Один
- C) Шестнадцать
- D) Зависит от `-v`

<details><summary>Ответ</summary>

**A.** По тесту на набор.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что даёт фикстура `tmp_path`?

- A) Каталог `/tmp`
- B) Уникальный временный каталог для теста
- C) Путь к проекту
- D) Временный файл

<details><summary>Ответ</summary>

**B.** Тип — `pathlib.Path`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Когда выполняется код после `yield` в фикстуре?

- A) Перед тестом
- B) Никогда
- C) После теста, даже если он упал
- D) Только при успехе

<details><summary>Ответ</summary>

**C.** Это очистка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Сколько раз создаётся фикстура `scope="session"`?

- A) Для каждого теста
- B) Для каждого файла
- C) Для каждого класса
- D) Один раз за запуск

<details><summary>Ответ</summary>

**D.** Удобно для дорогих ресурсов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где подменять `random` через `monkeypatch`, если модуль `weather` делает `import random`?

- A) `weather.random`
- B) Только в тесте
- C) В `sys.modules`
- D) Нигде, это невозможно

<details><summary>Ответ</summary>

**A.** Подменяют там, где используется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем `skip` отличается от `xfail`?

- A) `skip` ожидает исключение
- B) `skip` не запускает тест, `xfail` запускает и ожидает падение
- C) Ничем
- D) `xfail` не запускает тест

<details><summary>Ответ</summary>

**B.** Со `strict=True` XPASS — ошибка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем `--strict-markers`?

- A) Запрещает `skip`
- B) Требует маркер у каждого теста
- C) Незарегистрированный маркер становится ошибкой
- D) Ускоряет тесты

<details><summary>Ответ</summary>

**C.** Ловит опечатки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему подробные сообщения `assert` есть только в тестовых модулях?

- A) Это свойство Python
- B) Из-за `-O`
- C) Нужен плагин
- D) pytest переписывает assert при их импорте

<details><summary>Ответ</summary>

**D.** Для других — `register_assert_rewrite`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Фикстура `config` есть в `conftest.py` и в тестовом модуле. Какая используется?

- A) Из модуля — ближайшая
- B) Из `conftest.py`
- C) Ошибка конфликта
- D) Обе по очереди

<details><summary>Ответ</summary>

**A.** Ближайшая побеждает.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Фикстура `scope="module"` возвращает список, тесты дописывают в него. В чём проблема?

- A) Нет проблемы
- B) Состояние переходит между тестами
- C) Список пересоздаётся
- D) Тесты не запустятся

<details><summary>Ответ</summary>

**B.** Тесты зависят от порядка.
→ [Экспертная теория](expert.ru.md)

</details>
