---
title: "Квиз: Реестры и CI"
lang: ru
track: docker
kind: module
doc: quiz
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-03
---

# Квиз: Реестры и CI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `1.0.0` и `latest` могут иметь один дайджест?

- A) Реестр копирует образ
- B) Оба тега указывают на один манифест
- C) Это ошибка
- D) Дайджест случайный

<details><summary>Ответ</summary>

**B.** В нашем запуске дайджесты совпали.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как отправить сразу все теги?

- A) `docker pushall`
- B) Нельзя
- C) `docker push --all-tags`
- D) `docker push *`

<details><summary>Ответ</summary>

**C.** Репозиторий указывается без тега.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как получить список тегов у реестра по HTTP?

- A) `GET /tags`
- B) `POST /v2/list`
- C) `docker tags`
- D) `GET /v2/<имя>/tags/list`

<details><summary>Ответ</summary>

**D.** API распространения OCI.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 По какому тегу нельзя развёртывать продакшен?

- A) `latest`
- B) `1.0.0`
- C) Хеш коммита
- D) Дайджест

<details><summary>Ответ</summary>

**A.** `latest` меняется со временем.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Можно ли перезаписывать релизный тег?

- A) Только в CI
- B) Не следует: ломается воспроизводимость
- C) Нужно при каждом релизе
- D) Реестр запрещает

<details><summary>Ответ</summary>

**B.** Для нового релиза — новый тег.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Для чего `--cache-to type=registry`?

- A) Очистить реестр
- B) Включить HTTPS
- C) Сохранить кэш сборки в реестре для других машин
- D) Отправить образ

<details><summary>Ответ</summary>

**C.** В каталоге появился репозиторий `learn/cache`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой учётные данные лучше использовать в CI?

- A) Личный пароль
- B) Пароль в Dockerfile
- C) Без аутентификации
- D) Токен с минимальными правами из секретов CI

<details><summary>Ответ</summary>

**D.** Токен ограничен правами и сроком.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Нужно ли пересобирать образ для каждого окружения?

- A) Нет, меняется конфигурация при запуске
- B) Да, всегда
- C) Только для prod
- D) Только для dev

<details><summary>Ответ</summary>

**A.** Один образ от сборки до продакшена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `type=gha`?

- A) Включает SSH
- B) Использует кэш GitHub Actions
- C) Подписывает образ
- D) Сканирует образ

<details><summary>Ответ</summary>

**B.** Это один из бэкендов кэша buildx.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Зачем политика хранения в реестре?

- A) Для ускорения сборки
- B) Для смены тегов
- C) Иначе реестр растёт бесконечно
- D) Для шифрования

<details><summary>Ответ</summary>

**C.** Старые теги удаляют по сроку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что отправляет push в первую очередь?

- A) Манифест, затем слои
- B) Только теги
- C) Только дайджест
- D) Недостающие blob-объекты, затем манифест

<details><summary>Ответ</summary>

**D.** Существующие слои пропускаются.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Чем `inline`-кэш отличается от `registry`?

- A) Хранится внутри образа и увеличивает его
- B) Он быстрее всегда
- C) Он не хранится
- D) Ничем

<details><summary>Ответ</summary>

**A.** `registry` хранит кэш отдельно.
→ [Экспертная теория](expert.ru.md)

</details>
