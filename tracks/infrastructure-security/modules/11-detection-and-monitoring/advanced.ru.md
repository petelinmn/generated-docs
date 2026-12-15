---
title: "Обнаружение и мониторинг: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
versions: "Python 3.14 (модель / model); Falco, SIEM (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Обнаружение и мониторинг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конвейер обнаружения

Источники (хосты, облако, Kubernetes, сеть, приложения) → сбор и нормализация → хранилище → правила и аналитика → оповещения → реагирование ([реагирование](../12-incident-response/overview.ru.md)). Единая схема полей облегчает правила и поиск.

## Детекторы времени выполнения

Falco наблюдает системные вызовы и событие ядра и сопоставляет их с правилами (процесс-оболочка в контейнере, запись в чувствительные каталоги, неожиданные соединения). Пример правила:

```yaml
- rule: Shell spawned in container
  desc: Detect a shell started inside a container
  condition: evt.type = execve and container.id != host and proc.name in (bash, sh)
  output: "Shell in container (user=%user.name container=%container.name cmd=%proc.cmdline)"
  priority: WARNING
  tags: [container, shell]
```

Хорошие правила близки к поведению атаки и редко срабатывают в норме; шум снижают исключениями для известных операций.

## Хосты и сеть

EDR следит за процессами и файлами на конечных узлах и даёт возможность изолировать хост. Сетевые журналы (потоки, DNS, прокси) показывают связь с внешними адресами и боковое перемещение ([сеть](../03-network-security/overview.ru.md)).

## Покрытие по ATT&CK

Сопоставьте правила с техниками MITRE ATT&CK: пробелы в тактиках (начальный доступ, закрепление, повышение прав, боковое перемещение, вывод данных) показывают, чего вы не увидите.

## Оповещения

- Каждое оповещение — действие: владелец, срок, runbook.
- Серьёзность отражает реальный ущерб, а не удобство правила.
- Подавление шума — по данным (точность правил), а не отключением.
- Дежурства и эскалация обязательны, иначе оповещения теряются.

## Конфиденциальность

В журналах бывают персональные данные и секреты: маскируйте, ограничивайте доступ и срок хранения.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Falco: Rules](https://falco.org/docs/concepts/rules/)
- [Sigma: Generic signature format for SIEM](https://github.com/SigmaHQ/sigma-specification)
- [MITRE ATT&CK](https://attack.mitre.org/)
- [NIST SP 800-92: Guide to Computer Security Log Management](https://csrc.nist.gov/pubs/sp/800/92/final)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
