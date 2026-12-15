---
title: "Квиз: цепочка поставок и артефакты"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
status: draft
updated: 2026-12-15
---

# Квиз: цепочка поставок и артефакты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что надёжнее для ссылки на образ?

- A) тег `latest`
- B) digest
- C) имя репозитория
- D) дата

<details><summary>Ответ</summary>

**B.** Хэш содержимого.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое SBOM?

- A) пароль
- B) сертификат
- C) журнал
- D) перечень компонентов ПО

<details><summary>Ответ</summary>

**D.** CycloneDX, SPDX.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что подтверждает подпись артефакта?

- A) кто выпустил и что он не изменён
- B) что нет уязвимостей
- C) что он быстрый
- D) что он свободный

<details><summary>Ответ</summary>

**A.** Источник, не качество.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что изменит один пробел в артефакте?

- A) ничего
- B) только размер
- C) весь digest
- D) только имя

<details><summary>Ответ</summary>

**C.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Для чего нужен lock-файл?

- A) ускорить сеть
- B) зафиксировать версии зависимостей
- C) шифрование
- D) журнал

<details><summary>Ответ</summary>

**B.** С хэшами — ещё и содержимое.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что проверяет политика по provenance?

- A) цвет
- B) размер
- C) билдера, источник и digest
- D) язык

<details><summary>Ответ</summary>

**C.** `laptop` отклонён.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как защититься от подмены внутренней зависимости?

- A) привязать внутренние имена к внутреннему реестру
- B) брать наибольшую версию
- C) отключить lock-файлы
- D) публиковать всё публично

<details><summary>Ответ</summary>

**A.** `safe: internal`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что такое SLSA?

- A) язык
- B) база уязвимостей
- C) протокол сети
- D) уровни зрелости сборки артефактов

<details><summary>Ответ</summary>

**D.** Основа — provenance.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Где проверять подпись образа?

- A) только у разработчика
- B) при допуске в кластер
- C) никогда
- D) в журнале

<details><summary>Ответ</summary>

**B.** Политика допуска.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Зачем изолированная сборка?

- A) красиво
- B) ускоряет
- C) чтобы компрометация одной сборки не затронула другие и результат был воспроизводим
- D) не нужна

<details><summary>Ответ</summary>

**C.** Эфемерная среда.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что обеспечивает подлинность provenance?

- A) размер файла
- B) имя файла
- C) дата
- D) подпись билдера

<details><summary>Ответ</summary>

**D.** Не содержимое само по себе.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Почему SBOM может пропустить компонент?

- A) транзитивные, статически скомпонованные и системные пакеты
- B) он всегда полон
- C) из-за размера
- D) из-за подписи

<details><summary>Ответ</summary>

**A.** Зависит от инструмента.
→ [Экспертная](expert.ru.md)

</details>
