---
title: "Квиз: Self-hosted раннеры"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 16-self-hosted-runners
part: 3
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-04
---

# Квиз: Self-hosted раннеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие сетевые требования у self-hosted раннера?

- A) SSH-доступ от GitHub
- B) Исходящий HTTPS 443 к GitHub; входящие порты не нужны
- C) Входящий порт 443 для вебхуков
- D) Публичный IP

<details><summary>Ответ</summary>

**B.** Раннер сам опрашивает GitHub.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Раннеры: A `[self-hosted, Linux, X64]`, B `[self-hosted, Linux, ARM64, gpu]`. Куда попадёт `runs-on: [self-hosted, linux, gpu]`?

- A) Ни на один: регистр меток не совпадает
- B) На любой свободный
- C) Только на B
- D) На A и B

<details><summary>Ответ</summary>

**C.** Нужны все метки; регистр не важен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Подходящего раннера нет. Что будет с заданием?

- A) Уходит на GitHub-hosted
- B) Сразу падает
- C) Пропускается
- D) Ждёт в очереди; через 24 часа падает

<details><summary>Ответ</summary>

**D.** Очередь ждёт раннер.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему self-hosted раннер не рекомендуют для публичных репозиториев?

- A) Код PR из форков выполняется на вашей машине
- B) Они медленнее
- C) Они платные
- D) GitHub их запрещает

<details><summary>Ответ</summary>

**A.** Вредный код может остаться на машине.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Задание A положило поддельный `pip` в `~/bin`. Что увидит задание B на том же постоянном раннере?

- A) Задание B не запустится
- B) Подделку, если `~/bin` в `PATH`
- C) Чистую машину
- D) Ошибку доступа

<details><summary>Ответ</summary>

**B.** Состояние между заданиями сохраняется.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `--ephemeral`?

- A) Отключает логи
- B) Запускает задания в контейнере
- C) Раннер выполняет одно задание и снимается с регистрации
- D) Очищает машину после задания

<details><summary>Ответ</summary>

**C.** Уничтожение машины — забота автоматизации.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что указывают в `runs-on` для ARC?

- A) `self-hosted`
- B) Имя namespace
- C) Имя пода
- D) Имя scale set (имя Helm-релиза или `runnerScaleSetName`)

<details><summary>Ответ</summary>

**D.** Метку `self-hosted` ARC не поддерживает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что значит `minRunners: 0`?

- A) Простаивающих раннеров нет, под создаётся под задание
- B) Scale set выключен
- C) Без ограничения сверху
- D) Раннеры постоянные

<details><summary>Ответ</summary>

**A.** Цена — холодный старт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем JIT-раннер удобнее обычной регистрации?

- A) Он не требует сети
- B) Конфигурация приходит из API, на машине не нужен регистрационный токен
- C) Он постоянный
- D) Он бесплатный

<details><summary>Ответ</summary>

**B.** Endpoint `generate-jitconfig`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 `runs-on: { group: build-runners, labels: [linux] }`. Какой раннер подойдёт?

- A) Любой из группы
- B) GitHub-hosted linux
- C) Раннер из группы build-runners с меткой linux
- D) Любой с меткой linux

<details><summary>Ответ</summary>

**C.** Нужны и группа, и метки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Раннер с `--disableupdate` не обновляли 70 дней после выхода новой версии. Что будет?

- A) Он обновится сам
- B) Ничего
- C) Его удалят через 14 дней
- D) GitHub перестанет давать ему задания

<details><summary>Ответ</summary>

**D.** Срок — 63 дня.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему опасно монтировать `/var/run/docker.sock` в раннер?

- A) Любое задание получает root на хосте
- B) Docker работает медленнее
- C) Сокет недоступен из контейнера
- D) Не опасно

<details><summary>Ответ</summary>

**A.** `docker run -v /:/host`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 actionlint: `label "gpu" is unknown`. Что делать?

- A) Это ошибка GitHub
- B) Перечислить метку в `.github/actionlint.yaml` в `self-hosted-runner.labels`
- C) Переименовать метку в `self-hosted`
- D) Удалить `runs-on`

<details><summary>Ответ</summary>

**B.** actionlint не знает ваших меток.
→ [Экспертная теория](expert.ru.md)

</details>
