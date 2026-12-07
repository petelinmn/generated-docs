---
title: "Quiz: OpenSearch Dashboards"
lang: en
track: opensearch
kind: library
doc: quiz
slug: opensearch-dashboards
part: 2
tags: [opensearch, opensearch-dashboards, visualization, dev-tools, saved-objects]
versions: "OpenSearch Dashboards 3.10.0; OpenSearch 3.10.1"
status: draft
updated: 2026-12-07
---

# Quiz: OpenSearch Dashboards

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What links Discover to indices?

- A) An index template
- B) An index pattern
- C) An ISM policy
- D) A role alias

<details><summary>Answer</summary>

**B.** It sets names and the time field.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where do you write arbitrary REST requests?

- A) Visualize
- B) Management
- C) Dev Tools
- D) Discover

<details><summary>Answer</summary>

**C.** It is the console.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which aggregation gives the top paths?

- A) `date_histogram`
- B) `avg`
- C) `cardinality`
- D) `terms`

<details><summary>Answer</summary>

**D.** `cardinality` only counts distinct values.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A POST to the API without `osd-xsrf` returns:

- A) 400
- B) 200
- C) 500
- D) A redirect

<details><summary>Answer</summary>

**A.** The header is required.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How to move dashboards between environments?

- A) With screenshots
- B) NDJSON export and import
- C) Copy the container
- D) `_reindex` the data

<details><summary>Answer</summary>

**B.** They are saved objects.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `overwrite=true` do on import?

- A) Creates copies
- B) Overwrites index data
- C) Replaces objects with the same ids
- D) Deletes all others

<details><summary>Answer</summary>

**C.** Interface objects only.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What are a saved search's `references` for?

- A) Access rights
- B) Change history
- C) Caching
- D) Linking to the index pattern

<details><summary>Answer</summary>

**D.** Export follows them.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Team A and team B tenants. Can B see A's data?

- A) Yes, if the roles allow it
- B) Never
- C) Not in Dev Tools only
- D) Only after export

<details><summary>Answer</summary>

**A.** Tenants split objects, not data.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What happens if `.kibana` is deleted?

- A) The cluster turns red
- B) Dashboards are lost
- C) Application documents are lost
- D) Nothing

<details><summary>Answer</summary>

**B.** It holds interface objects.
→ [Expert theory](expert.en.md)

</details>
