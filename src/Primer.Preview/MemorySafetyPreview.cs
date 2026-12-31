namespace Primer.Preview;

/// <summary>
/// C# 15 memory-safety preview. Isolated from the main solution so preview
/// language rules cannot break the default CI build.
/// Pointer declaration no longer requires an unsafe context; dereference still does.
/// </summary>
public static class MemorySafetyPreview
{
    public static int ReadPinnedValue()
    {
        var number = 42;
        unsafe
        {
            int* pointer = &number;
            return *pointer;
        }
    }

    public static int ReadFirstElement()
    {
        int[] numbers = [10, 20, 30];
        unsafe
        {
            fixed (int* first = numbers)
            {
                return *first;
            }
        }
    }
}
