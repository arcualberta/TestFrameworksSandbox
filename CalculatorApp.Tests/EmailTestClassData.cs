using System.Collections;
using System.Collections.Generic;

namespace CalculatorApp.Tests
{
    public class EmailTestClassData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { "valid@email.com", true };
            yield return new object[] { "hello.world@site.org", true };
            yield return new object[] { "invalidemail", false };
            yield return new object[] { "missing@domain", false };
            yield return new object[] { "", false };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
