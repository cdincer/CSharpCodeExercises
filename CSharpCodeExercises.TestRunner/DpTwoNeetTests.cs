using Microsoft.VisualStudio.TestPlatform.Utilities;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner
{
    public class DpTwoNeetTests
    {
        [Theory]
        [InlineData("aa", "a", false)]
        [InlineData("aa", "a*", true)]
        [InlineData("ab", ".*", true)]
        [InlineData("aaa", "ab*ac*a", true)]
        [InlineData("mississippi", "mis*is*p*.", false)]
        [InlineData("a", ".*", true)]
        [InlineData("ab", ".*c", false)]

        public void IsMatchTests(string itemString, string pattern, bool output)
        {
            DpTwoNeet dpTwoTestClass = new();
            bool result = dpTwoTestClass.IsMatchTemplate(itemString, pattern);
            Assert.Equal(result, output);
        }

        [Theory]
        [InlineData(new int[] { 3, 1, 5, 8 }, 167)]
        [InlineData(new int[] { 1, 5 }, 10)]
        public void MaxCoinsTests(int[] nums, int output)
        {
            DpTwoNeet dpTwoTestClass = new();
            int result = dpTwoTestClass.MaxCoinsTemplate(nums);
            Assert.Equal(output, result);
        }

        [Theory]
        [InlineData("rabbbit", "rabbit", 3)]
        [InlineData("babgbag", "bag", 5)]
        public void NumDistinctTests(string s, string t, int output)
        {
            DpTwoNeet dpTwoTestClass = new();
            int result = dpTwoTestClass.NumDistinctTemplate(s, t);
            Assert.Equal(output, result);
        }

        [Theory]
        [InlineData("horse", "ros", 3)]
        [InlineData("intention", "execution", 5)]
        [InlineData("spartan", "part", 3)]
        public void MinDistanceTests(string word1, string word2, int output)
        {

            DpTwoNeet dpTwoTestClass = new();
            int result = dpTwoTestClass.MinDistanceTemplate(word1, word2);
            Assert.Equal(output, result);

        }

        public static IEnumerable<object[]> LongestIncreasingPathTestsData
        {
            get
            {
                return new List<object[]>
                {
                //1
                new object[]
                {
                    new int[][]
                    {
                        new int[] { 9, 9, 4 },
                        new int[] { 6, 6, 8 },
                        new int[] { 2, 1, 1 }
                    },
                    4
                },
                //2
                new object[]
                {
                   new int[][]
                    {
                        new int[] {3,4,5},
                        new int[] {3,2,6},
                        new int[] {2,2,1}
                    },
                    4
                },
                //3
                new object[]
                {
                     new int[][]
                    {
                        new int[] {1}
                    },
                    1
                }
                };
            }
        }

        [Theory]
        [MemberData(nameof(LongestIncreasingPathTestsData))]
        public void LongestIncreasingPathTests(int[][] matrix, int output)
        {

            DpTwoNeet dpTwoTestClass = new();
            int result = dpTwoTestClass.LongestIncreasingPathTemplate(matrix);
            Assert.Equal(output, result);
        }

        //There are extra test cases on the question
        //but without verified outputs from leetcode
        //those need to be added here.
        [Theory]
        [InlineData("aabcc", "dbbca", "aadbbcbcac", true)]
        [InlineData("aabcc", "dbbca", "aadbbbaccc", false)]
        [InlineData("", "", "", true)]
        public void IsInterleaveTests(string s1, string s2, string s3, bool output)
        {

            DpTwoNeet dpTwoTestClass = new();
            bool result = dpTwoTestClass.IsInterleaveTemplate(s1, s2, s3);
            Assert.Equal(output, result);

        }
    }
}