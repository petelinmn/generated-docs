---
title: "Neural networks: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 09-neural-networks
part: 2
tags: [machine-learning, neural-networks, backpropagation, optimizer, regularization]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Neural networks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Vanishing and exploding gradients

The gradient of deep layers is a product of many factors; it may go to zero or grow. `ReLU`, proper initialization, residual connections, normalization and gradient clipping help.

## Initialization

The scale of initial weights is matched to the number of inputs: Xavier for `tanh`, He for `ReLU`. Zero weights would make all neurons of a layer identical.

## Automatic differentiation

Frameworks build a graph of operations and walk it backwards (reverse mode): the gradient by all weights costs about a few forward passes.

## Universal approximation

A network with one wide enough layer approximates any continuous function on a compact set, but the theorem does not say how to find the weights or how much data is needed.

## Gotchas

- `train()` and `eval()` modes in PyTorch change dropout and batch norm.
- Gradients in PyTorch accumulate and must be zeroed.
- A `ReLU` neuron may "die" and always output 0.
- Reproducibility on a GPU is incomplete without special settings.
- Probabilities of large networks are often overconfident.

## Trade-offs

Quality on unstructured data against the cost of training, explainability and operation.

## Code review

Bad:

```python
for x, y in loader:
    loss = loss_fn(torch.softmax(model(x), dim=1), y)   # loss_fn = CrossEntropyLoss
    loss.backward()
    optimizer.step()
```

Comments: a double softmax; no `optimizer.zero_grad()`.

> ⚠️ Check: the PyTorch fragments were not run.

Better: pass logits to `CrossEntropyLoss` and zero gradients before `backward()`.

## Code review checklist

- Are inputs scaled?
- Do output and loss match?
- Are training and evaluation modes switched?
- Are there a baseline and curves?

## Interview questions

**1. Why a non-linearity?**

<details><summary>Answer</summary>

Otherwise the network equals a linear model.

</details>

**2. What is backpropagation?**

<details><summary>Answer</summary>

The chain rule from output to input.

</details>

**3. Why not initialize with zeros?**

<details><summary>Answer</summary>

Neurons stay identical.

</details>

**4. ReLU versus sigmoid?**

<details><summary>Answer</summary>

Less vanishing, cheaper.

</details>

**5. What does dropout do?**

<details><summary>Answer</summary>

Switches neurons off at random in training.

</details>

**6. What are an epoch and a mini-batch?**

<details><summary>Answer</summary>

A pass over the data and a portion for one step.

</details>

**7. How to fight vanishing?**

<details><summary>Answer</summary>

ReLU, residual connections, normalization.

</details>

**8. What does Adam give?**

<details><summary>Answer</summary>

An adaptive step per weight.

</details>

**9. What is transfer learning?**

<details><summary>Answer</summary>

Fine-tuning a ready model.

</details>

**10. How to check that training code works?**

<details><summary>Answer</summary>

Overfit a small batch.

</details>

**11. Is deeper always better?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- Scale → baseline → a small network → early stopping.

## Related materials

- [The math minimum](../02-math-minimum/overview.en.md)

## Sources

- [PyTorch: Autograd mechanics](https://docs.pytorch.org/docs/stable/notes/autograd.html)
- [PyTorch: Reproducibility](https://docs.pytorch.org/docs/stable/notes/randomness.html)
