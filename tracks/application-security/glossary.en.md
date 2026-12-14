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

## CSRF

<!-- match: =CSRF -->

Request forgery: a foreign page makes the browser send a request with the user's credentials. [More](modules/04-cross-site-requests/basics.en.md)

## CORS

<!-- match: =CORS -->

The mechanism by which a server lets another origin read its responses. [More](modules/04-cross-site-requests/basics.en.md)

## SameSite

<!-- match: =SameSite -->

A cookie attribute that decides whether it is sent with cross-site requests. [More](modules/04-cross-site-requests/basics.en.md)

## Preflight

<!-- match: preflight -->

An OPTIONS request with which the browser asks permission before a non-simple cross-origin request. [More](modules/04-cross-site-requests/basics.en.md)

## Clickjacking

<!-- match: clickjacking -->

A trick in which the user clicks an invisible framed page. [More](modules/04-cross-site-requests/basics.en.md)

## IDOR

<!-- match: =IDOR -->

Access to someone else's object by changing an identifier, because permissions are not checked. [More](modules/05-access-control/basics.en.md)

## Mass assignment

<!-- match: mass assignment -->

The client sets model fields it must not change, because the request is bound as a whole. [More](modules/05-access-control/basics.en.md)

## SSRF

<!-- match: =SSRF -->

The attacker makes the server send a request to an address of their choosing. [More](modules/06-ssrf/basics.en.md)

## DNS rebinding

<!-- match: DNS rebinding -->

A name resolves to one address during the check and to another on connect. [More](modules/06-ssrf/basics.en.md)

## Path traversal

<!-- match: path traversal -->

Leaving the allowed directory through `..`, an absolute path or a link. [More](modules/07-files-and-paths/basics.en.md)

## Zip slip

<!-- match: zip slip -->

An archive entry with `..` in its name that writes a file outside the extraction directory. [More](modules/07-files-and-paths/basics.en.md)

## Deserialization

<!-- match: deserialization -->

Restoring objects from bytes or text; dangerous when the data chooses the type. [More](modules/08-deserialization-and-xml/basics.en.md)

## XXE

<!-- match: =XXE -->

An external XML entity that reads a file or an address while the document is parsed. [More](modules/08-deserialization-and-xml/basics.en.md)

## Managed identity

<!-- match: managed identity, managed identities -->

An identity the cloud gives to an application: temporary tokens with no secrets to store. [More](modules/09-secrets-and-configuration/basics.en.md)

## HSTS

<!-- match: =HSTS -->

A header telling the browser to reach the site over HTTPS only. [More](modules/09-secrets-and-configuration/basics.en.md)

## SBOM

<!-- match: =SBOM -->

The list of components and versions an application is built from. [More](modules/10-supply-chain/basics.en.md)

## Dependency confusion

<!-- match: dependency confusion -->

A build takes from a public registry a package named like an internal one. [More](modules/10-supply-chain/basics.en.md)

## Typosquatting

<!-- match: typosquatting -->

A malicious package with a name resembling a popular one. [More](modules/10-supply-chain/basics.en.md)

## BOLA

<!-- match: =BOLA -->

Access to someone else's object through an API because object permissions are not checked. [More](modules/11-api-security/basics.en.md)

## TOCTOU

<!-- match: =TOCTOU -->

The state changes between its check and its use. [More](modules/12-business-logic-and-races/basics.en.md)

## Idempotency key

<!-- match: idempotency key -->

An operation identifier by which a repeated request is not executed again. [More](modules/12-business-logic-and-races/basics.en.md)

## SAST and DAST

<!-- match: =SAST, =DAST -->

SAST analyses source code, DAST tests a running application from outside. [More](modules/14-secure-sdlc/basics.en.md)

## Fuzzing

<!-- match: fuzzing -->

Feeding many random inputs in search of failures. [More](modules/14-secure-sdlc/basics.en.md)

## ASVS

<!-- match: =ASVS -->

The OWASP standard of verifiable application security requirements. [More](modules/14-secure-sdlc/basics.en.md)
