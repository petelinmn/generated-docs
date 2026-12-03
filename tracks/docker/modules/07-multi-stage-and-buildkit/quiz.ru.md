---
title: "Квиз: Многоэтапная сборка и BuildKit"
lang: ru
track: docker
kind: module
doc: quiz
slug: 07-multi-stage-and-buildkit
part: 2
tags: [docker,multi-stage,buildkit,build-secrets,cache-mount,scratch]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Квиз: Многоэтапная сборка и BuildKit

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что берёт итоговый образ при многоэтапной сборке?

- A) Исходники и компилятор
- B) Слои последнего этапа и скопированные артефакты
- C) Все этапы целиком
- D) Только первый этап

<details><summary>Ответ</summary>

**B.** Промежуточные этапы остаются в кэше сборщика, но не в образе.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как скопировать файл из этапа `build`?

- A) `RUN copy build`
- B) `ADD --stage build`
- C) `COPY --from=build /hello /hello`
- D) `COPY build:/hello /hello`

<details><summary>Ответ</summary>

**C.** `--from` принимает имя этапа или образа.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Во сколько раз (порядок) образ из двух этапов в примере меньше?

- A) На 5%
- B) Вдвое
- C) Не меньше
- D) В тысячи раз: 62.6 МБ против десятков КБ

<details><summary>Ответ</summary>

**D.** Мы получили 62.6 MB и 0.0 MB.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое `FROM scratch`?

- A) Пустой образ без файлов
- B) Образ с Alpine
- C) Образ по умолчанию
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Подходит для статических бинарников.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что делает `--target build`?

- A) Публикует образ
- B) Останавливает сборку на этапе `build`
- C) Собирает только final
- D) Удаляет этап

<details><summary>Ответ</summary>

**B.** Полезно для тестов и отладки.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Чем безопасный способ передачи секрета отличается от `ARG`?

- A) Он шифруется в образе
- B) Он копируется в `/etc`
- C) Секрет монтируется на шаг и не попадает в слои и историю
- D) Ничем

<details><summary>Ответ</summary>

**C.** `ARG` остаётся в метаданных образа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `--mount=type=cache`?

- A) Кэш внутри образа
- B) Кэш DNS
- C) Кэш реестра
- D) Каталог, сохраняемый между сборками вне слоёв

<details><summary>Ответ</summary>

**D.** В итоговый образ он не попадает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что BuildKit делает с этапом, от которого целевой этап не зависит?

- A) Пропускает
- B) Собирает всегда
- C) Падает
- D) Копирует в образ

<details><summary>Ответ</summary>

**A.** Граф зависимостей определяет, что нужно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему динамический бинарник не запускается в `scratch`?

- A) Нужен `EXPOSE`
- B) Нет библиотек, которые он ищет
- C) `scratch` запрещает бинарники
- D) Нужен `--init`

<details><summary>Ответ</summary>

**B.** Нужна статическая сборка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как передать секрет в сборку?

- A) `COPY secret .`
- B) `ENV TOKEN=…`
- C) `docker build --secret id=tok,src=файл`
- D) `-e TOKEN=…`

<details><summary>Ответ</summary>

**C.** И `RUN --mount=type=secret,id=tok` в Dockerfile.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что представляет собой внутреннее описание сборки в BuildKit?

- A) Сценарий shell
- B) Файл YAML
- C) Бинарный образ
- D) Граф низкоуровневых операций (LLB)

<details><summary>Ответ</summary>

**D.** Это позволяет кэшировать и параллелить.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Чего не хватает пустому образу `scratch` для HTTPS-клиента?

- A) CA-сертификатов
- B) Только порта
- C) Только тома
- D) Ничего

<details><summary>Ответ</summary>

**A.** Сертификаты нужно скопировать.
→ [Экспертная теория](expert.ru.md)

</details>
