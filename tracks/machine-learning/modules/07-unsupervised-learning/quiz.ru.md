---
title: "Квиз: Обучение без учителя"
lang: ru
track: machine-learning
kind: module
doc: quiz
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Квиз: Обучение без учителя

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем отличается обучение без учителя?

- A) меньше данных
- B) нет правильных ответов
- C) не нужны признаки
- D) всегда нейросети

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит с инерцией при росте `k`?

<details><summary>Ответ</summary>

Уменьшается всегда.

</details>

## 3. 🟢 Зачем PCA?

<details><summary>Ответ</summary>

Меньше столбцов с сохранением разброса.

</details>

## 4. 🟢 Кто даёт названия кластерам?

<details><summary>Ответ</summary>

Человек.

</details>

## 5. 🟡 Силуэт: 0,70; 0,86; 0,71 для `k` = 2, 3, 4. Что выбрать?

<details><summary>Ответ</summary>

3.

</details>

## 6. 🟡 Что задаёт `contamination`?

<details><summary>Ответ</summary>

Долю объектов, помечаемых аномальными.

</details>

## 7. 🟡 Нужны группы произвольной формы и шум. Алгоритм?

<details><summary>Ответ</summary>

DBSCAN/HDBSCAN.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: k-means по `[id, orders, basket]`

<details><summary>Ответ</summary>

Идентификатор участвует в расстоянии; нет масштабирования.

</details>

## 9. 🔴 Масштабирует ли PCA признаки сам?

<details><summary>Ответ</summary>

Нет, только центрирует.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как убедиться, что сегменты полезны?

<details><summary>Ключевые пункты ответа</summary>

- устойчивость к выборке;
- различимое поведение;
- эксперимент с разными действиями.

</details>
