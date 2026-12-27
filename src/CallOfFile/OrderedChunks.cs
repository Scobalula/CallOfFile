// -----------------------------------------------
// Call of File - By Scobalula
// Refer to LICENSE.md for license information.
// -----------------------------------------------
namespace CallOfFile;

/// <summary>
/// Converts chunks of a file in parallel while keeping their results in order.
/// </summary>
internal static class OrderedChunks
{
    /// <summary>
    /// Converts the provided range.
    /// </summary>
    /// <typeparam name="T">The type of a converted chunk.</typeparam>
    /// <param name="position">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <param name="findChunkEnd">Finds the end of the chunk that starts at the provided position.</param>
    /// <param name="convert">Converts the chunk between the provided positions.</param>
    /// <param name="append">Consumes the converted chunks in order.</param>
    /// <returns>The end of the range, or the start of the first chunk that failed to convert.</returns>
    public static int Convert<T>(int position, int end, Func<int, int> findChunkEnd, Func<int, int, T> convert, Action<T> append)
    {
        var pending = new Queue<(int Start, Task<T> Task)>();

        while (true)
        {
            while (position < end && pending.Count < Environment.ProcessorCount * 2)
            {
                var chunkStart = position;
                var chunkEnd = findChunkEnd(chunkStart);

                pending.Enqueue((chunkStart, Task.Run(() => convert(chunkStart, chunkEnd))));
                position = chunkEnd;
            }

            if (!pending.TryDequeue(out var chunk))
                return end;

            T result;

            try
            {
                result = chunk.Task.GetAwaiter().GetResult();
            }
            catch
            {
                return chunk.Start;
            }

            append(result);
        }
    }
}
