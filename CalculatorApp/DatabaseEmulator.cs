using System;
using System.Collections.Concurrent;
using System.Threading;

namespace CalculatorApp
{
    
    public class DatabaseEmulator : IDisposable
    {
        private readonly ConcurrentDictionary<string, User> _users =
            new ConcurrentDictionary<string, User>(StringComparer.OrdinalIgnoreCase);

        public string InstanceId { get; } = Guid.NewGuid().ToString();
        public DateTime StartedAtUtc { get; } = DateTime.UtcNow;

        public DatabaseEmulator()
        {
            // Simulate "heavy" initialization (connections, auth handshakes, warm caches)
            Thread.Sleep(800);

            // Seed some data once
            _users.TryAdd("seed@example.com", new User { Email = "seed@example.com", Name = "Seed User" });
        }

        public int Count => _users.Count;

        public bool UpsertUser(User user)
        {
            // Adds or overwrites by Email
            _users[user.Email] = user;
            return true;
        }

        public bool TryGetUser(string email, out User? user)
        {
            var ok = _users.TryGetValue(email, out var found);
            user = found;
            return ok;
        }

        public bool DeleteUser(string email)
        {
            return _users.TryRemove(email, out _);
        }

        public void Clear()
        {
            _users.Clear();
        }

        public void Dispose()
        {
            // Simulate expensive teardown (closing connections, flushing buffers)
            Thread.Sleep(200);
        }
    }
}
