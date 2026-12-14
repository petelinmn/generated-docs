---
title: "Основы безопасности и модель угроз: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Основы безопасности и модель угроз: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** программирование на C# или Python · **Время:** ~1,5 ч

## Зачем это нужно

Обычное тестирование проверяет, что программа делает то, что должна. Безопасность проверяет, что она не делает ничего другого, даже когда пользователь старается.

## Термины

| Термин | Значение | Пример |
|---|---|---|
| актив (asset) | то, что имеет ценность | база клиентов, деньги на счёте |
| угроза (threat) | что может произойти с активом | кражу базы |
| уязвимость (vulnerability) | слабое место, через которое угроза реализуется | SQL-запрос из склейки строк |
| эксплойт (exploit) | способ воспользоваться уязвимостью | строка `' OR 1=1 --` |
| риск (risk) | вероятность и ущерб вместе | высокий: форма входа открыта всем |
| мера защиты (mitigation) | то, что снижает риск | параметризованный запрос |

Свойства, которые защищают: конфиденциальность, целостность и доступность (CIA: confidentiality, integrity, availability).

## Границы доверия и поверхность атаки

Граница доверия (trust boundary) — место, где данные переходят из менее доверенной части в более доверенную: браузер → сервер, чужой API → твой сервис, файл → парсер. Всё, что пересекает границу, нужно проверять на стороне получателя. Проверка в браузере — это удобство, а не защита: запрос можно отправить без браузера.

```mermaid
flowchart LR
    U[Browser] -->|trust boundary| A[Web API]
    A --> D[(Database)]
    P[Partner API] -->|trust boundary| A
```

Поверхность атаки (attack surface) — все точки входа: адреса API, формы, загрузка файлов, очереди, заголовки. Чем их меньше, тем проще защищаться.

## STRIDE: что может пойти не так

| Буква | Угроза | Нарушает | Пример | Мера |
|---|---|---|---|---|
| S | подмена личности (spoofing) | подлинность | чужой токен | надёжная аутентификация |
| T | искажение (tampering) | целостность | изменённая цена в запросе | проверка на сервере, подпись |
| R | отказ от действия (repudiation) | неотказуемость | «я не переводил» | журнал аудита |
| I | раскрытие (information disclosure) | конфиденциальность | стек вызовов в ответе | общие сообщения об ошибках |
| D | отказ в обслуживании (denial of service) | доступность | миллион тяжёлых запросов | лимиты и таймауты |
| E | повышение привилегий (elevation of privilege) | авторизацию | пользователь стал админом | проверка прав на каждом действии |

## Проверка ввода

Разрешающий список (allowlist) описывает, что можно. Запрещающий (denylist) перечисляет плохое и всегда что-то забывает.

```csharp
var userName = new Regex(@"\A[a-z0-9_]{3,20}\z");
foreach (var s in new[] { "alice_01", "bob", "a", "Robert'); DROP--", "admin\n" })
    Console.WriteLine($"{JsonSerializer.Serialize(s)} -> {userName.IsMatch(s)}");
```

```text
"alice_01" -> True
"bob" -> True
"a" -> False
"Robert'); DROP--" -> False
"admin\n" -> False
```

Проверяй тип, длину, диапазон, формат и смысл: дата окончания не раньше начала, количество больше нуля. Проверка ввода уменьшает поверхность атаки, но не заменяет [защиту от инъекций](../02-injection/basics.ru.md): имя `O'Brien` корректно и при этом содержит кавычку.

## Принципы защиты

- **Минимум привилегий** (least privilege): приложению не нужен администратор базы данных.
- **Глубокая защита** (defense in depth): несколько независимых слоёв.
- **Безопасно по умолчанию** (secure by default): новый адрес закрыт, пока его не открыли.
- **Отказ в безопасное состояние** (fail closed): не смогли проверить — запретили.
- **Простота**: то, что трудно объяснить, трудно защитить.

```csharp
bool Check(string u) => u == "alice" ? true : throw new TimeoutException();
bool Open(string u){ var allowed = true; try { allowed = Check(u); } catch (TimeoutException) { } return allowed; }
bool Closed(string u){ try { return Check(u); } catch (TimeoutException) { return false; } }
Console.WriteLine($"fail-open: {Open("mallory")}, fail-closed: {Closed("mallory")}");
```

```text
fail-open: True, fail-closed: False
```

## Ошибки новичка

- ❌ «Это внутренний сервис, проверять не нужно» → ✅ внутренние сервисы тоже взламывают.
- ❌ Проверка только в интерфейсе → ✅ проверка на сервере.
- ❌ Скрытый адрес или неизвестный алгоритм как защита → ✅ считай, что атакующий знает устройство системы.
- ❌ Переменная `allowed = true` до проверки → ✅ по умолчанию запрещено.

## Связанные материалы

- [Основы криптографии](../../../cryptography/modules/01-crypto-basics/basics.ru.md): принцип Керкгоффса и случайность
- [Архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [OWASP: Input Validation Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Input_Validation_Cheat_Sheet.html)
- [Microsoft: STRIDE threats](https://learn.microsoft.com/en-us/azure/security/develop/threat-modeling-tool-threats)
