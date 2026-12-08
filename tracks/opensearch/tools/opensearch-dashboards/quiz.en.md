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
updated: 2026-12-08
---

# Quiz: OpenSearch Dashboards

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the default Dashboards port?

- A) 3000
- B) 5601
- C) 9200
- D) 9300

<details><summary>Answer</summary>

**B.** 9200 is the OpenSearch REST API.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What links Discover to indices?

- A) A role alias
- B) An index template
- C) An index pattern
- D) An ISM policy

<details><summary>Answer</summary>

**C.** It sets names and the time field.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where do you write arbitrary REST requests?

- A) Discover
- B) Visualize
- C) Management
- D) Dev Tools

<details><summary>Answer</summary>

**D.** It is the console.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which aggregation gives the top paths?

- A) `terms`
- B) `date_histogram`
- C) `avg`
- D) `cardinality`

<details><summary>Answer</summary>

**A.** `cardinality` only counts distinct values.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A POST to the API without `osd-xsrf` returns:

- A) A redirect
- B) 400
- C) 200
- D) 500

<details><summary>Answer</summary>

**B.** The header is required.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to move dashboards between environments?

- A) `_reindex` the data
- B) With screenshots
- C) NDJSON export and import
- D) Copy the container

<details><summary>Answer</summary>

**C.** They are saved objects.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `overwrite=true` do on import?

- A) Deletes all others
- B) Creates copies
- C) Overwrites index data
- D) Replaces objects with the same ids

<details><summary>Answer</summary>

**D.** Interface objects only.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What are a saved search's `references` for?

- A) Linking to the index pattern
- B) Access rights
- C) Change history
- D) Caching

<details><summary>Answer</summary>

**A.** Export follows them.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 Team A and team B tenants. Can B see A's data?

- A) Only after export
- B) Yes, if the roles allow it
- C) Never
- D) Not in Dev Tools only

<details><summary>Answer</summary>

**B.** Tenants split objects, not data.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What happens if `.kibana` is deleted?

- A) Nothing
- B) The cluster turns red
- C) Dashboards are lost
- D) Application documents are lost

<details><summary>Answer</summary>

**C.** It holds interface objects.
→ [Expert theory](expert.en.md)

</details>
