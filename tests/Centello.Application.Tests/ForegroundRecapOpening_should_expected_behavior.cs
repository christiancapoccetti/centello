using Centello.App;

namespace Centello.Application.Tests;

public sealed class ForegroundRecapOpening_should_expected_behavior
{
    [Fact]
    public void Should_check_once_when_the_app_stays_open()
    {
        var opening = new ForegroundRecapOpening();
        Assert.False(opening.TryTake());

        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());
        Assert.False(opening.TryTake());

        opening.Pause();
        opening.Resume(hasWaitingEntry: false);
        Assert.False(opening.TryTake());

        opening.Pause();
        opening.Stop();
        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Should_keep_the_same_opening_when_returning_from_permission_even_after_a_stop(bool requestReturnsBeforeResume)
    {
        var opening = new ForegroundRecapOpening();
        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());

        opening.IsRequestingNotifications = true;
        opening.Pause();
        opening.Stop();
        if (requestReturnsBeforeResume)
            opening.IsRequestingNotifications = false;

        opening.Resume(hasWaitingEntry: false);
        Assert.False(opening.TryTake());
        opening.IsRequestingNotifications = false;
        Assert.False(opening.TryTake());

        opening.Pause();
        opening.Stop();
        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Should_give_the_entry_priority_even_if_navigation_already_took_it(bool hasWaitingEntry)
    {
        var opening = new ForegroundRecapOpening();
        if (!hasWaitingEntry)
            opening.ReceiveExternalEntry();
        opening.Resume(hasWaitingEntry);
        Assert.False(opening.TryTake());

        opening.Pause();
        opening.Stop();
        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());
    }

    [Fact]
    public void Should_give_an_entry_received_while_resumed_priority_without_skipping_the_next_opening()
    {
        var opening = new ForegroundRecapOpening();
        opening.Resume(hasWaitingEntry: false);
        opening.ReceiveExternalEntry();
        Assert.False(opening.TryTake());

        opening.Pause();
        opening.Stop();
        opening.Resume(hasWaitingEntry: false);
        Assert.True(opening.TryTake());
    }
}
