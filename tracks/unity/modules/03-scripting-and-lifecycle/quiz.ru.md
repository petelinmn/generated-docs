---
title: "Квиз: скрипты и жизненный цикл"
lang: ru
track: unity
kind: module
doc: quiz
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
status: draft
updated: 2026-12-16
---

# Квиз: скрипты и жизненный цикл

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где инициализируют собственные ссылки?

- A) В `OnDestroy`
- B) В `LateUpdate`
- C) В `Awake`
- D) В конструкторе

<details><summary>Ответ</summary>

**C.** До `Start`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что будет при 144 fps без `deltaTime`?

- A) Медленнее
- B) Так же
- C) Не движется
- D) Объект движется быстрее

<details><summary>Ответ</summary>

**D.** 14,4 м против 3,0 м.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где двигать камеру за персонажем?

- A) `LateUpdate`
- B) `Awake`
- C) `OnEnable`
- D) `FixedUpdate` всегда

<details><summary>Ответ</summary>

**A.** После перемещения.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `[SerializeField]`?

- A) Запрещает изменение
- B) Показывает приватное поле в инспекторе
- C) Делает поле статическим
- D) Шифрует

<details><summary>Ответ</summary>

**B.** Сериализация.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько `FixedUpdate` на кадре 50 мс в модели?

- A) Пять
- B) Один
- C) Три
- D) Ни одного

<details><summary>Ответ</summary>

**C.** Накопитель: остаток 12 мс плюс 50 мс.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем ограничивать длинный кадр?

- A) Для звука
- B) Для UI
- C) Для Git
- D) Чтобы симуляция не впала в спираль

<details><summary>Ответ</summary>

**D.** Иначе шагов всё больше.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что перекрывает инициализатор поля?

- A) Сериализованное значение
- B) Ничего
- C) Компилятор
- D) Тег

<details><summary>Ответ</summary>

**A.** Хранится в сцене.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Где читать нажатия?

- A) `OnDestroy`
- B) `Update`
- C) `FixedUpdate`
- D) `Awake`

<details><summary>Ответ</summary>

**B.** Иначе теряются.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему статика опасна без перезагрузки домена?

- A) Не компилируется
- B) Замедляет GC
- C) Значения переживают перезапуск Play
- D) Исчезает

<details><summary>Ответ</summary>

**C.** Сбрасывайте.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Гарантирован ли порядок `Update` двух объектов?

- A) По имени
- B) По иерархии всегда
- C) По тегу
- D) Нет

<details><summary>Ответ</summary>

**D.** Задаётся явно при нужде.
→ [Экспертная](expert.ru.md)

</details>
