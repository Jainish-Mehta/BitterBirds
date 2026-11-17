#if UNITY_EDITOR
using UnityEngine;

public class Level_9 : StructureBlueprint
{
    public override string Name => "Level_9";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // LEFT TOWER (Stone Base) - Center X = -3.0
        // ======================================================================
        // Crates (2x2). Floor = 0 -> Center = 1.0, Top = 2.0
        tools.Spawn(tools.s_Crate, -4.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, -2.0f, 1.0f, parent);

        // Lower Deck Plank (6x1). Center = 2.5, Top = 3.0
        tools.Spawn(tools.s_Plank, -3.0f, 2.5f, parent);

        // Tall Pillars (1x6). Center = 6.0, Top = 9.0
        tools.Spawn(tools.s_Pillar, -5.5f, 6.0f, parent);
        tools.Spawn(tools.s_Pillar, -0.5f, 6.0f, parent);

        // Lower Left Pig (Sitting in a wide 4-unit gap!)
        tools.SpawnRandomEnemy(-3.0f, 3.8f, parent);

        // Upper Left Deck Plank (6x1). Center = 9.5, Top = 10.0
        tools.Spawn(tools.w_Plank, -3.0f, 9.5f, parent);


        // ======================================================================
        // RIGHT TOWER (Ice & TNT Base) - Center X = 3.0
        // ======================================================================
        // Crates (2x2). Floor = 0 -> Center = 1.0, Top = 2.0
        tools.Spawn(tools.i_Crate, 2.0f, 1.0f, parent);
        tools.Spawn(tools.i_Crate, 4.0f, 1.0f, parent);

        // Lower Deck Plank (6x1). Center = 2.5, Top = 3.0
        tools.Spawn(tools.i_Plank, 3.0f, 2.5f, parent);

        // Tall Pillars (1x6). Center = 6.0, Top = 9.0
        tools.Spawn(tools.i_Pillar, 0.5f, 6.0f, parent);
        tools.Spawn(tools.i_Pillar, 5.5f, 6.0f, parent);

        // TNT block in the middle of the ice chamber
        tools.Spawn(tools.tnt, 3.0f, 4.0f, parent);

        // Upper Right Deck Plank (6x1). Center = 9.5, Top = 10.0
        tools.Spawn(tools.i_Plank, 3.0f, 9.5f, parent);


        // ======================================================================
        // THE SKYWAY BRIDGE (Connects the two towers at Y = 10.0)
        // ======================================================================
        // A Wood Plank (6x1) resting across both towers (Center X = 0, Top = 11.0)
        tools.Spawn(tools.w_Plank, 0.0f, 10.5f, parent);

        // Sniper Pig guarding the high bridge!
        tools.SpawnRandomEnemy(0.0f, 11.8f, parent);

        // Guard Spire Triangles on the outer edges
        tools.Spawn(tools.w_Triangle, -5.5f, 10.525f, parent);
        tools.Spawn(tools.w_Triangle, 5.5f, 10.525f, parent);
    }
}
#endif