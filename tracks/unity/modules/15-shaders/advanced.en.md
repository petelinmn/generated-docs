---
title: "Shaders: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Shaders: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## HLSL

```hlsl
struct Varyings { float4 positionHCS : SV_POSITION; float2 uv : TEXCOORD0; };

half4 frag(Varyings input) : SV_Target
{
    half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
    return color * _BaseColor;
}
```

In Unity HLSL is wrapped in **ShaderLab** (`Shader`, `SubShader`, `Pass`) and the pipeline libraries are included.

> ⚠️ Verify: the fragment was not compiled; library and macro names depend on the pipeline and version.

## Lighting

Diffuse light is proportional to the cosine of the angle between the normal and the light direction, which is what the model does.

## Cost

A fragment shader runs millions of times: an extra texture sample is noticeable, especially on mobile.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
