#if UNITY_EDITOR
using UnityEngine;

public class Level_3 : StructureBlueprint
{
    public override string Name => "Level_3";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // LEFT STRUCTURE: Ramp & TNT Stack (Center X = -6.0)
        // ======================================================================
        // Wooden Ramp (1x1, flipX = true so slope faces the slingshot).
        // Spans X: [-9.0, -8.0], Y: [0.0, 1.0]
        tools.Spawn("Wooden Ramp", -8.5f, 0.5f, parent, rotationZ: 0f, flipX: true);

        // Two Solid Wood Crates (2x2). Floor = 0.0 -> Center Y = 1.0, Top = 2.0
        // Spans X: [-8.0, -4.0]
        tools.Spawn(tools.w_SolidCrate, -7.0f, 1.0f, parent);
        tools.Spawn(tools.w_SolidCrate, -5.0f, 1.0f, parent);

        // TNT (2x2) centered across both crates. Base = 2.0 -> Center Y = 3.0, Top = 4.0
        tools.Spawn(tools.tnt, -6.0f, 3.0f, parent);

        // Wood Boulder (1x1) resting cleanly on the flat TNT. Base = 4.0 -> Center Y = 4.5
        tools.Spawn(tools.w_Boulder, -6.0f, 4.5f, parent);


        // ======================================================================
        // OPEN COURTYARD ENEMY (6.0-unit gap from X = -4.0 to X = 2.0)
        // ======================================================================
        // Centered at X = -1.0 -> ~1.9 units of empty air on BOTH sides!
        tools.SpawnRandomEnemy(-1.0f, 0.85f, parent);


        // ======================================================================
        // RIGHT STRUCTURE: Archway & Triangle Tower (Center X = 5.0)
        // ======================================================================
        // 1. Tall Wooden Pillars (1x6). Floor = 0.0 -> Center Y = 3.0, Top = 6.0
        // Left spans X: [2.0, 3.0], Right spans X: [7.0, 8.0] (Inner gap = 4.0 units!)
        tools.Spawn(tools.w_Pillar, 2.5f, 3.0f, parent);
        tools.Spawn(tools.w_Pillar, 7.5f, 3.0f, parent);

        // Enemy inside the 4.0-unit archway (0.9 clearance each side!)
        tools.SpawnRandomEnemy(5.0f, 0.85f, parent);

        // 2. First Deck Plank (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        // Spans X: [2.0, 8.0] (100% flush with both pillars)
        tools.Spawn(tools.w_Plank, 5.0f, 6.5f, parent);

        // 3. Second Tier: Solid 6-unit wall of Crates (2x2). Base = 7.0 -> Center Y = 8.0, Top = 9.0
        tools.Spawn(tools.i_Crate, 3.0f, 8.0f, parent); // X: [2.0, 4.0]
        tools.Spawn(tools.w_FrameCrate, 5.0f, 8.0f, parent); // X: [4.0, 6.0]
        tools.Spawn(tools.i_Crate, 7.0f, 8.0f, parent); // X: [6.0, 8.0]

        // 4. Roof Plank (6x1). Base = 9.0 -> Center Y = 9.5, Top = 10.0
        tools.Spawn(tools.w_Plank, 5.0f, 9.5f, parent);

        // 5. Top Triangles (1.05x1.05) at the outer edges. Base = 10.0 -> Center Y = 10.525
        // Left spans X: [2.025, 3.075], Right spans X: [6.925, 7.975] (Gap = 3.85 units!)
        tools.Spawn(tools.w_Triangle, 2.55f, 10.525f, parent);
        tools.Spawn(tools.w_Triangle, 7.45f, 10.525f, parent);

        // Top Enemy sitting safely between the two triangles (0.825 clearance each side!)
        tools.SpawnRandomEnemy(5.0f, 10.85f, parent);
    }
}
#endif