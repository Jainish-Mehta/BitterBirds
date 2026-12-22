#if UNITY_EDITOR
using UnityEngine;

public class Level_14 : StructureBlueprint
{
    public override string Name => "Level_14";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // STRUCTURE 1: LEFT MULTI-TIER HOUSE  (X: [-14.0, -2.0], width = 12.0)
        // ======================================================================

        // --- Ground Floor Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0 ---
        tools.Spawn(tools.w_Pillar, -13.5f, 3.0f, parent); // X: [-14.0, -13.0]
        tools.Spawn(tools.w_Pillar, -8.5f, 3.0f, parent); // X: [ -9.0,  -8.0]
        tools.Spawn(tools.w_Pillar, -7.5f, 3.0f, parent); // X: [ -8.0,  -7.0]
        tools.Spawn(tools.w_Pillar, -2.5f, 3.0f, parent); // X: [ -3.0,  -2.0]

        // Left Bay: inner wooden block stack (stands in for wooden sub-frame)
        tools.Spawn(tools.w_SolidCrate, -11.0f, 1.0f, parent); // X: [-12.0, -10.0], Y: [0, 2]
        tools.Spawn(tools.w_Small, -11.0f, 2.5f, parent); // X: [-11.5, -10.5], Y: [2, 3]

        // Right Bay: Duck on 1x1 wood stand (replaces cake on stand)
        tools.Spawn(tools.w_Small, -5.0f, 0.5f, parent);       // Y: [0, 1]
        tools.Spawn("Duck", -5.0f, 1.5f, parent);       // Y: [1, 2]

        // --- Floor 1 Deck (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0 ---
        tools.Spawn(tools.w_Plank, -11.0f, 6.5f, parent);      // X: [-14.0, -8.0]
        tools.Spawn(tools.w_Plank, -5.0f, 6.5f, parent);      // X: [ -8.0, -2.0]

        // --- Middle Tier Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0 ---
        tools.Spawn(tools.i_Pillar, -13.5f, 10.0f, parent);    // Blue ice outer-left wall
        tools.Spawn(tools.w_Pillar, -8.5f, 10.0f, parent);
        tools.Spawn(tools.w_Pillar, -7.5f, 10.0f, parent);
        tools.Spawn(tools.w_Pillar, -2.5f, 10.0f, parent);

        // Left Room ([-13.0, -9.0], width 4.0): Big pig (0.9 clearance each side)
        tools.SpawnRandomEnemy(-11.0f, 7.85f, parent);

        // Right Room ([-7.0, -3.0], width 4.0): Ice crate accent
        tools.Spawn(tools.i_Crate, -5.0f, 8.0f, parent);       // X: [-6.0, -4.0], Y: [7, 9]

        // --- Floor 2 Roof (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0 ---
        tools.Spawn(tools.i_Plank, -11.0f, 13.5f, parent);     // Ice roof on left
        tools.Spawn(tools.w_Plank, -5.0f, 13.5f, parent);     // Wood roof on right

        // --- Roof Peak & Stepped Ice Slope (Y = 14.0+) ---
        // Center Wood Peak (2x2 crate + triangle, sits solidly over the -8.0 double-pillar seam)
        tools.Spawn(tools.w_SolidCrate, -8.0f, 15.0f, parent); // X: [-9.0, -7.0], Y: [14, 16]
        tools.Spawn(tools.w_Triangle, -8.0f, 16.525f, parent); // Y: [16, 17.05]

        // Stepped Ice Ramp on left side of peak (all 1x1, flat-supported!)
        tools.Spawn("Ice Ramp", -10.5f, 14.5f, parent, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Small, -9.5f, 14.5f, parent);      // X: [-10.0, -9.0], Y: [14, 15]
        tools.Spawn("Ice Ramp", -9.5f, 15.5f, parent, rotationZ: 0f, flipX: true);

        // Roof Enemy on right side (X: [-5.9, -3.7] -> 1.1 clear of crate, 0.7 clear of ramp!)
        tools.SpawnRandomEnemy(-4.8f, 14.85f, parent);

