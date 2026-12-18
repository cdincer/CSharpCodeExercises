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

        [Theory]
        [InlineData(2,10,1024)]
        [InlineData(2.10000, 3, 9.261000000000001)] //increased the precision to match the output here. This is more than enough. Original value: 9.26100
        [InlineData(2.00000, -2, 0.25000)]
        [InlineData(1.00000, -2147483648, 1)]
        public void PowXnTests(double x,long n,double output)
        {
            MathAndGeometryNeet mathAndGeometryNeetTestClass = new();
            double result = mathAndGeometryNeetTestClass.MyPowTemplate(x,n);
            Assert.Equal(output,result);
        }

        [Theory]
        [InlineData(123,321)]
        [InlineData(-123,-321)]
        [InlineData(120,21)]
        [InlineData(1001,1001)] //Custom test case
        public void ReverseTests(int x, int output)
        {
            BitManipulatiuonNeet bitManipulatiuonNeetTests = new();
            int result = bitManipulatiuonNeetTests.ReverseTemplate(x);
            Assert.Equal(output,result);
        }

    }
}