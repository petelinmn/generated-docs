---
title: "Основы машинного обучения"
lang: ru
track: machine-learning
kind: track
doc: overview
slug: machine-learning
tags: [machine-learning, statistics, neural-networks, model-evaluation]
versions: "Python 3.13; scikit-learn 1.10"
default_level: 4
status: draft
updated: 2026-12-30
---

# Основы машинного обучения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Машинное обучение подбирает правило по примерам, а не пишет его вручную. Трек объясняет, из чего состоит такая работа: данные, признаки, обучение, честная оценка качества и эксплуатация. Это фундамент для трека [LLM](../llm/overview.ru.md), где модели используются готовыми.

Примеры проверены на Python 3.13, NumPy 2.6, pandas 3.1 и scikit-learn 1.10.

## Как читать трек

Модули читаются по порядку. Сквозной пример — покупатели «Лавки чая»; настоящих данных нет, поэтому примеры создают их программой с фиксированным начальным значением генератора. Для запуска достаточно `pip install numpy pandas scikit-learn`. Незнакомые понятия объясняет [словарь](glossary.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Язык и среда | Python и Jupyter |
| Инструменты | NumPy, pandas, scikit-learn; PyTorch в модулях о нейросетях |
| Тесты | pytest (с уровня 6) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Что такое машинное обучение](modules/01-what-is-machine-learning/overview.ru.md) — задачи, данные, обучение с учителем и без, когда ML не нужен
- [02 · Математический минимум](modules/02-math-minimum/overview.ru.md) — векторы, производные, вероятности, описательная статистика
- [03 · Подготовка данных](modules/03-data-preparation/overview.ru.md) — пропуски, выбросы, кодирование, масштабирование, разбиение
- [04 · Линейные модели](modules/04-linear-models/overview.ru.md) — линейная и логистическая регрессия, градиентный спуск
- [05 · Оценка моделей](modules/05-model-evaluation/overview.ru.md) — метрики, кросс-валидация, переобучение, утечка данных

### Часть 2. Продвинутые темы

- [06 · Деревья и ансамбли](modules/06-trees-and-ensembles/overview.ru.md) — решающие деревья, случайный лес, градиентный бустинг
- [07 · Обучение без учителя](modules/07-unsupervised-learning/overview.ru.md) — кластеризация, понижение размерности, аномалии
- [08 · Признаки и конвейеры](modules/08-feature-engineering-and-pipelines/overview.ru.md) — построение и отбор признаков, `Pipeline`, подбор гиперпараметров
- [09 · Нейросети](modules/09-neural-networks/overview.ru.md) — слои, обратное распространение, оптимизаторы, регуляризация

### Часть 3. Темы для опытных

- [10 · Свёртки и последовательности](modules/10-convolutions-and-sequences/overview.ru.md) — CNN, рекуррентные сети, внимание и трансформеры
- [11 · Рекомендации и временные ряды](modules/11-recommendations-and-time-series/overview.ru.md) — коллаборативная фильтрация, прогнозирование
- [12 · ML в эксплуатации](modules/12-ml-in-production/overview.ru.md) — версии данных и моделей, развёртывание, дрейф, мониторинг

## Связанные треки

- [LLM](../llm/overview.ru.md) — большие языковые модели
- [Python](../python/overview.ru.md) — язык примеров
- [Алгоритмы](../algorithms/overview.ru.md) — сложность и структуры данных
- [NumPy](../numpy/overview.ru.md)

## Источники

- [scikit-learn User Guide](https://scikit-learn.org/stable/user_guide.html)
- [Google Machine Learning Crash Course](https://developers.google.com/machine-learning/crash-course)
- [PyTorch tutorials](https://docs.pytorch.org/tutorials/)
