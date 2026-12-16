---
title: "Квиз: ассеты и Addressables"
lang: ru
track: unity
kind: module
doc: quiz
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
status: draft
updated: 2026-12-16
---

# Квиз: ассеты и Addressables

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что грузит ассеты по требованию?

- A) Импорт
- B) Тег
- C) Addressables
- D) Прямая ссылка

<details><summary>Ответ</summary>

**C.** По адресу.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что после одного `Release` из двух?

- A) Выгружен
- B) Ошибка
- C) Удалён с диска
- D) Ассет загружен

<details><summary>Ответ</summary>

**D.** Счётчик 1.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Сколько чтений с диска в модели?

- A) Одно
- B) Два
- C) Ни одного
- D) Три

<details><summary>Ответ</summary>

**A.** Повторная из кэша.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что влияет на память текстуры?

- A) Порядок сцен
- B) Сжатие и размер
- C) Имя файла
- D) Тег

<details><summary>Ответ</summary>

**B.** Импорт.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Чем плох `Resources`?

- A) Только в редакторе
- B) Не поддерживает текстуры
- C) Всё попадает в сборку
- D) Не грузит

<details><summary>Ответ</summary>

**C.** Нет выборочности.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем `AssetReference`?

- A) Шифрование
- B) Копия
- C) Сжатие
- D) Отложенная загрузка

<details><summary>Ответ</summary>

**D.** Не тянет сразу.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что даёт удалённый каталог?

- A) Обновление контента без новой версии
- B) Обновление кода
- C) Ускорение физики
- D) Бесплатный хостинг

<details><summary>Ответ</summary>

**A.** Только ассеты.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как группировать?

- A) По размеру имени
- B) Что используется вместе
- C) По алфавиту
- D) Всё в одну

<details><summary>Ответ</summary>

**B.** Меньше лишнего.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Когда выгрузится бандл?

- A) Никогда
- B) При паузе
- C) Когда освобождены все его ассеты
- D) После первого `Release`

<details><summary>Ответ</summary>

**C.** Ссылки.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему растёт сборка из-за общей текстуры?

- A) Сжатие выключено всегда
- B) Из-за кода
- C) Из-за сцены
- D) Дублируется в нескольких бандлах

<details><summary>Ответ</summary>

**D.** Вынести в группу.
→ [Экспертная](expert.ru.md)

</details>
