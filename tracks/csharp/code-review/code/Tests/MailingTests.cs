// Task 06: each problem is shown on the original code and checked on the fixed one.
using Old = Shop.Mailing;
using New = Shop.Mailing.Fixed;

public class MailingTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);

    [Fact]
    public void Same_address_in_another_case()
    {
        var old = new Old.MailingList();
        var fix = new New.MailingList();
        old.Subscribe("ann@example.com", Today);
        fix.Subscribe("ann@example.com", Today);

        Assert.True(old.Subscribe("ANN@example.com", Today));
        Assert.False(fix.Subscribe("ANN@example.com", Today));
    }

    [Fact]
    public void Rejected_duplicate_stays_in_the_list()
    {
        var old = new Old.MailingList();
        var fix = new New.MailingList();

        old.Subscribe("ann@example.com", Today);
        Assert.False(old.Subscribe("ann@example.com", Today));
        Assert.Equal(2, old.Subscribers.Count);

        fix.Subscribe("ann@example.com", Today);
        fix.Subscribe("ann@example.com", Today);
        Assert.Single(fix.Subscribers);
    }

    [Fact]
    public void List_changed_from_outside()
    {
        var old = new Old.MailingList();
        old.Subscribers.Add(new Old.Subscriber("x@example.com", Today));
        Assert.Single(old.Subscribers);

        var fix = new New.MailingList();
        var view = (IList<New.Subscriber>)fix.Subscribers;
        Assert.Throws<NotSupportedException>(() => view.Add(new New.Subscriber("x@example.com", Today)));
    }

    [Fact]
    public void Search_for_a_missing_or_differently_written_address()
    {
        var old = new Old.MailingList();
        var fix = new New.MailingList();
        old.Subscribe("ann@example.com", Today);
        fix.Subscribe("ann@example.com", Today);

        Assert.Throws<InvalidOperationException>(() => old.Find("Ann@example.com"));
        Assert.NotNull(fix.Find("Ann@example.com"));
        Assert.Null(fix.Find("bob@example.com"));
    }

    [Fact]
    public void Subscribe_again_after_removal()
    {
        var old = new Old.MailingList();
        var fix = new New.MailingList();
        old.Subscribe("ann@example.com", Today.AddYears(-2));
        fix.Subscribe("ann@example.com", Today.AddYears(-2));

        Assert.Equal(1, old.RemoveInactive(Today.AddYears(-1)));
        Assert.Equal(1, fix.RemoveInactive(Today.AddYears(-1)));

        Assert.False(old.Subscribe("ann@example.com", Today));
        Assert.True(fix.Subscribe("ann@example.com", Today));
    }
}
