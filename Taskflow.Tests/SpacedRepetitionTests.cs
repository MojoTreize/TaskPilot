using System;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class SpacedRepetitionTests
{
    private static readonly DateTime From = new(2026, 6, 18);

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 7)]
    [InlineData(4, 14)]
    [InlineData(5, 30)]
    public void NextReviewDate_ScalesWithConfidence(int confidence, int expectedDays)
        => Assert.Equal(From.AddDays(expectedDays), SpacedRepetition.NextReviewDate(confidence, From));

    [Fact]
    public void ApplyReview_SetsLastAndNextReview()
    {
        var item = new RevisionItem { ConfidenceLevel = 3 };

        SpacedRepetition.ApplyReview(item, From);

        Assert.Equal(From, item.LastReviewedAt);
        Assert.Equal(From.AddDays(7), item.NextReviewAt);
    }
}
