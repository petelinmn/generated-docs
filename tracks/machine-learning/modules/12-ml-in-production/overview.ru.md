---
title: "ML в эксплуатации"
lang: ru
track: machine-learning
kind: module
doc: overview
slug: 12-ml-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, mlops, model-versioning, data-drift, monitoring]
versions: "Python 3.13; scikit-learn 1.10; joblib"
status: draft
updated: 2026-12-30
---

# ML в эксплуатации

🌐 **Русский** · [English](overview.en.md)

## Коротко

Обученная модель — только начало. Её нужно сохранить вместе с подготовкой, знать, из каких данных и кода она получена, выдавать предсказания и замечать, когда мир изменился.

## Ключевые идеи

- Сохраняют весь конвейер, а не только веса.
- У модели есть паспорт: версии, данные, метрики.
- Файл модели из чужого источника опасен.
- Данные дрейфуют, качество падает незаметно.

## Минимальный пример

```python
joblib.dump(pipeline, "model.joblib")
```

## Когда это нужно

- ✅ Любая модель, предсказания которой кто-то использует.
- ❌ Разовый анализ.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сохранение модели, версии, пакетная и онлайн-выдача, дрейф |
| [2. Продвинутая теория](advanced.ru.md) | реестр, схемы, теневой запуск, мониторинг |
| [3. Экспертная теория](expert.ru.md) | воспроизводимость, переобучение по расписанию, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn machine-learning 12-ml-in-production level 5` |
| 6. Тесты | ещё не создан — `/learn machine-learning 12-ml-in-production level 6` |

## Связанные материалы

- Раньше: [08 · Признаки и конвейеры](../08-feature-engineering-and-pipelines/overview.ru.md), [05 · Оценка моделей](../05-model-evaluation/overview.ru.md)
- [Observability](../../../observability/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md)
