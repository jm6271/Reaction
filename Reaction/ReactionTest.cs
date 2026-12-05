namespace Reaction
{
    internal sealed class ReactionTest
    {
        public const int RequiredAttempts = 5;

        private readonly double[] _attempts = new double[RequiredAttempts];

        public int Count { get; private set; }

        public TestResult? Record(double milliseconds)
        {
            _attempts[Count++] = milliseconds;
            if (Count < RequiredAttempts)
            {
                return null;
            }

            Array.Sort(_attempts);
            return new TestResult(Guid.NewGuid(), DateTimeOffset.UtcNow, _attempts[RequiredAttempts / 2]);
        }
    }

    internal sealed record TestResult(Guid Id, DateTimeOffset CompletedAtUtc, double MedianMilliseconds);
}
