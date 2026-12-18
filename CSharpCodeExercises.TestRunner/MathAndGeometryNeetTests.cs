using Microsoft.VisualStudio.TestPlatform.Utilities;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner
{
    public class MathAndGeometryNeetTests
    {
        [Theory]
        public void DetectSquaresTests()
        {
            MathAndGeometryNeet.DetectSquaresTemplate squareDetector= new();
        }

        [Theory]
        [InlineData("2", "3", "6")]
        [InlineData("12", "3", "36")]
        [InlineData("12", "11", "132")]
        [InlineData("123", "456", "56088")]
        public void MultiplyStringsTests(string num1,string num2,string output)
        {
            MathAndGeometryNeet mathAndGeometryNeetTestClass = new();
            string result = mathAndGeometryNeetTestClass.MultiplyTemplate(num1,num2);
            Assert.Equal(output,result);
        }

        public static IEnumerable<object[]> SpiralOrderTestsData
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
                        new int[] { 1, 2, 3 },
                        new int[] { 4, 5, 6 },
                        new int[] { 7, 8, 9 }
                    },
                    new List<int>()
                    {
                        1,2,3,6,9,8,7,4,5
                    }
                },
                //2
                new object[]
                {
                    new int[][]
                    {
                        new int[] { 1, 2, 3, 4},
                        new int[] { 5, 6, 7, 8 },
                        new int[] { 9, 10, 11, 12 }
                    },
                    new List<int>()
                    {
                        1,2,3,4,8,12,11,10,9,5,6,7
                    }
                }
                };
            }
        }

        [Theory]
        [MemberData(nameof(SpiralOrderTestsData))]
        public void SpiralOrderTests(int[][] matrix,List<int> output)
        {
            MathAndGeometryNeet mathAndGeometryNeetTestClass = new();
            IList<int> result = mathAndGeometryNeetTestClass.SpiralOrderTemplate(matrix);
            Assert.Equal(output,result);
        }


// Example 2:
//         Input: x = , n = 3
//         Output: 

//         Example 3:
//         Input: x = 2.00000, n = -2
//         Output: 0.25000
//         Explanation: 2-2 = 1/22 = 1/4 = 0.25

        [Theory]
        [InlineData(2,10,1024)]
        [InlineData(2.10000, 3, 9.26100)]
        [InlineData(2.00000, -2, 0.25000)]
        public void PowXnTests(double x,long n,double output)
        {
            MathAndGeometryNeet mathAndGeometryNeetTestClass = new();
            double result = mathAndGeometryNeetTestClass.MyPowTemplate(x,n);
            Assert.Equal(output,result);
        }

    }
}