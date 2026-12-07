---
title: "Квиз: dive"
lang: ru
track: docker
kind: library
doc: quiz
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Квиз: dive

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Файл удалён следующим `RUN`. Размер образа:

- A) Становится нулевым
- B) Не уменьшается
- C) Уменьшается на размер файла
- D) Удваивается

<details><summary>Ответ</summary>

**B.** Нижний слой остаётся.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как не тащить инструменты сборки в образ?

- A) `.gitignore`
- B) Тег `slim` для своего образа
- C) Multi-stage
- D) `RUN rm -rf /`

<details><summary>Ответ</summary>

**C.** Копируется только результат.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Доступная без установки замена для размеров слоёв:

- A) `docker ps`
- B) `docker logs`
- C) `docker top`
- D) `docker history`

<details><summary>Ответ</summary>

**D.** Файлов она не покажет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `highestWastedBytes: 20MB` означает:

- A) Провал при потерях больше предела
- B) Максимальный размер образа
- C) Минимум потерь
- D) Размер слоя кэша

<details><summary>Ответ</summary>

**A.** Это порог потерь.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `chmod` большого файла отдельной инструкцией:

- A) Удаляет файл
- B) Дублирует файл в новом слое
- C) Не занимает места
- D) Меняет старый слой

<details><summary>Ответ</summary>

**B.** Используйте `COPY --chmod`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой источник читает результат `docker save`?

- A) `containerd`
- B) `podman`
- C) `docker-archive`
- D) `registry`

<details><summary>Ответ</summary>

**C.** Это архив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Эффективность 99%, образ 1 ГБ:

- A) Невозможно
- B) Значит ошибка dive
- C) Образ оптимален
- D) Возможно: база может быть тяжёлой

<details><summary>Ответ</summary>

**D.** Оценка про дубли, а не про размер.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Секрет скопирован и удалён. Что делать?

- A) Отозвать и пересобрать без него
- B) Ничего, он удалён
- C) Сменить тег
- D) Перезапустить контейнер

<details><summary>Ответ</summary>

**A.** Он остался в слое.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Экспериментальной называют:

- A) Чтение образа
- B) Оценку эффективности
- C) Просмотр слоёв
- D) Клавишу выхода

<details><summary>Ответ</summary>

**B.** Это эвристика.
→ [Экспертная теория](expert.ru.md)

</details>
