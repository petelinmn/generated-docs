---
title: "Квиз: lazydocker"
lang: ru
track: docker
kind: library
doc: quiz
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-07
---

# Квиз: lazydocker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая панель по клавише `4`?

- A) Сервисы
- B) Образы
- C) Тома
- D) Сети

<details><summary>Ответ</summary>

**B.** Порядок: проект, сервисы, контейнеры, образы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Клавиша `m` у контейнера:

- A) Перемещение
- B) Меню удаления
- C) Логи
- D) Память

<details><summary>Ответ</summary>

**C.** Просмотр логов.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как отфильтровать список?

- A) `?`
- B) `f`
- C) `Tab`
- D) `/`

<details><summary>Ответ</summary>

**D.** Как в поиске.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Где свои команды?

- A) `customCommands` в `config.yml`
- B) В `compose.yaml`
- C) В `Dockerfile`
- D) В переменной `PATH`

<details><summary>Ответ</summary>

**A.** Вызываются клавишей `c`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `docker compose down` без `-v`:

- A) Только останавливает
- B) Оставляет тома
- C) Удаляет тома
- D) Удаляет образы

<details><summary>Ответ</summary>

**B.** Данные сохраняются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Остановленный контейнер после `stop`:

- A) Продолжает работать
- B) Стал образом
- C) Существует, виден с `-a`
- D) Удалён

<details><summary>Ответ</summary>

**C.** Удаление — отдельное действие.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Чем опасен prune из интерфейса?

- A) Удаляет Docker
- B) Ничем
- C) Только текущий проект
- D) Касается всех неиспользуемых объектов

<details><summary>Ответ</summary>

**D.** Он не ограничен проектом.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что удаляет `volume prune` без `-a`?

- A) Только анонимные неиспользуемые тома
- B) Все тома
- C) Только именованные
- D) Тома работающих контейнеров

<details><summary>Ответ</summary>

**A.** Именованные требуют `-a`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Запуск lazydocker в контейнере требует:

- A) Отдельный демон
- B) Сокет Docker
- C) Режим `host` сети только
- D) Ничего

<details><summary>Ответ</summary>

**B.** Это даёт широкие права.
→ [Экспертная теория](expert.ru.md)

</details>
