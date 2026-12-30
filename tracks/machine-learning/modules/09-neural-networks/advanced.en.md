---
title: "Neural networks: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Neural networks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Activations and outputs

| Task | Output | Loss |
|---|---|---|
| two classes | sigmoid | binary cross-entropy |
| many classes | softmax | cross-entropy |
| regression | no activation | MSE |

Hidden layers mostly use `ReLU` and relatives (`GELU`): the gradient does not vanish on the positive side.

## Optimizers

| Method | Idea |
|---|---|
| SGD | a step along a mini-batch gradient |
| momentum | accumulate direction |
| Adam | its own step scale per weight |
| AdamW | Adam with separate weight decay |

## Rate schedules

The rate is lowered during training, often with a warm-up at the start.

## Normalization

Batch normalization and layer normalization even out distributions inside the network and stabilise training.

## Transfer learning

Take a network trained on a large set and fine-tune the last layers: orders of magnitude less data are needed.

## Best practices

- First overfit one mini-batch — a check of the code.
- Watch the error curves on training and check.
- Fix the seed and report the spread.

## Common mistakes

- ❌ Dropout left on at prediction.
- ❌ A double softmax: in the network and in the loss.

## Related materials

- [Model evaluation](../05-model-evaluation/overview.en.md)

## Sources

- [PyTorch: torch.optim](https://docs.pytorch.org/docs/stable/optim.html)
- [PyTorch: CrossEntropyLoss](https://docs.pytorch.org/docs/stable/generated/torch.nn.CrossEntropyLoss.html)
