using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner
{
    public class BinarySearchNeetTests
    {
        [Theory]
        [InlineData(new int[] {3,4,5,6,1,2 }, 1)]
        [InlineData(new int[] { 4,5,0,1,2,3}, 0)]
        [InlineData(new int[] { 4,5,6,7},4)]
        public void FindMinTests(int[] nums, int output)
        {
            BinarySearchNeet binarySearchNeetTests = new();
            int result = binarySearchNeetTests.FindMinTemplate(nums);
            Assert.Equal(output, result);
        }
    }
}