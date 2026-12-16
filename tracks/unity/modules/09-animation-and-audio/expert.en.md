---
title: "Animation and audio: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Animation and audio: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Cost

Invisible characters may also compute animation: the Culling Mode is configured. Many simple interface animations are cheaper in code or with a tween library.

## Root motion

Movement is taken from the animation itself; otherwise code moves the character and the clip is "in place".

## Audio import

Short effects are decompressed into memory, long music is streamed; format and compression are set per platform.

## Animation events

A clip can call a method on a frame, for example a footstep; renaming the method breaks it unnoticed by the compiler.

## Reference

| API | Purpose |
|---|---|
| `SetFloat`, `SetBool`, `SetTrigger` | parameters |
| `Play`, `CrossFade` | a transition from code |
| `PlayableDirector.Play()` | start a Timeline |
| `AudioSource.Play`, `PlayOneShot` | sound |
| `AudioMixer.SetFloat` | a mixer parameter |

## Gotchas

### Gotcha 1. A trigger is not reset

The transition fires later, unexpectedly.

### Gotcha 2. Strings instead of hashes

A typo goes unnoticed and there is extra work.

### Gotcha 3. A linear slider into the mixer

Changes are heard unevenly.

## Code review checklist

- [ ] Parameters through hashes
- [ ] Exit Time is off where responsiveness is needed
- [ ] No stuck triggers
- [ ] Culling is configured
- [ ] Volume is in dB
- [ ] Audio compression per platform

## Interview questions

**1. What is an Animator Controller?**

<details><summary>Answer</summary>

An animation state machine.

</details>

**2. `SetTrigger` against `SetBool`?**

<details><summary>Answer</summary>

A one-off signal against a state.

</details>

**3. What is a Blend Tree?**

<details><summary>Answer</summary>

Blending clips by parameters.

</details>

**4. Why layers and masks?**

<details><summary>Answer</summary>

To animate parts of the body independently.

</details>

**5. Trick: why is a hit late?**

<details><summary>Answer</summary>

Exit Time or a long transition.

</details>

**6. What is root motion?**

<details><summary>Answer</summary>

Movement from the animation.

</details>

**7. Why is volume in dB?**

<details><summary>Answer</summary>

Hearing is logarithmic.

</details>

**8. Why Timeline?**

<details><summary>Answer</summary>

Staging over time.

</details>

**9. `PlayOneShot` against `Play`?**

<details><summary>Answer</summary>

Overlapping against restarting the source's clip.

</details>

**10. How to load long music?**

<details><summary>Answer</summary>

By streaming.

</details>

## Cheat sheet

```text
Animator = state machine + parameters; StringToHash
Exit Time off for responsive transitions
dB = 20*log10(slider)
Timeline for staged sequences
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
