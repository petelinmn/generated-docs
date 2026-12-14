---
title: "Glossary: Application security"
lang: en
track: application-security
kind: track
doc: glossary
slug: application-security
tags: [security, application-security, glossary]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Glossary: Application security

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the “Hints” switch in the site header.

## Threat model

<!-- match: threat model, threat models, threat modelling, threat modeling -->

A description of what is protected, from whom, where the trust boundaries are and what can go wrong. [More](modules/01-security-basics/basics.en.md)

## Trust boundary

<!-- match: trust boundary, trust boundaries -->

A place where data passes from a less trusted part of a system to a more trusted one and has to be checked. [More](modules/01-security-basics/basics.en.md)

## Attack surface

<!-- match: attack surface -->

All the points through which an attacker can send data or trigger an action. [More](modules/01-security-basics/basics.en.md)

## STRIDE

<!-- match: =STRIDE -->

Six categories of threats: spoofing, tampering, repudiation, information disclosure, denial of service, elevation of privilege. [More](modules/01-security-basics/basics.en.md)

## OWASP

<!-- match: =OWASP -->

An open community for application security; publishes the Top 10, ASVS and cheat sheets. [More](modules/01-security-basics/basics.en.md)

## CWE, CVE and CVSS

<!-- match: =CWE, =CVE, =CVSS -->

CWE is a catalogue of weakness types, CVE identifies a specific vulnerability in a product, CVSS scores its severity. [More](modules/01-security-basics/advanced.en.md)

## Fail closed

<!-- match: fail closed, fail-closed, fail open, fail-open -->

Fail closed: an error in a check denies access. Fail open: an error allows it, which is a vulnerability. [More](modules/01-security-basics/basics.en.md)

## ReDoS

<!-- match: =ReDoS -->

Denial of service caused by a regular expression that takes exponential time on a crafted string. [More](modules/01-security-basics/advanced.en.md)

## Injection

<!-- match: injection, injections -->

User data gets into a command and is interpreted as a part of it. [More](modules/02-injection/basics.en.md)

## Parameterized query

<!-- match: parameterized query, parameterized queries, parameterization -->

A query where the SQL text and the values are sent separately, so a value cannot change the structure of the query. [More](modules/02-injection/basics.en.md)

## Argument injection

<!-- match: argument injection -->

A user value that starts with a hyphen is taken by a program as one of its options. [More](modules/02-injection/advanced.en.md)

## SSTI

<!-- match: =SSTI -->

Server-side template injection: user input is executed as a template on the server. [More](modules/02-injection/advanced.en.md)

## XSS

<!-- match: =XSS, cross-site scripting -->

Someone else's script runs in a user's browser on behalf of your site. [More](modules/03-xss/basics.en.md)

## Output encoding

<!-- match: output encoding -->

Converting characters so that in a given context they read as text and not as markup or code. [More](modules/03-xss/basics.en.md)

## Sanitization

<!-- match: sanitization, sanitizer, sanitizers -->

Removing dangerous elements and attributes from HTML while keeping the allowed markup. [More](modules/03-xss/advanced.en.md)

## CSP

<!-- match: =CSP, content security policy -->

A header with which a site tells the browser which scripts and resources are allowed. [More](modules/03-xss/advanced.en.md)

## Trusted Types

<!-- match: trusted types -->

A browser mechanism: dangerous DOM sinks accept only values produced by a declared policy. [More](modules/03-xss/expert.en.md)

## Same-origin policy

<!-- match: same-origin policy -->

The browser does not let a page read the data of another origin (scheme, host and port). [More](modules/03-xss/basics.en.md)
