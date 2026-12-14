---
title: "Квиз: безопасная разработка"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 14-secure-sdlc
part: 3
tags: [security, application-security, sast, dast, fuzzing, asvs, code-review]
versions: ".NET 11, Python 3.14, ASVS 5.0"
status: draft
updated: 2026-12-14
---

# Квиз: безопасная разработка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда дешевле всего устранить ошибку проектирования?

- A) после взлома
- B) при проектировании
- C) перед релизом
- D) в эксплуатации

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тест важнее для контроля доступа?

- A) владелец читает свой объект
- B) чужой получает отказ
- C) страница открывается
- D) кнопка видна

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что сканер обычно не найдёт?

<details><summary>Ответ</summary>

Ошибки бизнес-логики и прав на объекты: он не знает правил. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что анализирует код без запуска?

- A) DAST
- B) SAST
- C) fuzzing
- D) пентест

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Как включить правила безопасности анализатора .NET?

<details><summary>Ответ</summary>

Свойство `AnalysisModeSecurity=All`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем фиксированное зерно при fuzzing?

<details><summary>Ответ</summary>

Чтобы находка воспроизводилась. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```python
length = data[0]
checksum = data[1 + length]
```

<details><summary>Ответ</summary>

Полю длины доверяют без проверки размера данных. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое SCA? Выбери верное

- A) проверка зависимостей
- B) проверка стиля
- C) сканирование портов

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Сколько уровней в ASVS?

<details><summary>Ответ</summary>

Три. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Достаточно ли CVSS для приоритета?

<details><summary>Ответ</summary>

Нет: нужны достижимость, ценность данных и признаки эксплуатации. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Где исследователь ищет контакт для сообщения об уязвимости?

<details><summary>Ответ</summary>

В `/.well-known/security.txt`. → [Экспертная теория](expert.ru.md)

</details>
