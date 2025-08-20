using System;
using CalculatorApp;

namespace CalculatorApp.Tests
{
    /// <summary>
    /// One shared DatabaseEmulator for all tests in a collection.
    /// </summary>
    public class DbFixture : IDisposable
    {
        public DatabaseEmulator Db { get; }

        public DbFixture()
        {
            Db = new DatabaseEmulator();
        }

        
        public void Reset()
        {
            Db.Clear();
            // Re-seed the baseline records available in every test
            Db.UpsertUser(new User { Email = "seed@example.com", Name = "Seed User" });
        }

        public void Dispose()
        {
            Db.Dispose();
        }
    }
}
