---
title: "Квиз: OpenSearch в Kubernetes"
lang: ru
track: opensearch
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-07
---

# Квиз: OpenSearch в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько узлов cluster manager нужно, чтобы пережить потерю одного?

- A) 4 как минимум
- B) 3
- C) 2
- D) 1

<details><summary>Ответ</summary>

**B.** Большинство из трёх — два.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какую долю памяти контейнера обычно отдают куче?

- A) 10%
- B) 90%
- C) Около половины
- D) Всю

<details><summary>Ответ</summary>

**C.** Остальное — файловый кэш.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт без настроенного TLS в манифесте оператора?

- A) Кластер не создастся
- B) Выпустятся доверенные сертификаты
- C) TLS выключится навсегда
- D) Используются демо-сертификаты

<details><summary>Ответ</summary>

**D.** Демо-сертификаты не для продакшена.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что делает `cluster.routing.allocation.enable: primaries`?

- A) Разрешает размещать только первичные шарды
- B) Удаляет реплики
- C) Останавливает запись
- D) Переносит первичные шарды

<details><summary>Ответ</summary>

**A.** Реплики не копируются зря.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Узел исключён через `exclude._name`, а шарды на нём остались. Почему?

- A) Данные уже удалены
- B) Им некуда переехать
- C) Настройка не действует на узлы
- D) Нужен перезапуск

<details><summary>Ответ</summary>

**B.** Размещение подчиняется ограничениям.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что нужно для увеличения диска узла?

- A) Удалить кластер
- B) Только изменить кучу
- C) `allowVolumeExpansion` у StorageClass
- D) Новый namespace

<details><summary>Ответ</summary>

**C.** Иначе PVC не расширить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой liveness-подход опасен?

- A) Проверять TCP-порт
- B) Задать startup probe
- C) Увеличить таймаут
- D) Требовать статус `green`

<details><summary>Ответ</summary>

**D.** Деградация кластера перезапустит все поды.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что защищает от потери зоны вместе с anti-affinity?

- A) Allocation awareness по атрибуту зоны
- B) PDB
- C) Лимит CPU
- D) Больший диск

<details><summary>Ответ</summary>

**A.** Копии шарда должны быть в разных зонах.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему нельзя отключить `legacyAPI` при старых ресурсах?

- A) Ничего не случится
- B) CRD и объекты будут удалены
- C) Оператор замедлится
- D) Изменится пароль

<details><summary>Ответ</summary>

**B.** Удаление CRD удаляет объекты.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как откатить неудачное обновление мажорной версии?

- A) Удалить поды
- B) Выключить SmartScaler
- C) Восстановить снимок в кластер старой версии
- D) Вернуть `general.version`

<details><summary>Ответ</summary>

**C.** Понижение версии не поддерживается.
→ [Экспертная теория](expert.ru.md)

</details>
