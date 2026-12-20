using System.Collections;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace CompareByteArraysInCsharp;

public partial class CompareByteArrays
{
    public bool CompareUsingSequenceEqual(byte[] firstArray, byte[] secondArray)
    {
        return firstArray.SequenceEqual(secondArray);
    }

    public bool CompareUsingExcept(byte[] firstArray, byte[] secondArray)
    {
        var onlyFirst = firstArray.Except(secondArray);
        var onlySecond = secondArray.Except(firstArray);

        return !onlyFirst.Any() && !onlySecond.Any();
    }

    public bool CompareUsingForLoop(byte[] firstArray, byte[] secondArray)
    {
        if (firstArray.Length != secondArray.Length)
        {
            return false;
        }

        for (int i = 0; i < firstArray.Length; i++)
        {
            if (firstArray[i] != secondArray[i])
            {
                return false;
            }
        }

        return true;
    }

    public unsafe bool CompareUsingBinaryEquality(byte[] firstArray, byte[] secondArray)
    {
        if (firstArray == null || secondArray == null || firstArray.Length != secondArray.Length)
            return false;

        var arrayLength = firstArray.Length;
        var vectorSize = Vector<byte>.Count;

        fixed (byte* pbtr1 = firstArray, pbtr2 = secondArray)
        {
            var i = 0;

            for (; i <= arrayLength - vectorSize; i += vectorSize)
            {
                if (!VectorEquality(pbtr1 + i, pbtr2 + i))
                    return false;
            }

            for (; i < arrayLength; i++)
            {
                if (pbtr1[i] != pbtr2[i])
                    return false;
            }
        }

        return true;
    }

    private unsafe bool VectorEquality(byte* firstPointer, byte* secondPointer)
    {
        var firstVector = *(Vector<byte>*)firstPointer;
        var secondVector = *(Vector<byte>*)secondPointer;

        return Vector.EqualsAll(firstVector, secondVector);
    }

    public bool CompareUsingIStructuralEquatable(byte[] firstArray, byte[] secondArray)
    {
        if (firstArray == null || secondArray == null || firstArray.Length != secondArray.Length)
            return false;

        return StructuralComparisons.StructuralEqualityComparer.Equals(firstArray, secondArray);
    }

    [LibraryImport("msvcrt", EntryPoint = "memcmp")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial int MemcmpWindows(byte[] firstArray, byte[] secondArray, nuint size);

    [LibraryImport("libc.so.6", EntryPoint = "memcmp")]
    private static partial int MemcmpLinux(byte[] firstArray, byte[] secondArray, nuint size);

    public bool CompareUsingPInvoke(byte[] firstArray, byte[] secondArray)
    {
        if (firstArray == null || secondArray == null || firstArray.Length != secondArray.Length)
        {
            return false;
        }

        var size = (nuint)firstArray.Length;

        return OperatingSystem.IsWindows()
            ? MemcmpWindows(firstArray, secondArray, size) == 0
            : MemcmpLinux(firstArray, secondArray, size) == 0;
    }

    public bool CompareUsingFixedTimeEquals(byte[] firstArray, byte[] secondArray)
    {
        return CryptographicOperations.FixedTimeEquals(firstArray, secondArray);
    }

    public (byte[] array1, byte[] array2, byte[] array3) GenerateTestArrays()
    {
        var rand = new Random(42);
        var array1 = new byte[Vector<byte>.Count * 2 + 3];
        rand.NextBytes(array1);
        var array2 = (byte[])array1.Clone();
        array2[array2.Length / 2] ^= 0xFF;
        var array3 = (byte[])array1.Clone();
        array3[^1] ^= 0xFF;

        return (array1, array2, array3);
    }
}