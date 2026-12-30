using System;
using System.Collections.Generic;

namespace AutoDownloader.UI
{
    internal static class DeveloperLogger
    {
        internal const int MaxBufferedLines = 2_048;
        private static readonly Queue<string> _queue = new Queue<string>(MaxBufferedLines);
        public static event Action<string>? OnLogReceived;

        public static void Append(string line)
        {
            try
            {
                var timestamped = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {line}";
                lock (_queue)
                {
                    if (_queue.Count == MaxBufferedLines)
                        _queue.Dequeue();
                    _queue.Enqueue(timestamped);
                }

                // The UI and session log still receive every line, outside the queue lock.
                OnLogReceived?.Invoke(timestamped);
            }
            catch { }
        }

        public static string[] DrainAll()
        {
            lock (_queue)
            {
                var lines = _queue.ToArray();
                _queue.Clear();
                return lines;
            }
        }
    }
}
