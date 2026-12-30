using Examples;
using Solutions;

namespace Tests;

public class PInvokeTests
{
    [Fact]
    public void Strlen_counts_utf8_bytes_not_chars()
    {
        Assert.Equal((nuint)3, CString.ByteLength("tea"));
        Assert.Equal((nuint)6, CString.ByteLength("чай"));
    }

    [Fact]
    public void Abs_is_called() => Assert.Equal(5, CString.Abs(-5));
}

public class PointersTests
{
    [Fact]
    public void Pointer_and_span_sums_agree()
    {
        int[] values = [1, 2, 3, int.MaxValue];
        Assert.Equal(Sums.WithSpan(values), Sums.WithPointers(values));
    }

    [Fact]
    public void Empty_array_is_fine() => Assert.Equal(0, Sums.WithPointers([]));

    [Fact]
    public void Bytes_are_reinterpreted_and_the_tail_is_ignored() =>
        Assert.Equal(1, Sums.OfBytes(BitConverter.IsLittleEndian ? [1, 0, 0, 0, 9] : [0, 0, 0, 1, 9]));

    [Fact]
    public void Field_order_changes_the_size() => Assert.Equal((12, 8), Layout.Sizes());
}

public class CallbacksTests
{
    [Fact]
    public void Native_qsort_calls_managed_comparer()
    {
        int[] values = [5, -1, 3, 0];
        NativeSort.Sort(values);
        Assert.Equal([-1, 0, 3, 5], values);
    }
}

public class NativeMemoryTests
{
    [Fact]
    public void Buffer_is_zeroed_and_writable()
    {
        using var buffer = new NativeBuffer(4);
        Assert.Equal(0, buffer.AsSpan()[3]);
        buffer.AsSpan()[0] = 7;
        Assert.Equal(7, buffer.AsSpan()[0]);
    }

    [Fact]
    public void Use_after_dispose_throws()
    {
        var buffer = new NativeBuffer(1);
        buffer.Dispose();
        Assert.Throws<ObjectDisposedException>(() => buffer.AsSpan().Clear());
    }
}

public class SolutionsTests
{
    [Fact]
    public void Hex_formats_bytes() => Assert.Equal("00ff10", Hex.Format([0, 255, 16]));

    [Fact]
    public void Header_is_read_from_bytes()
    {
        byte[] data = [2, 0, 10, 0, 0, 0];
        var header = Records.Read(data);
        Assert.Equal((2, 10), (header.Version, header.Length));
    }

    [Fact]
    public unsafe void Pointers_swap_values()
    {
        int a = 1, b = 2;
        Swapper.Swap(&a, &b);
        Assert.Equal((2, 1), (a, b));
    }
}