        // Small Ice Ramp on far right edge
        tools.Spawn("Ice Ramp", -2.5f, 14.5f, parent, rotationZ: 0f, flipX: false);


        // ======================================================================
        // STRUCTURE 2: CENTER STONE & ICE TNT TOWER  (X: [1.0, 9.0], center = 5.0)
        // ======================================================================

        // --- Base Row (Y = 0.0 to 2.0): TNT core + Stone Crates + Side Ramps ---
        tools.Spawn("Ice Ramp", 1.5f, 0.5f, parent, rotationZ: 0f, flipX: true);  // X: [1, 2]
        tools.Spawn(tools.s_Crate, 3.0f, 1.0f, parent);        // X: [2, 4], Y: [0, 2]
        tools.Spawn(tools.tnt, 5.0f, 1.0f, parent);        // X: [4, 6], Y: [0, 2]
        tools.Spawn(tools.s_Crate, 7.0f, 1.0f, parent);        // X: [6, 8], Y: [0, 2]
        tools.Spawn("Ice Ramp", 8.5f, 0.5f, parent, rotationZ: 0f, flipX: false); // X: [8, 9]

        // Base Stone Plank (6x1). Base = 2.0 -> Center Y = 2.5, Top = 3.0
        tools.Spawn(tools.s_Plank, 5.0f, 2.5f, parent);        // X: [2, 8]

        // --- Lower Chamber (Y = 3.0 to 9.0): Replaces the fruit pile ---
        tools.Spawn(tools.s_Pillar, 2.5f, 6.0f, parent);       // X: [2, 3]
        tools.Spawn(tools.s_Pillar, 7.5f, 6.0f, parent);       // X: [7, 8]

        tools.Spawn(tools.w_Boulder, 4.0f, 3.5f, parent);      // Bottom row of "fruit"
        tools.Spawn(tools.i_Boulder, 5.0f, 3.5f, parent);
        tools.Spawn(tools.w_Boulder, 6.0f, 3.5f, parent);
        tools.Spawn("Duck", 5.0f, 4.5f, parent);      // Top prop on center boulder

        // Middle Stone Plank (6x1). Base = 9.0 -> Center Y = 9.5, Top = 10.0
        tools.Spawn(tools.s_Plank, 5.0f, 9.5f, parent);

        // --- Middle Chamber (Y = 10.0 to 16.0): Ice walls + Pig ---
        tools.Spawn(tools.i_Pillar, 2.5f, 13.0f, parent);      // X: [2, 3]
        tools.Spawn(tools.i_Pillar, 7.5f, 13.0f, parent);      // X: [7, 8]

        // Enemy inside 4.0-unit wide pocket (0.9 clearance each side)
        tools.SpawnRandomEnemy(5.0f, 10.85f, parent);

        // Upper Wood Plank (6x1). Base = 16.0 -> Center Y = 16.5, Top = 17.0
        tools.Spawn(tools.w_Plank, 5.0f, 16.5f, parent);

        // --- Upper TNT Room (compact 3-high: Y = 17.0 to 20.0) ---
        tools.Spawn(tools.i_Small, 2.5f, 17.5f, parent); tools.Spawn(tools.i_Small, 7.5f, 17.5f, parent);
        tools.Spawn(tools.i_Small, 2.5f, 18.5f, parent); tools.Spawn(tools.i_Small, 7.5f, 18.5f, parent);
        tools.Spawn(tools.i_Small, 2.5f, 19.5f, parent); tools.Spawn(tools.i_Small, 7.5f, 19.5f, parent);

        // TNT (2x2) inside the 4.0-wide x 3.0-tall ice chamber
        tools.Spawn(tools.tnt, 5.0f, 18.0f, parent);           // X: [4, 6], Y: [17, 19]

        // Crown Wood Plank (6x1). Base = 20.0 -> Center Y = 20.5, Top = 21.0
        tools.Spawn(tools.w_Plank, 5.0f, 20.5f, parent);

