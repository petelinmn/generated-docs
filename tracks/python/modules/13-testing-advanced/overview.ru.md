---
title: "Продвинутое тестирование"
lang: ru
track: python
kind: module
doc: overview
slug: 13-testing-advanced
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-09
---

# Продвинутое тестирование

🌐 **Русский** · [English](overview.en.md)

> Тестирование кода с внешними зависимостями: тестовые двойники и `unittest.mock`, асинхронные тесты, property-based тестирование с Hypothesis, интеграционные тесты, время и сеть.

## Коротко

Реальный код ходит в сеть, базу данных, читает время. В юнит-тестах такие зависимости заменяют **тестовыми двойниками**: стабами, моками (`unittest.mock`) или фейками. Лучше всего — передавать зависимость параметром и подставлять фейк. **Property-based** тесты (Hypothesis) проверяют свойства на сотнях сгенерированных примеров. **Интеграционные** тесты работают с настоящими сервисами и пропускаются, если сервис недоступен.

## Ключевые идеи

- `Mock`: `return_value`, `side_effect`, `assert_called_once_with`.
- `patch` — там, где имя ищется, а не где определено.
- `autospec`/`spec` защищают от опечаток и неверных сигнатур.
- Фейк + внедрение зависимости надёжнее мока.
- `@pytest.mark.asyncio` и `AsyncMock` для асинхронного кода.
- Hypothesis: `@given(strategies)`, минимальный контрпример при падении.

## Минимальный пример

```python
from unittest.mock import Mock

sender = Mock()
sender.send.return_value = True             # configure a result

ok = sender.send("ann@example.com", subject="Hi")
print(ok, sender.send.called, sender.send.call_count)
sender.send.assert_called_once_with("ann@example.com", subject="Hi")
print(sender.send.call_args)
print(isinstance(sender.anything.at.all, Mock))   # a Mock invents attributes on demand
```

```text
True True 1
call('ann@example.com', subject='Hi')
True
```

## Когда применять и когда нет

| Зависимость | Подход |
|---|---|
| Своя логика | без двойников |
| Время, случайность | часы/генератор параметром |
| Внешний API, SMTP | фейк или `patch` с `autospec` |
| База данных | фейк-репозиторий в юнит-тестах + интеграционные тесты с настоящей БД |
| Парсеры, кодеки, преобразования | property-based тесты |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тестовые двойники, unittest.mock: Mock, return_value, side_effect, patch, асинхронные тесты, первые property-based тесты |
| [2. Продвинутая теория](advanced.ru.md) | autospec, AsyncMock, patch.object/patch.dict, фейки вместо моков, стратегии Hypothesis, интеграционные тесты, время и HTTP |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- Раньше: [12 · Тестирование с pytest](../12-testing-pytest/overview.ru.md)
- Дальше: [14 · Asyncio](../14-asyncio/overview.ru.md)
- Аналоги: [C#: интеграционное тестирование](../../../csharp/modules/17-testing-integration/overview.ru.md), [JavaScript: тестирование](../../../javascript/modules/15-testing/overview.ru.md)
- [09 · Тестирование (FastAPI)](../../../fastapi/modules/09-testing/overview.ru.md)
