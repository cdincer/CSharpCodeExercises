using Neetcode150;

namespace CSharpCodeExercises.TestRunner
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("aa","a",false)]
        public void Test1(string itemString,string pattern,bool output)
        {
            DpTwoNeet isMatchClass = new();
            bool result = isMatchClass.IsMatch(itemString, pattern);
            Assert.Equal(result, output);
        }

        [Fact]
        public void Test2()
        {
            Assert.Equal(false,true);
        }
    }
}