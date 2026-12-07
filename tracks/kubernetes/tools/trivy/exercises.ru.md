---
title: "Упражнения: Trivy"
lang: ru
track: kubernetes
kind: library
doc: exercises
slug: trivy
part: 2
tags: [trivy,security-scanning,vulnerabilities,misconfiguration,sbom]
versions: "Trivy (docs of the main branch)"
status: draft
updated: 2026-12-07
---

# Упражнения: Trivy

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения не запускались: Trivy в этой сессии недоступен.

## 1. 🟢 Критичные уязвимости

**Задача:** составьте команду, показывающую только `CRITICAL` в образе `myapp:1`.

**Ожидаемый результат:** команда с фильтром по серьёзности.

<details><summary>Подсказка</summary>

флаг `--severity`.

</details>

<details><summary>Решение</summary>

```bash
trivy image --severity CRITICAL myapp:1
```

</details>

## 2. 🟡 Шлюз для CI

**Задача:** сделайте команду, роняющую сборку на исправимых `HIGH` и `CRITICAL`.

**Ожидаемый результат:** код возврата 1 при таких находках.

<details><summary>Подсказка</summary>

`--exit-code` и `--ignore-unfixed`.

</details>

<details><summary>Решение</summary>

```bash
trivy image --severity HIGH,CRITICAL --ignore-unfixed --exit-code 1 myapp:1
```

</details>

## 3. 🔴 Оформить исключение

**Задача:** добавьте исключение с обоснованием и покажите скрытые находки.

**Ожидаемый результат:** файл `.trivyignore` и команда с `--show-suppressed`.

<details><summary>Подсказка</summary>

комментарии начинаются с `#`.

</details>

<details><summary>Решение</summary>

```text
# not reachable: the affected parser is not used; review in 90 days
CVE-2022-0000
```

```bash
trivy image --show-suppressed myapp:1
```

</details>
