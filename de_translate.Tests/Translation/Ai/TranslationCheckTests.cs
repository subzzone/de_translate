using de_translate.Translation.Ai;

namespace de_translate.Tests;

public class TranslationCheckTests
{
    [Theory]
    [InlineData("大门将在20秒后打开", "The gate opens in 20 s")]
    [InlineData("大门将在20秒后打开", "The gate opens in 20 seconds")]
    [InlineData("大门将在20秒后打开", "Ворота откроются через 20 с")]
    [InlineData("15s内充能", "It charges in 15 s")]
    [InlineData("冷却 ７５ 秒", "Cooldown: 75 s")]
    [InlineData("三楼的门打开了", "The door of floor 3 opens")]
    [InlineData("HOLD THE DOOR", "Defend the door")]
    public void Accepts_a_translation_with_all_its_numbers(string original, string translation)
    {
        Assert.True(TranslationCheck.IsValid(original, translation));
    }

    [Theory]
    [InlineData("大门将在20秒后打开", "The gate opens in 20")]
    [InlineData("还有15s", "15 years left")]
    [InlineData("10s, 15s", "10 s")]
    [InlineData("10s, 10s", "10 s")]
    [InlineData("伤害：4000HP", "Damage: 400 HP")]
    [InlineData("Hello", " ")]
    public void Rejects_an_empty_translation_or_one_with_other_numbers(string original, string translation)
    {
        Assert.False(TranslationCheck.IsValid(original, translation));
    }

    [Theory]
    [InlineData("还有20s", "20 years left", "20 years left (20 s)")]
    [InlineData("伤害：4000", "A lot of damage", "A lot of damage (4000)")]
    [InlineData("10s, 4000HP", "Wait", "Wait (10 s, 4000)")]
    [InlineData("还有20s", "20 s left", "20 s left")]
    public void Repairs_a_translation_by_adding_what_is_missing(string original, string translation, string expected)
    {
        Assert.Equal(expected, TranslationCheck.Repair(original, translation));
    }
}
