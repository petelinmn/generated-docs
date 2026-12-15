---
title: "Квиз: обнаружение и мониторинг"
lang: ru
track: infrastructure-security
kind: module
doc: quiz
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
status: draft
updated: 2026-12-15
---

# Квиз: обнаружение и мониторинг

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранить журналы безопасности?

- A) только на хосте
- B) отдельно от хоста
- C) нигде
- D) в коде

<details><summary>Ответ</summary>

**B.** Атакующий сотрёт локальные.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что критично в нашем журнале?

- A) любой вход
- B) любая неудача
- C) любой sudo
- D) успех после подбора пароля

<details><summary>Ответ</summary>

**D.** `critical` в модели.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что такое SIEM?

- A) система сбора и корреляции событий
- B) антивирус
- C) шифрование
- D) сеть

<details><summary>Ответ</summary>

**A.** Плюс оповещения.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что измеряет precision?

- A) скорость
- B) объём
- C) долю истинных срабатываний
- D) число правил

<details><summary>Ответ</summary>

**C.** TP/(TP+FP).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Зачем нужен NTP для журналов?

- A) для шифрования
- B) для корреляции по времени
- C) для скорости
- D) не нужен

<details><summary>Ответ</summary>

**B.** Единая шкала времени.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что такое Falco?

- A) сканер образов
- B) система сборки
- C) детектор поведения во время выполнения
- D) брандмауэр

<details><summary>Ответ</summary>

**C.** Системные вызовы.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт сопоставление с ATT&CK?

- A) карту пробелов покрытия
- B) шифрование
- C) патчи
- D) сеть

<details><summary>Ответ</summary>

**A.** По тактикам.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делать с шумным правилом?

- A) отключить
- B) игнорировать
- C) удалить журнал
- D) сузить условие и измерить точность

<details><summary>Ответ</summary>

**D.** Не отключать.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что нужно каждому оповещению?

- A) красивый цвет
- B) владелец, срок и runbook
- C) картинка
- D) лицензия

<details><summary>Ответ</summary>

**B.** Иначе оно потеряется.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что такое EDR?

- A) язык
- B) протокол
- C) наблюдение и изоляция конечных узлов
- D) тип ключа

<details><summary>Ответ</summary>

**C.** Агенты на хостах.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что показывает precision 0.33?

- A) идеальное правило
- B) нет срабатываний
- C) нет шума
- D) две ложные на одну истинную

<details><summary>Ответ</summary>

**D.** Проверено на `R2`.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Чего не хватает правилу «≥5 неудач» в реальности?

- A) окна времени и исключений
- B) порога
- C) источника
- D) журнала

<details><summary>Ответ</summary>

**A.** Иначе ложные срабатывания.
→ [Экспертная](expert.ru.md)

</details>
