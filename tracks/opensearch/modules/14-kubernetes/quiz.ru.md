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
updated: 2026-12-08
---

# Квиз: OpenSearch в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что хранит данные узла при пересоздании пода?

- A) Service
- B) PersistentVolumeClaim
- C) Слой контейнера
- D) ConfigMap

<details><summary>Ответ</summary>

**B.** Том переживает под.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сколько узлов cluster manager нужно, чтобы пережить потерю одного?

- A) 1
- B) 4 как минимум
- C) 3
- D) 2

<details><summary>Ответ</summary>

**C.** Большинство из трёх — два.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какую долю памяти контейнера обычно отдают куче?

- A) Всю
- B) 10%
- C) 90%
- D) Около половины

<details><summary>Ответ</summary>

**D.** Остальное — файловый кэш.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что произойдёт без настроенного TLS в манифесте оператора?

- A) Используются демо-сертификаты
- B) Кластер не создастся
- C) Выпустятся доверенные сертификаты
- D) TLS выключится навсегда

<details><summary>Ответ</summary>

**A.** Демо-сертификаты не для продакшена.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `cluster.routing.allocation.enable: primaries`?

- A) Переносит первичные шарды
- B) Разрешает размещать только первичные шарды
- C) Удаляет реплики
- D) Останавливает запись

<details><summary>Ответ</summary>

**B.** Реплики не копируются зря.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Узел исключён через `exclude._name`, а шарды на нём остались. Почему?

- A) Нужен перезапуск
- B) Данные уже удалены
- C) Им некуда переехать
- D) Настройка не действует на узлы

<details><summary>Ответ</summary>

**C.** Размещение подчиняется ограничениям.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для увеличения диска узла?

- A) Новый namespace
- B) Удалить кластер
- C) Только изменить кучу
- D) `allowVolumeExpansion` у StorageClass

<details><summary>Ответ</summary>

**D.** Иначе PVC не расширить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой liveness-подход опасен?

- A) Требовать статус `green`
- B) Проверять TCP-порт
- C) Задать startup probe
- D) Увеличить таймаут

<details><summary>Ответ</summary>

**A.** Деградация кластера перезапустит все поды.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что защищает от потери зоны вместе с anti-affinity?

- A) Больший диск
- B) Allocation awareness по атрибуту зоны
- C) PDB
- D) Лимит CPU

<details><summary>Ответ</summary>

**B.** Копии шарда должны быть в разных зонах.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему нельзя отключить `legacyAPI` при старых ресурсах?

- A) Изменится пароль
- B) Ничего не случится
- C) CRD и объекты будут удалены
- D) Оператор замедлится

<details><summary>Ответ</summary>

**C.** Удаление CRD удаляет объекты.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как откатить неудачное обновление мажорной версии?

- A) Вернуть `general.version`
- B) Удалить поды
- C) Выключить SmartScaler
- D) Восстановить снимок в кластер старой версии

<details><summary>Ответ</summary>

**D.** Понижение версии не поддерживается.
→ [Экспертная теория](expert.ru.md)

</details>
