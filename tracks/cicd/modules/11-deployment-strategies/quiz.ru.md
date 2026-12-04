---
title: "Квиз: Стратегии развёртывания"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Квиз: Стратегии развёртывания

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая стратегия даёт простой при выкладке?

- A) Canary
- B) Recreate
- C) Rolling update
- D) Blue-green

<details><summary>Ответ</summary>

**B.** Recreate останавливает все старые копии до запуска новых.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как откатить blue-green?

- A) `kubectl rollout undo`
- B) Откатить базу данных
- C) Переключить трафик обратно на старую среду
- D) Пересобрать старую версию

<details><summary>Ответ</summary>

**C.** Старая среда остаётся живой до конца выкладки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему smoke test в `switch.sh` идёт напрямую в `learn-app-$target`, а не через прокси?

- A) Прокси не отвечает на wget
- B) Так быстрее
- C) Иначе nginx не перезагрузится
- D) Прокси ещё смотрит на старую версию

<details><summary>Ответ</summary>

**D.** Проверять нужно то, на что собираемся переключить.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 В upstream веса 9 и 1. Что получат пользователи?

- A) Около 10% запросов — на новую версию
- B) 10% пользователей навсегда на новой версии
- C) Новая версия — после 9 запросов к старой
- D) Ошибку конфигурации

<details><summary>Ответ</summary>

**A.** Веса распределяют запросы, не пользователей.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что значит «развёртывание без релиза»?

- A) Выкладка в staging
- B) Код в production, но функция выключена флагом
- C) Код собран, но не выложен
- D) Выкладка без тега

<details><summary>Ответ</summary>

**B.** Флаги отделяют выкладку от включения.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Job `rollback` с `if: failure()` и `needs: analyze`. Когда он запустится?

- A) Только если упал сам `rollback`
- B) Никогда: `needs` и `failure()` несовместимы
- C) Когда `analyze` (или job до него) упал
- D) Всегда после `analyze`

<details><summary>Ответ</summary>

**C.** В act при плохих метриках сработал именно он.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как переименовать столбец без простоя при rolling update?

- A) `ALTER TABLE … RENAME COLUMN` в той же выкладке
- B) Recreate с переименованием
- C) Канарейка на 1%
- D) Expand → migrate → contract отдельными выкладками

<details><summary>Ответ</summary>

**D.** Старая и новая версии работают с одной схемой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем хеш `флаг:пользователь` лучше `random() < p` для раскатки?

- A) Пользователь стабильно в одной корзине, рост процента только добавляет
- B) Хеш быстрее
- C) random нельзя использовать в Python
- D) Разницы нет

<details><summary>Ответ</summary>

**A.** `everyone from 10% still on at 50%: True`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему образ не пересобирают для production после staging?

- A) Иначе не сработает `environment`
- B) В production должно попасть ровно то, что проверили
- C) Пересборка запрещена GitHub
- D) Ради экономии кэша

<details><summary>Ответ</summary>

**B.** Продвигается один артефакт, по дайджесту.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что делает шаг `pause: {}` в Argo Rollouts?

- A) Пауза 10 минут по умолчанию
- B) Откатывает rollout
- C) Ждёт ручного promote
- D) Пауза 0 секунд

<details><summary>Ответ</summary>

**C.** Без `duration` пауза бессрочная.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 `replicas: 4`, стратегия по умолчанию. Сколько подов может быть во время rolling update?

- A) Ровно 4
- B) От 4 до 8
- C) От 2 до 6
- D) От 3 до 5

<details><summary>Ответ</summary>

**D.** 25% от 4 = 1: surge вверх, unavailable вниз.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Канарейка: 140 запросов, 0 ошибок. Что делать анализу?

- A) Не продвигать: данных недостаточно
- B) Продвигать: 0% ошибок
- C) Откатить базу
- D) Увеличить вес до 100%

<details><summary>Ответ</summary>

**A.** Минимальный объём трафика — часть анализа.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что делает Kubernetes, когда выкладка превысила `progressDeadlineSeconds`?

- A) Перезапускает узел
- B) Только помечает `ProgressDeadlineExceeded`; откат — дело конвейера
- C) Автоматически откатывает
- D) Удаляет Deployment

<details><summary>Ответ</summary>

**B.** `kubectl rollout status` завершится с ошибкой.
→ [Экспертная теория](expert.ru.md)

</details>
