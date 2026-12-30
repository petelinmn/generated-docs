---
title: "Словарь терминов: Terraform"
lang: ru
track: terraform
kind: track
doc: glossary
slug: terraform
tags: [terraform, glossary]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Terraform

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Инфраструктура как код

<!-- match: инфраструктура как код, инфраструктуры как кода, инфраструктуру как код, =IaC -->

Описание инфраструктуры в файлах под контролем версий. [Подробнее](modules/01-infrastructure-as-code/basics.ru.md)

## Дрейф

<!-- match: дрейф, дрейфа, дрейфом -->

Расхождение реальной инфраструктуры с её описанием. [Подробнее](modules/01-infrastructure-as-code/basics.ru.md)

## HCL

<!-- match: =HCL -->

Язык конфигурации Terraform из блоков и выражений. [Подробнее](modules/02-hcl-and-resources/basics.ru.md)

## Провайдер

<!-- match: провайдер, провайдера, провайдеры, провайдеров -->

Плагин Terraform для работы с конкретной платформой. [Подробнее](modules/02-hcl-and-resources/basics.ru.md)

## State

<!-- match: ~state -->

Записи Terraform о соответствии блоков конфигурации реальным объектам. [Подробнее](modules/04-state/basics.ru.md)

## Корневой модуль

<!-- match: корневой модуль, корневого модуля, корневом модуле -->

Папка, в которой запускают Terraform. [Подробнее](modules/05-modules/basics.ru.md)

## Workspace

<!-- match: ~workspace, workspaces -->

Отдельный state у той же конфигурации. [Подробнее](modules/06-environments/basics.ru.md)

## OIDC

<!-- match: =OIDC -->

Получение временных учётных данных по удостоверению конвейера. [Подробнее](modules/09-ci-cd/basics.ru.md)

## OpenTofu

<!-- match: =OpenTofu -->

Открытый форк Terraform. [Подробнее](modules/11-alternatives/basics.ru.md)
