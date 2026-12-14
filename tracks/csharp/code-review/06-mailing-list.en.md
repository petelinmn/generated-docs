---
title: "06 · Mailing list"
lang: en
track: csharp
kind: code-review
doc: task
slug: 06-mailing-list
part: 1
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 06 · Mailing list 🟢

🌐 [Русский](06-mailing-list.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds a list of mailing recipients.

- Addresses are compared **case-insensitively**. One address cannot be in the list twice.
- `Subscribe` returns `false` if the address is already subscribed, and the list does not change.
- `Subscribers` gives the recipients in the order of subscription, read-only.
- `Find` searches by address and returns `null` if it is absent.
- `RemoveInactive` removes those with no activity since the `cutoff` date and returns their number. A removed address can be subscribed again.
- The format of an address is validated before the call.

## Code

`MailingList.cs`:

```csharp
namespace Shop.Mailing;

public sealed class Subscriber(string email, DateOnly lastSeen)
{
    public string Email { get; } = email;

    public DateOnly LastSeen { get; set; } = lastSeen;

    public override bool Equals(object? obj) =>
        obj is Subscriber other &&
        string.Equals(Email, other.Email, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode() => Email.GetHashCode();
}

public sealed class MailingList
{
    private readonly HashSet<Subscriber> _unique = new();
    private readonly List<Subscriber> _ordered = new();

    public List<Subscriber> Subscribers => _ordered;

    public bool Subscribe(string email, DateOnly today)
    {
        var subscriber = new Subscriber(email, today);
        _ordered.Add(subscriber);
        return _unique.Add(subscriber);
    }

    public Subscriber? Find(string email) =>
        _ordered.First(s => s.Email == email);

    public int RemoveInactive(DateOnly cutoff)
    {
        var removed = 0;

        foreach (var subscriber in _ordered.ToList())
        {
            if (subscriber.LastSeen < cutoff)
            {
                _ordered.Remove(subscriber);
                removed++;
            }
        }

        return removed;
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**5 problems:** 2 blockers and 3 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 13 · blocker · `GetHashCode` disagrees with `Equals`**

`Equals` ignores case and the hash code does not. `HashSet<T>` compares hashes first and usually never reaches `Equals`, so `ann@x.com` and `ANN@x.com` live in it as two recipients.

Fix: `StringComparer.OrdinalIgnoreCase.GetHashCode(Email)`.

**PR comment:** "Blocker: equal objects give different hash codes, the `HashSet` lets duplicates through."

</details>

<details><summary>Problem 2</summary>

**Line 21 · important · the internal list is exposed**

The property returns `_ordered` itself. Any code can add or remove a recipient bypassing the uniqueness check, and `_ordered` will disagree with `_unique`.

Fix: the type `IReadOnlyList<Subscriber>` and `_ordered.AsReadOnly()`. The property type alone is not enough: the reference can be cast back to `List<T>`.

**PR comment:** "`Subscribers` hands out a mutable list. Return a read-only wrapper."

</details>

<details><summary>Problem 3</summary>

**Lines 26–27 · blocker · a duplicate gets into the list before the check**

The recipient is first added to `_ordered`, and only then it turns out whether it was in `_unique`. The method returns `false`, but the address is already in the list twice and will get two letters.

Fix: `_unique.Add` first, and `_ordered.Add` only on success.

**PR comment:** "Blocker: `false` is returned, but the duplicate has already been added."

</details>

<details><summary>Problem 4</summary>

**Line 31 · important · `Find` is case-sensitive and throws**

`==` compares strings case-sensitively, and `First` throws `InvalidOperationException` when nothing matches. The requirements are case-insensitive and `null`.

Fix: `FirstOrDefault` with `string.Equals(..., StringComparison.OrdinalIgnoreCase)`.

**PR comment:** "`Find` has to return `null` and ignore case."

</details>

<details><summary>Problem 5</summary>

**Lines 33–46 · important · removal does not touch `_unique`**

The recipient disappears from the list but stays in the set. A new subscription returns `false`, and with the current order of additions in `Subscribe` the behaviour gets even more confusing.

Fix: remove from both collections — `_unique.RemoveWhere` and `_ordered.RemoveAll`.

**PR comment:** "`RemoveInactive` cleans only the list: a removed address cannot be subscribed again."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 37.** `foreach (var subscriber in _ordered.ToList())` with removal from `_ordered` inside the loop does not throw: a copy is enumerated.
- **Line 9.** `LastSeen` is mutable although the object sits in a `HashSet`. This is safe because the field takes part neither in `Equals` nor in `GetHashCode`.

</details>

<details><summary>Remarks that do not count</summary>

Two collections with the same data have to be kept consistent by hand: one `Dictionary<string, Subscriber>` with a comparer would be enough if the subscription order can be obtained by sorting. `_ordered.Remove` in a loop takes quadratic time on large lists.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/MailingList.cs](code/Fixed/MailingList.cs), [code/Tests/MailingTests.cs](code/Tests/MailingTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~MailingTests"
```

</details>

<details><summary>Related materials</summary>

- [05 · Interfaces, structs, records](../modules/05-interfaces-structs-records/overview.en.md)
- [06 · Collections and generics](../modules/06-collections-and-generics/overview.en.md)
- [04 · OOP: classes and objects](../modules/04-oop-basics/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Object.GetHashCode](https://learn.microsoft.com/en-us/dotnet/api/system.object.gethashcode)
- [`List<T>.AsReadOnly`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.asreadonly)

</details>
