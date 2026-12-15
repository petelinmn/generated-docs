---
title: "Квиз: cAP и PACELC"
lang: ru
track: distributed-systems
kind: module
doc: quiz
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
status: draft
updated: 2026-12-15
---

# Квиз: cAP и PACELC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выбирают при разрыве сети в CAP?

- A) P или A
- B) P или C
- C) C или A
- D) C или L

<details><summary>Ответ</summary>

**C.** P неизбежен. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое C в CAP?

- A) линеаризуемость
- B) ACID
- C) шифрование
- D) кеш

<details><summary>Ответ</summary>

**A.** См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько записей принял CP на стороне меньшинства?

- A) 50
- B) 25
- C) 10
- D) 0

<details><summary>Ответ</summary>

**D.** 0 из 50. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что потеряла AP-система в примере?

- A) ничего
- B) подтверждённую запись `x1`
- C) все данные
- D) сообщение

<details><summary>Ответ</summary>

**B.** Победила `y1`. См. [basics](basics.ru.md).
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Какое утверждение о CAP верно?

- A) A означает низкую задержку
- B) можно выбрать любые два из трёх
- C) CAP описывает всю СУБД
- D) выбор C/A возникает при разрыве сети

<details><summary>Ответ</summary>

**D.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что значит PC/EC?

- A) доступность и задержка
- B) согласованность при разрыве и без него
- C) задержка и доступность
- D) ничего

<details><summary>Ответ</summary>

**B.** ⚠️ по литературе. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как избежать потери записей в AP?

- A) хранить конфликтующие версии или использовать CRDT
- B) использовать LWW
- C) увеличить таймаут
- D) отключить сеть

<details><summary>Ответ</summary>

**A.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какова задержка записи `W=3` в модели 1/40/120 мс?

- A) 1 мс
- B) 40 мс
- C) 120 мс
- D) 161 мс

<details><summary>Ответ</summary>

**C.** Третий по скорости ответ. См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Кто недоступен в CP при разрыве?

- A) все
- B) меньшинство
- C) большинство
- D) никто

<details><summary>Ответ</summary>

**B.** См. [advanced](advanced.ru.md).
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Почему в доказательстве CAP нужны два узла?

- A) запись в один и чтение из другого при разрыве
- B) для шифрования
- C) для кеша
- D) для часов

<details><summary>Ответ</summary>

**A.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что такое harvest и yield?

- A) типы часов
- B) виды индексов
- C) полнота ответа и доля выполненных запросов
- D) протоколы

<details><summary>Ответ</summary>

**C.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Что делает «CP/AP» плохой классификацией продукта?

- A) слишком много букв
- B) нет формул
- C) запрещено
- D) поведение зависит от операции и настроек

<details><summary>Ответ</summary>

**D.** ⚠️ по литературе. См. [expert](expert.ru.md).
→ [Экспертная](expert.ru.md)

</details>
