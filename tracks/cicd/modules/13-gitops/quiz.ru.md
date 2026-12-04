---
title: "Квиз: GitOps в конвейере"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: GitOps в конвейере

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает CI в pull-модели GitOps?

- A) Ничего: всё делает агент
- B) Публикует образ и меняет тег в репозитории конфигурации
- C) Выполняет `kubectl apply` в production
- D) Хранит kubeconfig кластера

<details><summary>Ответ</summary>

**B.** Применяет агент в кластере.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему окружения лучше держать каталогами overlays, а не ветками?

- A) Каталоги быстрее синхронизируются
- B) Так требует kustomize
- C) Разница видна одним diff, продвижение — одна строка, нет конфликтов слияния
- D) Ветки не поддерживаются Argo CD

<details><summary>Ответ</summary>

**C.** Ветки окружений расходятся.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Почему `newTag: latest` — ошибка в GitOps?

- A) kustomize не поддерживает latest
- B) latest медленнее скачивается
- C) Это не ошибка
- D) Git не меняется, и агент не видит новой версии

<details><summary>Ответ</summary>

**D.** Нужен неизменяемый тег или дайджест.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где лежат учётные данные кластера в pull-модели?

- A) Только внутри кластера, у агента
- B) В секретах CI
- C) В репозитории конфигурации
- D) У каждого разработчика

<details><summary>Ответ</summary>

**A.** CI доступа к кластеру не имеет.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какой принцип OpenGitOps описывает постоянное выравнивание состояния?

- A) Pulled Automatically
- B) Continuously Reconciled
- C) Declarative
- D) Versioned and Immutable

<details><summary>Ответ</summary>

**B.** Агенты сравнивают фактическое и желаемое состояние.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Второй пайплайн получил `! [rejected] main -> main (fetch first)`. Что делать скрипту?

- A) Упасть и ждать человека
- B) Ничего: изменение уже применено
- C) Взять свежее состояние, повторить изменение и push
- D) `git push --force`

<details><summary>Ответ</summary>

**C.** Force затрёт чужую выкладку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Каким токеном лучше писать в чужой config-репозиторий из Actions?

- A) `GITHUB_TOKEN`
- B) Пароль пользователя
- C) Классический PAT со scope `repo`
- D) Токен GitHub App на один репозиторий

<details><summary>Ответ</summary>

**D.** `GITHUB_TOKEN` действует только на свой репозиторий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что решает слияние PR продвижения в production?

- A) Что версия выкатывается в production
- B) Что образ будет пересобран
- C) Что тесты пропускаются
- D) Ничего: выкладка уже прошла

<details><summary>Ответ</summary>

**A.** После слияния агент синхронизирует production.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Какой ресурс Flux выбирает тег по semver?

- A) `GitRepository`
- B) `ImagePolicy`
- C) `ImageRepository`
- D) `ImageUpdateAutomation`

<details><summary>Ответ</summary>

**B.** `ImageRepository` сканирует, `ImageUpdateAutomation` коммитит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Скрипт обновления запущен второй раз с тем же тегом. Что правильно?

- A) Упасть с ошибкой
- B) Откатить тег
- C) Ничего не коммитить
- D) Сделать пустой коммит

<details><summary>Ответ</summary>

**C.** `staging already at 1.5.1`: идемпотентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Конфигурация в том же репозитории, CI коммитит тег токеном App. Что произойдёт?

- A) Ничего: коммиты CI не запускают workflow
- B) Push будет отклонён
- C) Argo CD откатит коммит
- D) Коммит запустит CI снова — нужен фильтр путей или `[skip ci]`

<details><summary>Ответ</summary>

**D.** Только `GITHUB_TOKEN` не создаёт новых запусков.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Инженер сделал `kubectl rollout undo` в кластере с self-heal. Что будет?

- A) Агент вернёт версию из Git
- B) Откат сохранится
- C) Git обновится автоматически
- D) Кластер остановится

<details><summary>Ответ</summary>

**A.** Откат в GitOps — `git revert`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Пайплайн зелёный, а новый под не стартует. Почему CI этого не заметил?

- A) CI всегда это замечает
- B) CI закончился на коммите тега; выкладку делает агент
- C) Ошибка в kustomize
- D) Нужен `fetch-depth: 0`

<details><summary>Ответ</summary>

**B.** Нужна обратная связь от агента.
→ [Экспертная теория](expert.ru.md)

</details>
