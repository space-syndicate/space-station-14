using Content.Shared.Research.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared.Silver.ReverseEngineering;

/// <summary>
/// Marks an item as something the reverse engineering machine can analyze.
/// All values are configured from the item prototype.
/// </summary>
/// <example>
/// <code>
/// - type: ReverseEngenereable
///   difficulty: 2
///   recipes:
///   - recipe: SomeLatheRecipe
///     chance: 0.7
///   - recipe: AnotherLatheRecipe
///     chance: 0.3
/// </code>
/// </example>
[RegisterComponent]
public sealed partial class ReverseEngenereableComponent : Component
{
    /// <summary>
    /// Reverse engineering difficulty from 1 (easy) to 5 (hard).
    /// Fractional values are allowed, the machine interpolates between the integer rows of its weight table.
    /// </summary>
    [DataField]
    public float Difficulty = 3f;

    /// <summary>
    /// Recipes that can be obtained from this item, each with its own drop chance.
    /// </summary>
    [DataField]
    public List<ReverseEngineeringRecipeEntry> Recipes = new();
}

/// <summary>
/// A single recipe that can drop from a <see cref="ReverseEngenereableComponent"/>.
/// </summary>
[DataDefinition]
public sealed partial class ReverseEngineeringRecipeEntry
{
    /// <summary>
    /// The lathe recipe that is written to the technology disk.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<LatheRecipePrototype> Recipe;

    /// <summary>
    /// Drop chance of this recipe. Treated as a relative weight between all recipes of the item:
    /// one recipe is always picked, so 0.7 and 0.3 mean 70% / 30%, and 1 and 1 mean 50% / 50%.
    /// </summary>
    [DataField]
    public float Chance = 1f;
}
