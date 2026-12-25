using System;
using Neetcode150;

namespace CSharpCodeExercises.TestRunner;

public class AdvancedGraphsNeetTests
{
    public static IEnumerable<object[]> SwimInRisingWaterTestsData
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
                      new int [] {0,1,2,3,4},
                      new int [] {24,23,22,21,5},
                      new int [] {12,13,14,15,16},
                      new int [] {11,17,18,19,20},
                      new int [] {10,9,8,7,6}
                    },
                    16

                }
                };
        }
    }

    [Theory]
    [MemberData(nameof(SwimInRisingWaterTestsData))]
    public void Sum3Tests(int[][] grid,int output)
    {
        AdvancedGraphsNeet advancedGraphNeetTestClass = new();
        int result = advancedGraphNeetTestClass.SwimInWaterTemplate(grid);
        Assert.Equal(output, result);
     }


    [Theory]
    [InlineData(new string[] {"z","o"},"zo")]
    [InlineData(new string[] {"hrn","hrf","er","enn","rfnn"},"hernf")]
    [InlineData(new string[] {"wrt","wrf","er","ett","rftt","te"},"wertf")]
    [InlineData(new string[] {"abc","bcd","cde"},"edabc")]
    [InlineData(new string[] {"wrtkj","wrt"},"")]
    [InlineData(new string[] {"abcdefgh","bdefghij","cghij","dfghij","efghij","fghij","ghij","hij","ij","j","abcdefghi","bdefghijk","cghijk","dfghijk","efghijk","fghijk","ghijk","hijk","ijk","jk","k"},"")]
    //Foreign/Alien Dictionary 
    public void AlienDictionaryTests(string[] words,string output)
    {
        AdvancedGraphsNeet advancedGraphNeetTestClass = new();
        string result = advancedGraphNeetTestClass.ForeignDictionaryTemplate(words);
        Assert.Equal(output, result);
    }
}