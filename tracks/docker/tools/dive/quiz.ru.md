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
updated: 2026-12-08
---

# Квиз: dive

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что показывает dive?

- A) Уязвимости CVE
- B) Слои образа и их файлы
- C) Логи контейнера
- D) Сетевой трафик

<details><summary>Ответ</summary>

**B.** Это анализ содержимого.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Файл удалён следующим `RUN`. Размер образа:

- A) Удваивается
- B) Становится нулевым
- C) Не уменьшается
- D) Уменьшается на размер файла

<details><summary>Ответ</summary>

**C.** Нижний слой остаётся.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как не тащить инструменты сборки в образ?

- A) `RUN rm -rf /`
- B) `.gitignore`
- C) Тег `slim` для своего образа
- D) Multi-stage

<details><summary>Ответ</summary>

**D.** Копируется только результат.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Доступная без установки замена для размеров слоёв:

- A) `docker history`
- B) `docker ps`
- C) `docker logs`
- D) `docker top`

<details><summary>Ответ</summary>

**A.** Файлов она не покажет.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `highestWastedBytes: 20MB` означает:

- A) Размер слоя кэша
- B) Провал при потерях больше предела
- C) Максимальный размер образа
- D) Минимум потерь

<details><summary>Ответ</summary>

**B.** Это порог потерь.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `chmod` большого файла отдельной инструкцией:

- A) Меняет старый слой
- B) Удаляет файл
- C) Дублирует файл в новом слое
- D) Не занимает места

<details><summary>Ответ</summary>

**C.** Используйте `COPY --chmod`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой источник читает результат `docker save`?

- A) `registry`
- B) `containerd`
- C) `podman`
- D) `docker-archive`

<details><summary>Ответ</summary>

**D.** Это архив.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Эффективность 99%, образ 1 ГБ:

- A) Возможно: база может быть тяжёлой
- B) Невозможно
- C) Значит ошибка dive
- D) Образ оптимален

<details><summary>Ответ</summary>

**A.** Оценка про дубли, а не про размер.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Секрет скопирован и удалён. Что делать?

- A) Перезапустить контейнер
- B) Отозвать и пересобрать без него
- C) Ничего, он удалён
- D) Сменить тег

<details><summary>Ответ</summary>

**B.** Он остался в слое.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Экспериментальной называют:

- A) Клавишу выхода
- B) Чтение образа
- C) Оценку эффективности
- D) Просмотр слоёв

<details><summary>Ответ</summary>

**C.** Это эвристика.
→ [Экспертная теория](expert.ru.md)

</details>
