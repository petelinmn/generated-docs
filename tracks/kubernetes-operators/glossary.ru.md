---
title: "Словарь терминов: Операторы Kubernetes"
lang: ru
track: kubernetes-operators
kind: track
doc: glossary
slug: kubernetes-operators
tags: [kubernetes-operators, glossary]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Операторы Kubernetes

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Оператор

<!-- match: оператор, оператора, операторы, оператором -->

Контроллер со своими типами ресурсов, автоматизирующий эксплуатацию приложения. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## Согласование

<!-- match: согласование, согласования, согласованием -->

Приведение действительного состояния к желаемому. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## Финализатор

<!-- match: финализатор, финализатора, финализаторы -->

Метка, откладывающая удаление объекта до выполнения уборки. [Подробнее](modules/01-api-and-controllers/advanced.ru.md)

## envtest

<!-- match: envtest -->

Локальные API-сервер и etcd для тестов без кластера. [Подробнее](modules/01-api-and-controllers/basics.ru.md)

## client-go

<!-- match: client-go -->

Официальная библиотека Go для работы с API Kubernetes. [Подробнее](modules/02-client-go/basics.ru.md)

## Informer

<!-- match: informer -->

Локальный кэш объектов API с подпиской на изменения. [Подробнее](modules/02-client-go/basics.ru.md)

## Очередь задач

<!-- match: очередь задач, очереди задач, `workqueue` -->

Очередь ключей с объединением повторов и задержками. [Подробнее](modules/02-client-go/basics.ru.md)

## CRD

<!-- match: CRD, `CustomResourceDefinition` -->

Объект, добавляющий в API Kubernetes новый тип ресурса. [Подробнее](modules/03-custom-resources/basics.ru.md)

## CEL

<!-- match: CEL -->

Язык выражений, которым задают проверки объектов на API-сервере. [Подробнее](modules/03-custom-resources/advanced.ru.md)
