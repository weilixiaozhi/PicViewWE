using System.Globalization;
using System.Reflection;
using PicView.Avalonia.Functions;
using PicView.Core.Keybindings;
using PicView.Core.Localization;

namespace PicView.Tests.Keybindings;

public class ActionListContractTests
{
    // The constructor only builds delegates, so its dependencies are never touched.
    private readonly FunctionsMapper _mapper = new(null!, null!);

    [Fact]
    public void CategoryEntries_AllResolveThroughFunctionsMapper()
    {
        var languageModel = TranslationManager.GetLanguageModel(new CultureInfo("en-US"));
        var categories = KeybindCategoryDefinition.GetAllCategories(languageModel);

        var unresolved = categories
            .SelectMany(c => c.Entries)
            .Select(e => e.FunctionName)
            .Where(name => _mapper.GetFunctionByName(name) is null)
            .ToList();

        Assert.Empty(unresolved);
    }

    [Theory]
    [InlineData("ComparisonModeSynced")]
    [InlineData("ComparisonModeNext")]
    [InlineData("ComparisonModePrev")]
    [InlineData("ComparisonPickA")]
    [InlineData("ComparisonPickB")]
    public void ComparisonActions_AreActionNamesThatResolve(string action)
    {
        Assert.Contains(action, (IReadOnlySet<string>)KeybindCategoryDefinition.ActionNames);
        Assert.NotNull(_mapper.GetFunctionByName(action));
    }

    [Fact]
    public void ActionNames_DoNotIncludeToggleOpeningInSameWindow()
    {
        Assert.DoesNotContain("ToggleOpeningInSameWindow", (IReadOnlySet<string>)KeybindCategoryDefinition.ActionNames);
        Assert.Null(_mapper.GetFunctionByName("ToggleOpeningInSameWindow"));
    }

    [Fact]
    public void ActionNames_AllResolveThroughFunctionsMapper()
    {
        var unresolved = KeybindCategoryDefinition.ActionNames
            .Where(name => _mapper.GetFunctionByName(name) is null)
            .ToList();

        Assert.Empty(unresolved);
    }

    [Fact]
    public void ActionsConstants_AreAllActionNames()
    {
        var constants = typeof(Actions).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToList();

        Assert.NotEmpty(constants);
        Assert.Empty(constants.Where(name => !KeybindCategoryDefinition.ActionNames.Contains(name)));
    }

    [Fact]
    public void ActionNames_AreAllActionsConstants()
    {
        var constants = typeof(Actions).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => field.Name)
            .ToHashSet(StringComparer.Ordinal);

        var missing = KeybindCategoryDefinition.ActionNames
            .Where(name => !constants.Contains(name))
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void ActionNames_ContainEveryCategoryEntry()
    {
        var languageModel = TranslationManager.GetLanguageModel(new CultureInfo("en-US"));
        var categories = KeybindCategoryDefinition.GetAllCategories(languageModel);

        var missing = categories
            .SelectMany(c => c.Entries)
            .Select(e => e.FunctionName)
            .Where(name => !KeybindCategoryDefinition.ActionNames.Contains(name))
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void CategoryEntries_UseCanonicalNames()
    {
        var languageModel = TranslationManager.GetLanguageModel(new CultureInfo("en-US"));
        var categories = KeybindCategoryDefinition.GetAllCategories(languageModel);

        var aliased = categories
            .SelectMany(c => c.Entries)
            .Select(e => e.FunctionName)
            .Where(name => KeybindCategoryDefinition.Canonicalize(name) != name)
            .ToList();

        Assert.Empty(aliased);
    }

    [Theory]
    [InlineData("Fullscreen", "ToggleFullscreen")]
    [InlineData("Stretch", "ZoomToFit")]
    [InlineData("GalleryClick", "Confirm")]
    [InlineData("ToggleFullscreen", "ToggleFullscreen")]
    [InlineData("Next", "Next")]
    [InlineData("NotAnAction", "NotAnAction")]
    public void Canonicalize_MapsAliasesAndPassesOtherNamesThrough(string name, string expected)
    {
        Assert.Equal(expected, KeybindCategoryDefinition.Canonicalize(name));
    }

    [Fact]
    public void ContextualActions_AreConfirmPlayPauseAnimationAndArrows()
    {
        Assert.Equal(
            [
                "Confirm", "PlayPause", "NextFrame", "PrevFrame", "SpeedUp", "SlowDown", "ResetSpeed",
                "Up", "Down", "Left", "Right"
            ],
            KeybindCategoryDefinition.ContextualActionNames);
        Assert.All(KeybindCategoryDefinition.ContextualActionNames,
            name => Assert.True(KeybindCategoryDefinition.IsContextualAction(name), name));
        Assert.False(KeybindCategoryDefinition.IsContextualAction("Next"));
        Assert.False(KeybindCategoryDefinition.IsContextualAction("RotateRight"));
        Assert.False(KeybindCategoryDefinition.IsContextualAction("Copy"));
        Assert.False(KeybindCategoryDefinition.IsContextualAction("Cancel"));
    }

    [Theory]
    [InlineData("Crop", true)]
    [InlineData("RotateRight", false)]
    [InlineData("DeleteFile", false)]
    [InlineData("EffectsWindow", false)]
    public void NeedsStillImage_OnlyCrop(string action, bool expected)
    {
        Assert.Equal(expected, KeybindCategoryDefinition.NeedsStillImage(action));
    }
}
