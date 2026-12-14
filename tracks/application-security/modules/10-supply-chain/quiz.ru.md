---
title: "Квиз: зависимости и цепочка поставок"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: зависимости и цепочка поставок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое CVE?

- A) инструмент сборки
- B) идентификатор уязвимости
- C) формат SBOM
- D) алгоритм подписи

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что означает `NU1903`?

<details><summary>Ответ</summary>

Пакет с известной уязвимостью высокой серьёзности. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Исправленной версии пакета нет. Что разумно?

- A) ничего не делать
- B) оценить, достижима ли уязвимость, и ограничить или заменить
- C) удалить сканер
- D) поставить `latest`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какая команда CI устанавливает ровно то, что в `package-lock.json`?

<details><summary>Ответ</summary>

`npm ci`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что гарантирует совпадение хеша? Выбери все

- [ ] A) файл тот же, что при фиксации
- [ ] B) в нём нет уязвимостей
- [ ] C) его не подменили по дороге

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 В публичном реестре появился пакет с именем вашего внутреннего. Как называется атака?

<details><summary>Ответ</summary>

Dependency confusion. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем SBOM, когда объявлена новая уязвимость?

<details><summary>Ответ</summary>

Быстро найти, где используется затронутый компонент. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему образ фиксируют по дайджесту?

<details><summary>Ответ</summary>

Тег можно переназначить, дайджест определяется содержимым. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Защищает ли подпись от украденного ключа издателя?

<details><summary>Ответ</summary>

Нет: подпись будет действительной. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что даёт Package Source Mapping?

<details><summary>Ответ</summary>

Пакет с данным именем берётся только из указанного источника. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Значит ли отсутствие CVE, что пакет безопасен?

<details><summary>Ответ</summary>

Нет: уязвимости могли не найти или пакет заброшен. → [Экспертная теория](expert.ru.md)

</details>
