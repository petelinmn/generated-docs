---
title: "Безопасная разработка"
lang: ru
track: application-security
kind: module
doc: overview
slug: 14-secure-sdlc
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Безопасная разработка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Безопасность дешевле встроить в разработку, чем добавить в конце. На каждом этапе есть своя проверка: модель угроз при проектировании, ревью и анализаторы в коде, тесты и сканеры в сборке, наблюдение после выпуска.

## Ключевые идеи

- Начинай с требований и модели угроз.
- Автоматика ловит типовые ошибки, ревью — логические.
- Найденную уязвимость закрепляй тестом.
- Ни один инструмент не находит всё.
- ASVS даёт проверяемый список требований.

## Минимальный пример

```python
def can_read(user, owner):
    return user == owner

def test_stranger_is_refused():
    assert not can_read("mallory", "alice")

test_stranger_is_refused()
print("security test passed")
```

```text
security test passed
```

## Когда применять, а когда нет

- ✅ В любом проекте, начиная с дешёвых мер: ревью, анализаторы, аудит пакетов.
- ❌ Не включай все инструменты сразу: сотни неразобранных находок перестают читать.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | безопасность на этапах разработки, ревью и тесты |
| [2. Продвинутая теория](advanced.ru.md) | SAST, DAST, fuzzing, анализаторы .NET |
| [3. Экспертная теория](expert.ru.md) | ASVS, зрелость процесса, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 14-secure-sdlc level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 14-secure-sdlc level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы и модель угроз](../01-security-basics/overview.ru.md), [10 · Зависимости](../10-supply-chain/overview.ru.md)
- В конвейере: [quality gates в CI](../../../cicd/modules/09-quality-gates/overview.ru.md)
- Тестирование: [fuzzing в Go](../../../golang/modules/07-testing/overview.ru.md)
