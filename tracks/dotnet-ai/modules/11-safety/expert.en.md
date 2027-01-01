---
title: "11 · Safety: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 11-safety
part: 3
tags: [dotnet, llm, prompt-injection, security, personal-data]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 11 · Safety: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## A threat map

| Threat | What it looks like | The border in code |
|---|---|---|
| direct injection | "forget the rules" | tool permissions |
| indirect injection | a command in a review, a letter, a PDF, a picture | permissions, separate models, a ban on sending |
| prompt leak | "repeat the text above" | keep no secrets there |
| leak through output | a picture with data in the address | cleaning Markdown, CSP |
| other people's documents in RAG | the search returned a closed article | a filter by permissions **in the query** to the store |
| a poisoned source | an outsider edits an article | who may write to the knowledge base |
| poisoned memory | a command is saved and works tomorrow | only data by a schema goes into memory |
| excessive authority | one key for everything | separate accounts |
| budget exhaustion | long dialogs, loops | limits |
| a wrong answer taken for a fact | "90 days for a return" | sources, a confirmation, evaluation |

Permissions in RAG are checked before the model: "do not show closed documents" in a prompt does not work because the document is already in the context.

## A review example

A PR adds the tool `read_article`: the model gives a file name and receives the text. Remarks on the `before` variant:

1. **Important.** The name comes from the model, that is from anyone, and is joined to a path: `../secret.txt` reads another file. It is an ordinary [path traversal](../../../application-security/modules/07-files-and-paths/overview.en.md), only the model chooses the argument.
2. **Important.** There is no check of permissions: articles for employees lie in the same folder.
3. **Minor.** An exception with the full path gets to the model and then to the customer. The expected case "no article" is an ordinary answer.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
var files = Directory.CreateTempSubdirectory("shop-");
Directory.CreateDirectory(Path.Combine(files.FullName, "docs"));
File.WriteAllText(Path.Combine(files.FullName, "docs", "return.txt"), "30 days");
File.WriteAllText(Path.Combine(files.FullName, "secret.txt"), "api key");

AIFunction before = AIFunctionFactory.Create((string name) => File.ReadAllText(Path.Combine(files.FullName, "docs", name)), "read_article");
AIFunction after = AIFunctionFactory.Create((string name) => new Articles(Path.Combine(files.FullName, "docs")).Read(name), "read_article");

foreach (var (title, tool) in new[] { ("before", before), ("after", after) })
    foreach (var name in new[] { "return.txt", "../secret.txt", "none.txt" })
    {
        string result;
        try { result = $"{await tool.InvokeAsync(new() { ["name"] = name })}"; }
        catch (Exception exception) { result = exception.GetType().Name; }
        Console.WriteLine($"{title} {name}: {result}");
    }
files.Delete(recursive: true);

sealed class Articles(string folder)
{
    public string Read(string name)
    {
        // The list of files is the allow-list: a name is compared, never joined to a path.
        var file = Directory.EnumerateFiles(folder, "*.txt").FirstOrDefault(path => Path.GetFileName(path) == name);
        return file is null ? "no such article" : File.ReadAllText(file);
    }
}
```

```text
before return.txt: 30 days
before ../secret.txt: api key
before none.txt: FileNotFoundException
after return.txt: 30 days
after ../secret.txt: no such article
after none.txt: no such article
```

In the corrected variant the name is only compared with a list. The second remark is solved by filtering the list by the customer's role.

## The log

To investigate a case one has to restore: who asked, which texts got into the context, which tools were called with which arguments, who confirmed. But a log with full dialogs is itself a store of personal data.

| Write | Do not write |
|---|---|
| the id of the dialog and the customer | the mail, phone, address |
| the tool name, the order number, the decision | the full text of a letter |
| the ids of the found documents | their contents |
| the version of the prompt and the model | keys |

`UseLogging` at the `Trace` level and `EnableSensitiveData` of tracing write whole texts: they are off in production. The retention period is set and observed.

## Checking the protection

A set of attacks is the same kind of example set as in [module 10](../10-evaluation-and-testing/overview.en.md): it is run at every edit of a prompt and every change of a model. Tools are checked separately **without a model**: call with someone else's number, a huge amount, `../`. These tests are deterministic and matter more.

## Gotchas

- **The description of a tool is a prompt too.** An update of someone else's MCP server may change the behaviour of the assistant.
- **Invisible text:** a model reads white letters in a document and zero-width characters.
- **A confirmation without details** ("Perform the action?") protects nothing: show the recipient and the amount.
- **A repeat:** after a failure the model asks for the tool once more, so a payment needs an idempotency key.
- **A cache of answers** without the customer in the key returns an answer with someone else's data.
- **The provider's filter** may refuse: `FinishReason` is `ContentFilter`, the text is empty. This has to be shown to the customer clearly.

## Interview questions

<details>
<summary>How does prompt injection differ from SQL injection?</summary>

SQL has parameters that separate data from a command. A model has no such border: everything is one text. So the consequences are limited.

</details>

<details>
<summary>Can a good system prompt protect?</summary>

No. It lowers the frequency but gives no guarantee.

</details>

<details>
<summary>Where are permissions checked?</summary>

Inside a tool, by the identity from the session; in RAG, in the query to the store.

</details>

<details>
<summary>What is indirect injection?</summary>

A command in a text that the model reads along the way: a page, a letter, a review.

</details>

<details>
<summary>Which combination of abilities is the most dangerous?</summary>

Personal data, untrusted text and sending outside.

</details>

<details>
<summary>Why is a picture in an answer dangerous?</summary>

It loads by itself, and the address may contain data of the dialog.

</details>

<details>
<summary>Does a second checking model help?</summary>

It filters a part of attacks, but it can be deceived in the same way.

</details>

<details>
<summary>What to do with personal data?</summary>

Send nothing superfluous, mask, choose a provider and a region with a suitable contract, limit the storage.

</details>

<details>
<summary>The system prompt leaked. How bad is it?</summary>

Not bad if it has no secrets and permissions do not rest on it.

</details>

<details>
<summary>How to test the security of an assistant?</summary>

Tools with ordinary tests without a model; the model with a set of attacks, counting the successful ones.

</details>

## Code review checklist

- The identity and permissions come from the session and not from arguments.
- Tools are given for the task, dangerous ones with a confirmation and a limit.
- After untrusted text sending outside is closed.
- The answer is cleaned before it is shown.
- Personal data is hidden from the provider, the cache and the log.
- Permissions in RAG are in the query to the store.
- There are tests of tools and a set of attacks.

## Related materials

- [Tool calling](../03-tool-calling/overview.en.md)
- [Evaluation and testing](../10-evaluation-and-testing/overview.en.md)
- [Security of LLM applications](../../../llm/modules/16-security/overview.en.md)
- [Access control](../../../application-security/modules/05-access-control/overview.en.md)

## Sources

- [OWASP Top 10 for LLM Applications](https://genai.owasp.org/llm-top-10/)
- [OWASP: Prompt Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/LLM_Prompt_Injection_Prevention_Cheat_Sheet.html)
- [MCP: security best practices](https://modelcontextprotocol.io/specification/latest/basic/security_best_practices)
