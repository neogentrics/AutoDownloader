using AutoDownloader.UI;

namespace AutoDownloader.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class DeveloperLoggerTests
    {
        [TestCleanup]
        public void ClearHistory() => DeveloperLogger.DrainAll();

        [TestMethod]
        public void Append_KeepsTheNewestLinesInOrderAndDeliversEveryEvent()
        {
            var received = new List<string>();
            DeveloperLogger.OnLogReceived += received.Add;
            try
            {
                for (var i = 0; i < DeveloperLogger.MaxBufferedLines + 3; i++)
                    DeveloperLogger.Append($"line {i}");
            }
            finally
            {
                DeveloperLogger.OnLogReceived -= received.Add;
            }

            Assert.AreEqual(DeveloperLogger.MaxBufferedLines + 3, received.Count);
            var buffered = DeveloperLogger.DrainAll();
            CollectionAssert.AreEqual(received.Skip(3).ToArray(), buffered);
            StringAssert.EndsWith(buffered[0], "] line 3");
            Assert.AreEqual(0, DeveloperLogger.DrainAll().Length);
        }

        [TestMethod]
        public void Append_ConcurrentWritersRespectTheLimit()
        {
            Parallel.For(0, DeveloperLogger.MaxBufferedLines * 4,
                i => DeveloperLogger.Append($"line {i}"));

            var buffered = DeveloperLogger.DrainAll();
            Assert.AreEqual(DeveloperLogger.MaxBufferedLines, buffered.Length);
            Assert.AreEqual(buffered.Length, buffered.Distinct().Count());
        }
    }
}
