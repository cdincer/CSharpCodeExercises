using Microsoft.VisualStudio.TestPlatform.Utilities;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner
{
    public class DpTwoNeetTests
    {
        [Theory]
        [InlineData("aa","a",false)]
        [InlineData("aa", "a*", true)]
        [InlineData("ab", ".*", true)]
        [InlineData("aaa", "ab*ac*a", true)]
        [InlineData("mississippi","mis*is*p*.",false)]
        [InlineData("a" ,".*", true)]
        [InlineData("ab" ,".*c", false)]

        public void IsMatchTests(string itemString,string pattern,bool output)
        {
            DpTwoNeet isMatchClass = new();
            bool result = isMatchClass.IsMatchTemplate(itemString, pattern);
            Assert.Equal(result, output);
        }

        [Theory]
        [InlineData(new int[] { 3, 1, 5, 8 }, 167)]
        [InlineData(new int[] { 1,5}, 10)]
        public void MaxCoinsTests(int[] nums,int output)
        {
            DpTwoNeet isMatchClass = new();
            int result = isMatchClass.MaxCoinsTemplate(nums);
            Assert.Equal(result,output);
        }

        [Theory]
        [InlineData("rabbbit", "rabbit", 3)]
        [InlineData("babgbag", "bag", 5)]
        public void NumDistinctTests(string s, string t,int output)
        {
            DpTwoNeet isMatchClass = new();
            int result = isMatchClass.NumDistinctTemplate(s,t);
            Assert.Equal(output,result);
        }

    }
}