using ConsoleApp1.Classes.Items;
using NUnit.Framework;

namespace TestProject1;

[TestFixture]
public class WordDictionaryTests
{
    private WordDictionary _dictionary;

    [SetUp]
    public void Setup()
    {
        _dictionary = new WordDictionary();
    }

    [Test]
    public void AddWord_AndSearchExistingWord_ReturnsTrue()
    {
        _dictionary.AddWord("hello");
        
        var result = _dictionary.Search("hello");
        
        Assert.That(result, Is.True);
    }

    [Test]
    public void AddWord_AndSearchNonExistingWord_ReturnsFalse()
    {
        _dictionary.AddWord("hello");
        
        var result = _dictionary.Search("world");
        
        Assert.That(result, Is.False);
    }

    [Test]
    public void Search_EmptyDictionary_ReturnsFalse()
    {
        var result = _dictionary.Search("test");
        
        Assert.That(result, Is.False);
    }

    [Test]
    public void AddWord_MultipleWords_SearchEachReturnsTrue()
    {
        _dictionary.AddWord("apple");
        _dictionary.AddWord("banana");
        _dictionary.AddWord("cherry");
        
        Assert.That(_dictionary.Search("apple"), Is.True);
        Assert.That(_dictionary.Search("banana"), Is.True);
        Assert.That(_dictionary.Search("cherry"), Is.True);
    }

    [Test]
    public void Search_WithDot_WildcardMatchesAnyLetter()
    {
        _dictionary.AddWord("cat");
        _dictionary.AddWord("bat");
        _dictionary.AddWord("hat");
        
        Assert.That(_dictionary.Search(".at"), Is.True);
        Assert.That(_dictionary.Search("c.t"), Is.True);
        Assert.That(_dictionary.Search("..t"), Is.True);
        Assert.That(_dictionary.Search("..."), Is.True);
    }

    [Test]
    public void Search_WithDot_NoMatchingWord_ReturnsFalse()
    {
        _dictionary.AddWord("cat");
        
        Assert.That(_dictionary.Search(".og"), Is.False);
        Assert.That(_dictionary.Search("do."), Is.False);
    }

    [Test]
    public void Search_WithMultipleDots_MatchesCorrectLength()
    {
        _dictionary.AddWord("test");
        _dictionary.AddWord("testing");
        
        Assert.That(_dictionary.Search("...."), Is.True);
        Assert.That(_dictionary.Search("......."), Is.True);
        Assert.That(_dictionary.Search("..."), Is.False);
    }

    [Test]
    public void AddWord_PrefixWords_BothSearchable()
    {
        _dictionary.AddWord("test");
        _dictionary.AddWord("testing");
        
        Assert.That(_dictionary.Search("test"), Is.True);
        Assert.That(_dictionary.Search("testing"), Is.True);
    }

    [Test]
    public void Search_DotAtEnd_MatchesAnyEnding()
    {
        _dictionary.AddWord("hello");
        _dictionary.AddWord("help");
        
        Assert.That(_dictionary.Search("hell."), Is.True);
    }

    [Test]
    public void Search_DotAtBeginning_MatchesAnyStart()
    {
        _dictionary.AddWord("apple");
        _dictionary.AddWord("apply");
        
        Assert.That(_dictionary.Search(".pple"), Is.True);
        Assert.That(_dictionary.Search("....."), Is.True);
    }

    [Test]
    public void AddWord_SingleCharacter_WorksCorrectly()
    {
        _dictionary.AddWord("a");
        
        Assert.That(_dictionary.Search("a"), Is.True);
        Assert.That(_dictionary.Search("."), Is.True);
        Assert.That(_dictionary.Search("b"), Is.False);
    }

    [Test]
    public void Search_AllDots_MatchesAnyWordOfSameLength()
    {
        _dictionary.AddWord("abc");
        _dictionary.AddWord("def");
        _dictionary.AddWord("ghij");
        
        Assert.That(_dictionary.Search("..."), Is.True);
        Assert.That(_dictionary.Search("...."), Is.True);
        Assert.That(_dictionary.Search("....."), Is.False);
    }
}
