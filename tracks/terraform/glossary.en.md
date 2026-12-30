---
title: "Glossary: Terraform"
lang: en
track: terraform
kind: track
doc: glossary
slug: terraform
tags: [terraform, glossary]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Glossary: Terraform

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted, a click opens the explanation. The highlighting can be switched off with the "Hints" toggle in the site header.

## Infrastructure as code

<!-- match: infrastructure as code, =IaC -->

Describing infrastructure in files under version control. [More](modules/01-infrastructure-as-code/basics.en.md)

## Drift

<!-- match: drift -->

A divergence of real infrastructure from its description. [More](modules/01-infrastructure-as-code/basics.en.md)

## HCL

<!-- match: =HCL -->

Terraform's configuration language of blocks and expressions. [More](modules/02-hcl-and-resources/basics.en.md)

## Provider

<!-- match: provider, providers -->

A Terraform plugin for a particular platform. [More](modules/02-hcl-and-resources/basics.en.md)

## State

<!-- match: ~state -->

Terraform's records mapping configuration blocks to real objects. [More](modules/04-state/basics.en.md)

## Root module

<!-- match: root module -->

The folder where Terraform is run. [More](modules/05-modules/basics.en.md)

## Workspace

<!-- match: ~workspace, workspaces -->

A separate state of the same configuration. [More](modules/06-environments/basics.en.md)

## OIDC

<!-- match: =OIDC -->

Obtaining temporary credentials from the pipeline identity. [More](modules/09-ci-cd/basics.en.md)

## OpenTofu

<!-- match: =OpenTofu -->

An open fork of Terraform. [More](modules/11-alternatives/basics.en.md)
