// Example: SIMD with Vector<T> and TensorPrimitives.
// Module: csharp/02b-numeric-types-and-math (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Simd"
using System.Numerics;
using System.Numerics.Tensors;

namespace Examples;

public static class Simd
{
    #region vector
    public static int SumVector(ReadOnlySpan<int> values)
    {
        var accumulator = Vector<int>.Zero;
        var i = 0;
        for (; i <= values.Length - Vector<int>.Count; i += Vector<int>.Count)
            accumulator += new Vector<int>(values[i..]);

        var sum = Vector.Sum(accumulator);
        for (; i < values.Length; i++) sum += values[i];     // the tail
        return sum;
    }
    #endregion

    #region tensor
    public static (float[] Sum, float Total, float Dot, float Max) Tensor()
    {
        float[] a = [1, 2, 3], b = [4, 5, 6], destination = new float[3];
        TensorPrimitives.Add(a, b, destination);
        return (destination, TensorPrimitives.Sum<float>(a), TensorPrimitives.Dot<float>(a, b), TensorPrimitives.Max<float>(a));
    }
    #endregion
}
