#if UNITY_EDITOR
using UnityEngine;

public class Level_10 : StructureBlueprint
{
    public override string Name => "Level_10";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // TIER 1: THE STONE BUNKER (Foundation Y = 0 to 3)
        // ======================================================================
        // 4 Base Stone Crates (2x2). Center = 1.0, Top = 2.0
        tools.Spawn(tools.s_Crate, -5.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, -1.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 1.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 5.0f, 1.0f, parent);

        // Two Lower Planks (6x1). They meet at X = 0 with ZERO overlap! Top = 3.0
        tools.Spawn(tools.s_Plank, -3.0f, 2.5f, parent);
        tools.Spawn(tools.s_Plank, 3.0f, 2.5f, parent);


        // ======================================================================
        // TIER 2: THREE-CHAMBER FORTRESS (Y = 3 to 9)
        // ======================================================================
        // Outer Stone Pillars (1x6) & Inner Wood Pillars (1x6). Top = 9.0
        tools.Spawn(tools.s_Pillar, -5.5f, 6.0f, parent);
        tools.Spawn(tools.w_Pillar, -1.5f, 6.0f, parent);
        tools.Spawn(tools.w_Pillar, 1.5f, 6.0f, parent);
        tools.Spawn(tools.s_Pillar, 5.5f, 6.0f, parent);

        // Left Chamber Pig (Safe 3-unit pocket)
        tools.SpawnRandomEnemy(-3.5f, 3.8f, parent);

        // Center Chamber TNT Trap (Wedged safely between the wood pillars)
        tools.Spawn(tools.tnt, 0.0f, 4.0f, parent);

        // Right Chamber Pig (Safe 3-unit pocket)
        tools.SpawnRandomEnemy(3.5f, 3.8f, parent);

        // Second Floor Deck (Two 6x1 Wood Planks meeting at X = 0). Top = 10.0
        tools.Spawn(tools.w_Plank, -3.0f, 9.5f, parent);
        tools.Spawn(tools.w_Plank, 3.0f, 9.5f, parent);


        // ======================================================================
        // TIER 3: THE KING'S BALCONY & SPIRES (Y = 10 to 17)
        // ======================================================================
        // Ice Brackets (1x1) stacked 3-high to create the King's Throne room (Top = 13.0)
        tools.Spawn(tools.i_Small, -1.5f, 10.5f, parent); tools.Spawn(tools.i_Small, 1.5f, 10.5f, parent);
        tools.Spawn(tools.i_Small, -1.5f, 11.5f, parent); tools.Spawn(tools.i_Small, 1.5f, 11.5f, parent);
        tools.Spawn(tools.i_Small, -1.5f, 12.5f, parent); tools.Spawn(tools.i_Small, 1.5f, 12.5f, parent);

        // KING PIG sitting safely on his throne!
        tools.SpawnRandomEnemy(0.0f, 10.8f, parent);


        // Balcony Roof (Stone Plank 6x1 resting on Ice Stacks). Top = 14.0
        tools.Spawn(tools.s_Plank, 0.0f, 13.5f, parent);

        // Grand Guard Pig perched on the Balcony Roof!
        tools.SpawnRandomEnemy(0.0f, 14.8f, parent);

        // Outer Watchtower Spire Triangles
        tools.Spawn(tools.s_Triangle, -5.5f, 10.525f, parent);
        tools.Spawn(tools.s_Triangle, 5.5f, 10.525f, parent);
    }
}
#endif