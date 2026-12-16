---
title: "Упражнения: валидация схемы и её эволюция"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
status: draft
updated: 2026-12-16
---

# Упражнения: валидация схемы и её эволюция

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Enum

Ограничьте `status` значениями new, paid.

<details><summary>Подсказка</summary>

`enum`.

</details>

<details><summary>Решение</summary>

```javascript
properties: { status: { enum: ["new", "paid"] } }
```

</details>

## 2. Версия

Читайте документы обеих версий в приложении.

<details><summary>Подсказка</summary>

Поле `version`.

</details>

<details><summary>Решение</summary>

```javascript
const title = doc.version >= 2 ? doc.title : doc.name;
```

</details>

## 3. Пакеты

Мигрируйте по 1000 документов.

<details><summary>Подсказка</summary>

Фильтр по отсутствию версии и лимит.

</details>

<details><summary>Решение</summary>

```javascript
let ids;
do {
  ids = db.legacy.find({ version: { $exists: false } }, { _id: 1 }).limit(1000).toArray().map(d => d._id);
  db.legacy.updateMany({ _id: { $in: ids } }, { $set: { version: 2 } });
} while (ids.length);
```

</details>