        // --- Top Lookout Pig + Flanking Wood Triangles (Y = 21.0+) ---
        // Left/Right triangles leave a 3.85-wide gap (0.825 clear each side of pig!)
        tools.Spawn(tools.w_Triangle, 2.55f, 21.525f, parent); // X: [2.025, 3.075]
        tools.Spawn(tools.w_Triangle, 7.45f, 21.525f, parent); // X: [6.925, 7.975]
        tools.SpawnRandomEnemy(5.0f, 21.85f, parent);          // Open air above!


        // ======================================================================
        // STRUCTURE 3: RIGHT TALL WOOD PERCH  (X: [13.0, 19.0], center = 16.0)
        // ======================================================================

        // --- Lower Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0 ---
        tools.Spawn(tools.w_Pillar, 13.5f, 3.0f, parent);      // X: [13, 14]
        tools.Spawn(tools.w_Pillar, 18.5f, 3.0f, parent);      // X: [18, 19]

        // Lower Perch Plank (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, 16.0f, 6.5f, parent);

        // Lower Perch Enemy inside 4.0-wide gap (0.9 clearance each side)
        tools.SpawnRandomEnemy(16.0f, 7.85f, parent);

        // --- Upper Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0 ---
        tools.Spawn(tools.w_Pillar, 13.5f, 10.0f, parent);
        tools.Spawn(tools.w_Pillar, 18.5f, 10.0f, parent);

        // Upper Perch Plank (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0
        tools.Spawn(tools.w_Plank, 16.0f, 13.5f, parent);

        // Upper Perch Enemy (X: [13.9, 16.1] -> 1.9 clear of the tall right pole!)
        tools.SpawnRandomEnemy(15.0f, 14.85f, parent);

        // Tall Right Pole with Ice Cube Cap (matches reference image!)
        tools.Spawn(tools.w_Pillar, 18.5f, 17.0f, parent);     // X: [18, 19], Y: [14, 20]
        tools.Spawn(tools.i_Small, 18.5f, 20.5f, parent);     // X: [18, 19], Y: [20, 21]


        // ======================================================================
        // FLOATING SPACE PODS (Kinematic base planks = zero drift, zero collapse!)
        // ======================================================================

        // --- Pod 1: Above Left House (X: [-14.0, -8.0], Y = 20.0) ---
        GameObject pod1 = tools.Spawn(tools.w_Plank, -11.0f, 20.0f, parent);
        if (pod1 != null)
        {
            Rigidbody2D pod1Rb = pod1.GetComponent<Rigidbody2D>();
            if (pod1Rb != null) pod1Rb.bodyType = RigidbodyType2D.Kinematic;
        }
        // Ice side walls (2x i_Small each -> Y: [20.5, 22.5])
        tools.Spawn(tools.i_Small, -13.5f, 21.0f, parent); tools.Spawn(tools.i_Small, -8.5f, 21.0f, parent);
        tools.Spawn(tools.i_Small, -13.5f, 22.0f, parent); tools.Spawn(tools.i_Small, -8.5f, 22.0f, parent);
        // Enemy inside 4.0-wide pocket (0.9 clearance each side, open sky above)
        tools.SpawnRandomEnemy(-11.0f, 21.35f, parent);

        // --- Pod 2: Above Gap between House & Center Tower (X: [-5.0, +1.0], Y = 23.0) ---
        GameObject pod2 = tools.Spawn(tools.s_Plank, -2.0f, 23.0f, parent);
        if (pod2 != null)
        {
            Rigidbody2D pod2Rb = pod2.GetComponent<Rigidbody2D>();
            if (pod2Rb != null) pod2Rb.bodyType = RigidbodyType2D.Kinematic;
        }
        // Ice side walls (2x i_Small each -> Y: [23.5, 25.5])
        tools.Spawn(tools.i_Small, -4.5f, 24.0f, parent); tools.Spawn(tools.i_Small, 0.5f, 24.0f, parent);
        tools.Spawn(tools.i_Small, -4.5f, 25.0f, parent); tools.Spawn(tools.i_Small, 0.5f, 25.0f, parent);
        // Enemy inside 4.0-wide pocket (0.9 clearance each side, open sky above)
        tools.SpawnRandomEnemy(-2.0f, 24.35f, parent);
    }
}
#endif