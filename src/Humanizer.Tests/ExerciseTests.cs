using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Humanizer;

using Xunit;


namespace Humanizer.Tests
{
    public class ExerciseTests
    {
        [Fact]
        public void TestName()
        {
            var result = "@@".Titleize(); 
            Assert.Equal("@@", result);
        }
    }
}
