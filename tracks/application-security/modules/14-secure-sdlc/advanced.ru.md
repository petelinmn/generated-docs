---
title: "Безопасная разработка: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Безопасная разработка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Виды инструментов

| Вид | Что делает | Слабое место |
|---|---|---|
| SAST | анализирует код | ложные срабатывания |
| SCA | проверяет зависимости | только известные уязвимости |
| поиск секретов | ищет ключи | незнакомые форматы |
| DAST | атакует запущенное приложение | видит только то, до чего дошёл |
| IAST | наблюдает изнутри во время тестов | нужны тесты и агент |
| fuzzing | подаёт случайный ввод | нужен удобный вход и оракул |

## Анализаторы .NET

Правила безопасности `CA3xxx` и `CA5xxx` по умолчанию в основном выключены. Код с MD5 и `Random`:

```csharp
var data = "abc"u8.ToArray();
Console.WriteLine(Convert.ToHexString(MD5.HashData(data)));
Console.WriteLine(new Random().Next());
```

Обычная сборка на эти строки не реагирует, а `dotnet build -p:AnalysisModeSecurity=All` выдаёт предупреждения:

```text
CA5351: uses a broken cryptographic algorithm MD5
CA5394: Random is an insecure random number generator
```

## Fuzzing

```python
import random

def parse_header(data: bytes):
    length = data[0]
    body = data[1:1 + length]
    checksum = data[1 + length]
    return body, checksum

rng = random.Random(1)
failures = {}
for i in range(1000):
    sample = rng.randbytes(rng.randrange(0, 8))
    try:
        parse_header(sample)
    except Exception as e:
        failures.setdefault(type(e).__name__, sample)
for name, sample in sorted(failures.items()):
    print(name, len(sample))
```

```text
IndexError 2
```

Функция доверяет полю длины. Фиксированное зерно делает находку воспроизводимой; настоящие fuzzer-ы ещё и следят за покрытием.

## Как вводить проверки

1. Включить и разобрать находки по одному правилу.
2. Запретить новые, старые вести списком со сроками.
3. Подавления объяснять в коде.

## Лучшие практики

- Быстрые проверки — в PR, долгие — по расписанию.
- Для каждой уязвимости: тест, исправление, поиск похожих мест.
- Безопасные обёртки по умолчанию лучше инструкций.

## Частые ошибки

- ❌ Сканировать рабочую систему без согласования.
- ❌ DAST без входа в приложение: проверится только страница входа.
- ❌ Копить находки без владельца и срока.

## Связанные материалы

- [Quality gates](../../../cicd/modules/09-quality-gates/overview.ru.md)

## Источники

- [.NET: Code analysis security rules](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/security-warnings)
- [ZAP](https://www.zaproxy.org/docs/)
- [OWASP: Fuzzing](https://owasp.org/www-community/Fuzzing)
