---
title: "Convolutions and sequences: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 10-convolutions-and-sequences
part: 3
tags: [machine-learning, neural-networks, convolution, attention, transformer]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Convolutions and sequences: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Convolution parameters

| Parameter | Meaning |
|---|---|
| kernel size | the window |
| stride | how far to move |
| padding | a frame around |
| channels | number of filters |

Output size: `(n + 2p − k) / s + 1`, rounded down.

## The development of CNNs

LeNet → AlexNet → VGG → ResNet. ResNet's residual connections made very deep networks trainable.

## Recurrent networks

RNN, LSTM, GRU read a sequence step by step with a state. They parallelise poorly and struggle to keep distant links.

## The transformer block

Multi-head attention → residual connection and normalization → a feed-forward part → again connection and normalization. "Heads" look at different relations.

## Masks

In generation every word sees only previous ones (causal mask); padding zeros are masked too.

## Best practices

- Picture augmentation.
- Fine-tune with a small rate.

## Common mistakes

- ❌ A forgotten mask — peeking at the future.
- ❌ Mixing up the "channels, height, width" axis order.

## Related materials

- [LLM](../../../llm/overview.en.md)

## Sources

- [Deep Residual Learning](https://arxiv.org/abs/1512.03385)
- [PyTorch: LSTM](https://docs.pytorch.org/docs/stable/generated/torch.nn.LSTM.html)
