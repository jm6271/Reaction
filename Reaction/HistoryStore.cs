using System.IO;
using System.Text.Json;

namespace Reaction
{
    internal sealed class HistoryStore(string directory)
    {
        private readonly string _historyPath = Path.Combine(directory, "history.json");
        private readonly string _lockPath = Path.Combine(directory, "history.lock");

        public IReadOnlyList<TestResult> Read()
        {
            using var historyLock = AcquireLock();
            return ReadHistory();
        }

        public IReadOnlyList<TestResult> Save(TestResult result)
        {
            using var historyLock = AcquireLock();
            var history = ReadHistory();
            if (history.Any(entry => entry.Id == result.Id))
            {
                return history;
            }

            history.Add(result);
            var temporaryPath = Path.Combine(directory, $"history-{Guid.NewGuid():N}.tmp");
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write))
                {
                    JsonSerializer.Serialize(stream, history);
                    stream.Flush(flushToDisk: true);
                }

                File.Move(temporaryPath, _historyPath, overwrite: true);
            }
            finally
            {
                File.Delete(temporaryPath);
            }

            return history;
        }

        private List<TestResult> ReadHistory()
        {
            try
            {
                using var stream = File.OpenRead(_historyPath);
                var history = JsonSerializer.Deserialize<List<TestResult>>(stream);
                if (history is null || history.Any(entry =>
                    entry is null || entry.Id == Guid.Empty || entry.CompletedAtUtc == default ||
                    entry.CompletedAtUtc.Offset != TimeSpan.Zero ||
                    !double.IsFinite(entry.MedianMilliseconds) || entry.MedianMilliseconds < 0 ||
                    entry.MedianMilliseconds > TimeSpan.MaxValue.TotalMilliseconds))
                {
                    throw new JsonException("History contains an invalid result.");
                }

                return history;
            }
            catch (FileNotFoundException)
            {
                return [];
            }
        }

        private FileStream AcquireLock()
        {
            Directory.CreateDirectory(directory);
            for (var attempt = 0; ; attempt++)
            {
                try
                {
                    return new FileStream(_lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                }
                catch (IOException ex) when (attempt < 10 && (ex.HResult & 0xFFFF) is 32 or 33)
                {
                    Thread.Sleep(50);
                }
            }
        }
    }
}
