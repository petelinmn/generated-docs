---
title: "Квиз: 09 · Файлы"
lang: ru
track: numpy
kind: module
doc: quiz
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Файлы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что сохраняет `.npy`, но не сохраняет CSV?

- A) числа
- B) тип и форму
- C) порядок строк
- D) знак числа

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как сохранить два массива в один файл?

- A) два вызова `np.save` с одним именем
- B) `np.savez("f.npz", a=a, b=b)`
- C) `np.save("f.npy", a, b)`
- D) нельзя

<details>
<summary>Ответ</summary>


**B.** A перезапишет файл: останется второй массив. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `np.loadtxt("f.csv", delimiter=",")` упал на первой строке с названиями столбцов. Что добавить?

- A) `skiprows=1`
- B) `usecols=1`
- C) `ndmin=2`
- D) `dtype=str`, затем ничего

<details>
<summary>Ответ</summary>


**A.** D прочтёт всё как текст. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Какой тип вернёт `loadtxt` без `dtype` для файла целых чисел?

- A) `int64`
- B) `float64`
- C) `str`
- D) `object`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 В таблице есть даты, имена и пропуски. Чем читать?

<details>
<summary>Ответ</summary>


pandas: у каждого столбца свой тип и есть обработка пропусков. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `np.load("big.npy", mmap_mode="r")`?

- A) читает файл в память целиком
- B) отображает файл: части подгружаются при обращении
- C) сжимает файл
- D) открывает `.npz`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что хуже всего сожмёт `savez_compressed`?

- A) нули
- B) остатки от 0 до 4 в `int64`
- C) случайные `float64`
- D) повторяющиеся строки таблицы

<details>
<summary>Ответ</summary>


**C.** В случайных битах нет повторов. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `genfromtxt` встретил пустое поле в числовом столбце. Что будет?

- A) ошибка
- B) `nan`
- C) 0
- D) строка пропущена

<details>
<summary>Ответ</summary>


**B.** Ноль — только с `filling_values=0`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Файл прибора читается как 256, 512, 768 вместо 1, 2, 3. В чём дело?

<details>
<summary>Ответ</summary>


Перепутан порядок байтов: нужен `">i2"` вместо `"<i2"` или наоборот. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Почему `np.load` отказывается читать массив объектов?

- A) формат устарел
- B) pickle может выполнить чужой код
- C) объекты не помещаются в память
- D) это ошибка NumPy

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Код `table[:, 0]` после `loadtxt` работает месяц и падает с `IndexError` в день с одной продажей. Почему?

<details>
<summary>Ответ</summary>


Одна строка файла дала одномерный массив. Нужен `ndmin=2`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Зачем писать во временный файл и вызывать `os.replace`?

<details>
<summary>Ответ</summary>


При сбое посреди записи останется целый старый файл, а читатель никогда не увидит половину нового. → [Экспертная теория](expert.ru.md)


</details>
