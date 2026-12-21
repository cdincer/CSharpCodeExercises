using System;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner;

public class TwoPointersTests
{
    public static IEnumerable<object[]> Sum3TestsData
    {
        get
        {
            return new List<object[]>
                {
                //1
                new object[]
                {
                    new int[] {-1,0,1,2,-1,-4}
                    ,
                    new List<List<int>>()
                    {
                        //[],[]
                        new List<int>() {-1,-1,2},
                        new List<int>() {-1,0,1}
                    }
                },
                //2
                new object[]
                {
                    new int[] {0,1,1}
                    ,
                    new List<List<int>>()
                    {
                    }
                }
                };
        }
    }
    [Theory]
    [MemberData(nameof(Sum3TestsData))]
    public void Sum3Tests(int[] nums, List<List<int>> output)
    {
        TwoPointers twoPointersTestClass = new();
        IList<IList<int>> result = twoPointersTestClass.ThreeSumTemplate(nums);
        Assert.Equal(output, result);
    }
}

