using AwesomeAssertions;
using FractalPainting.Abstractions;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class FixedBoringWordProviderTests
{
    private readonly FixedBoringWordProvider filter = new();

    [Test]
    public void IsAllowed_RejectsAllBuiltInGroupsByDefault()
    {
        string[] words = ["на", "и", "она", "не", "был", "здесь"];

        words.Where(filter.IsAllowed).Should().BeEmpty();
    }

    [Test]
    public void IsAllowed_KeepsConjunctionsAndPronounsWhenOtherGroupsAreExcluded()
    {
        var selectedFilter = new FixedBoringWordProvider(
            [PartOfSpeech.Preposition, PartOfSpeech.Particle, PartOfSpeech.Verb, PartOfSpeech.Adverb]);
        string[] words = ["на", "и", "она", "не", "был", "здесь", "кот"];

        words.Where(selectedFilter.IsAllowed).Should().Equal("и", "она", "кот");
    }

    [TestCase(PartOfSpeech.Preposition, "на")]
    [TestCase(PartOfSpeech.Conjunction, "и")]
    [TestCase(PartOfSpeech.Pronoun, "она")]
    [TestCase(PartOfSpeech.Particle, "не")]
    [TestCase(PartOfSpeech.Verb, "был")]
    [TestCase(PartOfSpeech.Adverb, "здесь")]
    public void IsAllowed_ExcludesOnlySelectedGroup(PartOfSpeech group, string excludedWord)
    {
        var selectedFilter = new FixedBoringWordProvider([group]);
        string[] words = ["на", "и", "она", "не", "был", "здесь"];

        words.Where(selectedFilter.IsAllowed).Should().Equal(words.Except([excludedWord]));
    }

    [Test]
    public void IsAllowed_IgnoresCaseAndSurroundingWhitespace()
    {
        filter.IsAllowed("  ДлЯ ").Should().BeFalse();
    }

    [Test]
    public void IsAllowed_AcceptsWordContainingAPreposition()
    {
        filter.IsAllowed("подсолнух").Should().BeTrue();
    }
}
