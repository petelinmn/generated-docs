---
title: "10 · A background job queue"
lang: en
track: javascript
kind: code-review
doc: task
slug: 10-job-queue
part: 3
tags: [code-review]
versions: "Node.js 24"
status: draft
updated: 2026-12-16
---


# 10 · A background job queue 🔴

🌐 [Русский](10-job-queue.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A queue runs jobs one at a time. Requirements:

- `push(job)` returns a promise with the result of that very job.
- Jobs run strictly in order, one at a time.
- A failed job does not stop the queue.
- A job slower than `timeout` ms is rejected with an error; after a success the timer does not keep the process alive.

## Code

`job-queue.js`:

```javascript
export function createQueue({ timeout = 1000 } = {}) {
  const jobs = []
  let running = false

  async function drain() {
    running = true
    while (jobs.length > 0) {
      const { job, resolve } = jobs.shift()
      const timer = new Promise((_, reject) => setTimeout(() => reject(new Error('timeout')), timeout))
      const result = await Promise.race([job(), timer])
      resolve(result)
    }
    running = false
  }

  return function push(job) {
    return new Promise((resolve) => {
      jobs.push({ job, resolve })
      if (!running) drain()
    })
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 9 · important · the timer is never cleared**

After a successful job the timer stays. The process does not exit until it fires, and frequent jobs pile up thousands of timers. Keep the id and call `clearTimeout` in `finally`.

**PR comment:** "`clearTimeout` in `finally`"

</details>

<details><summary>Problem 2</summary>

**Line 10 · blocker · a job error stops the queue for ever**

The exception leaves `drain`: `running` stays `true` and new jobs only accumulate. Put `try/catch/finally` inside the loop.

**PR comment:** "Blocker: one error kills the queue"

</details>

<details><summary>Problem 3</summary>

**Lines 17 and 18 · blocker · the job's promise is never rejected**

Only `resolve` is kept. The caller of a failed job waits for ever and never learns of the error. Keep `reject` as well.

**PR comment:** "Blocker: the caller hangs"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 19.** There is no race between the check and the flag: `drain` sets `running = true` synchronously before the first `await`, and JavaScript runs that stretch without interruption.

</details>

<details><summary>Comments that do not count</summary>

A timeout does not cancel the job: it keeps running alongside the next one. Pass it an `AbortSignal`. `shift` is O(n) on large queues.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/job-queue.js](code/fixed/job-queue.js), [code/tests/job-queue.test.js](code/tests/job-queue.test.js).

```bash
cd tracks/javascript/code-review/code
node --test tests/job-queue.test.js
```

</details>

<details><summary>Related materials</summary>

- [The event loop and concurrency](../modules/13-event-loop-and-concurrency/overview.en.md)
- [Errors and debugging](../modules/14-errors-and-debugging/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Promise.race](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/race)
- [clearTimeout](https://nodejs.org/api/timers.html#cleartimeouttimeout)

</details>
