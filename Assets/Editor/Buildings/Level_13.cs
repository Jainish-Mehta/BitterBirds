#if UNITY_EDITOR
using UnityEngine;

public class Level_13 : StructureBlueprint
{
    public override string Name => "Level_13";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // LEFT STONE CASTLE  (X: [-18.0, -6.0], width = 12.0)
        // ======================================================================

        // --- Side Buttress (Far Left, matches reference image) ---
        tools.Spawn(tools.s_Pillar, -18.5f, 3.0f, parent); // X: [-19.0, -18.0], Y: [0, 6]

        // --- Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0 ---
        tools.Spawn(tools.s_Pillar, -17.5f, 3.0f, parent); // X: [-18.0, -17.0]
        tools.Spawn(tools.s_Pillar, -12.5f, 3.0f, parent); // X: [-13.0, -12.0]
        tools.Spawn(tools.s_Pillar, -11.5f, 3.0f, parent); // X: [-12.0, -11.0]
        tools.Spawn(tools.s_Pillar, -6.5f, 3.0f, parent); // X: [ -7.0,  -6.0]

        // Left Chamber ([-17.0, -13.0], width 4.0): Enemy on a 1x1 wood stand
        tools.Spawn(tools.w_Small, -15.0f, 0.5f, parent);
        tools.SpawnRandomEnemy(-15.0f, 1.85f, parent);

        // Right Chamber ([-11.0, -7.0], width 4.0): Ground Enemy
        tools.SpawnRandomEnemy(-9.0f, 0.85f, parent);

        // --- Floor 1 Planks (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0 ---
        tools.Spawn(tools.s_Plank, -15.0f, 6.5f, parent);  // X: [-18.0, -12.0]
        tools.Spawn(tools.s_Plank, -9.0f, 6.5f, parent);  // X: [-12.0,  -6.0]

        // --- Floor 2 Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0 ---
        tools.Spawn(tools.s_Pillar, -17.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, -12.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, -11.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, -6.5f, 10.0f, parent);

        // Floor 2 Enemies (4.0-unit wide pockets, 0.9 clearance each side)
        tools.SpawnRandomEnemy(-15.0f, 7.85f, parent);
        tools.SpawnRandomEnemy(-9.0f, 7.85f, parent);

        // --- Floor 2 Planks (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0 ---
        tools.Spawn(tools.s_Plank, -15.0f, 13.5f, parent); // X: [-18.0, -12.0]
        tools.Spawn(tools.s_Plank, -9.0f, 13.5f, parent); // X: [-12.0,  -6.0]

        // Inner-Right Roof Triangle (1.05x1.05). Base = 14.0 -> Center Y = 14.525
        tools.Spawn(tools.s_Triangle, -6.55f, 14.525f, parent);

        // --- Left Outer Watchtower Tier 3 (3x s_Small, Y: [14.0, 17.0]) ---
        tools.Spawn(tools.s_Small, -17.5f, 14.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 14.5f, parent);
        tools.Spawn(tools.s_Small, -17.5f, 15.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 15.5f, parent);
        tools.Spawn(tools.s_Small, -17.5f, 16.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 16.5f, parent);

        // Tier 3 Roof Plank (6x1). Base = 17.0 -> Center Y = 17.5, Top = 18.0
        tools.Spawn(tools.s_Plank, -15.0f, 17.5f, parent);

        // --- Left Outer Watchtower Tier 4 (3x s_Small, Y: [18.0, 21.0]) ---
        tools.Spawn(tools.s_Small, -17.5f, 18.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 18.5f, parent);
        tools.Spawn(tools.s_Small, -17.5f, 19.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 19.5f, parent);
        tools.Spawn(tools.s_Small, -17.5f, 20.5f, parent); tools.Spawn(tools.s_Small, -12.5f, 20.5f, parent);

        // Lookout Enemy inside top turret (4.0 wide x 3.0 tall pocket!)
        tools.SpawnRandomEnemy(-15.0f, 18.85f, parent);

        // Watchtower Roof Plank (6x1). Base = 21.0 -> Center Y = 21.5, Top = 22.0
        tools.Spawn(tools.s_Plank, -15.0f, 21.5f, parent);

        // Twin Triangles on Left Watchtower Roof (1.05x1.05). Base = 22.0 -> Center Y = 22.525
        tools.Spawn(tools.s_Triangle, -17.0f, 22.525f, parent);
        tools.Spawn(tools.s_Triangle, -13.0f, 22.525f, parent);


        // ======================================================================
        // CENTER COURTYARD  (X: [-6.0, +6.0], width = 12.0)
        // ======================================================================
        // 3 Enemies (~2.2 wide each) + Duck prop (1x1) cleanly spaced apart
        tools.SpawnRandomEnemy(-3.75f, 0.85f, parent); // X: [-4.85, -2.65] (1.15 clear of left wall)
        tools.SpawnRandomEnemy(-0.50f, 0.85f, parent); // X: [-1.60, +0.60] (1.05 clear between enemies)
        tools.SpawnRandomEnemy(2.75f, 0.85f, parent); // X: [+1.65, +3.85] (1.05 clear between enemies)
        tools.Spawn("Duck", 4.80f, 0.50f, parent); // X: [+4.30, +5.30] (0.70 clear of right wall)


        // ======================================================================
        // RIGHT STONE CASTLE  (X: [+6.0, +18.0], width = 12.0) — Mirror Image
        // ======================================================================

        // --- Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0 ---
        tools.Spawn(tools.s_Pillar, 6.5f, 3.0f, parent); // X: [ 6.0,  7.0]
        tools.Spawn(tools.s_Pillar, 11.5f, 3.0f, parent); // X: [11.0, 12.0]
        tools.Spawn(tools.s_Pillar, 12.5f, 3.0f, parent); // X: [12.0, 13.0]
        tools.Spawn(tools.s_Pillar, 17.5f, 3.0f, parent); // X: [17.0, 18.0]

        // Left Chamber ([7.0, 11.0], width 4.0): Ground Enemy
        tools.SpawnRandomEnemy(9.0f, 0.85f, parent);

        // Right Chamber ([13.0, 17.0], width 4.0): Enemy on a 1x1 wood stand
        tools.Spawn(tools.w_Small, 15.0f, 0.5f, parent);
        tools.SpawnRandomEnemy(15.0f, 1.85f, parent);

        // --- Floor 1 Planks (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0 ---
        tools.Spawn(tools.s_Plank, 9.0f, 6.5f, parent);  // X: [ 6.0, 12.0]
        tools.Spawn(tools.s_Plank, 15.0f, 6.5f, parent);  // X: [12.0, 18.0]

        // --- Floor 2 Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0 ---
        tools.Spawn(tools.s_Pillar, 6.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, 11.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, 12.5f, 10.0f, parent);
        tools.Spawn(tools.s_Pillar, 17.5f, 10.0f, parent);

        // Floor 2 Enemies (4.0-unit wide pockets, 0.9 clearance each side)
        tools.SpawnRandomEnemy(9.0f, 7.85f, parent);
        tools.SpawnRandomEnemy(15.0f, 7.85f, parent);

        // --- Floor 2 Planks (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0 ---
        tools.Spawn(tools.s_Plank, 9.0f, 13.5f, parent); // X: [ 6.0, 12.0]
        tools.Spawn(tools.s_Plank, 15.0f, 13.5f, parent); // X: [12.0, 18.0]

        // Inner-Left Roof Triangle (1.05x1.05). Base = 14.0 -> Center Y = 14.525
        tools.Spawn(tools.s_Triangle, 6.55f, 14.525f, parent);

        // --- Right Outer Watchtower Tier 3 (3x s_Small, Y: [14.0, 17.0]) ---
        tools.Spawn(tools.s_Small, 12.5f, 14.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 14.5f, parent);
        tools.Spawn(tools.s_Small, 12.5f, 15.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 15.5f, parent);
        tools.Spawn(tools.s_Small, 12.5f, 16.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 16.5f, parent);

        // Tier 3 Roof Plank (6x1). Base = 17.0 -> Center Y = 17.5, Top = 18.0
        tools.Spawn(tools.s_Plank, 15.0f, 17.5f, parent);

        // --- Right Outer Watchtower Tier 4 (3x s_Small, Y: [18.0, 21.0]) ---
        tools.Spawn(tools.s_Small, 12.5f, 18.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 18.5f, parent);
        tools.Spawn(tools.s_Small, 12.5f, 19.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 19.5f, parent);
        tools.Spawn(tools.s_Small, 12.5f, 20.5f, parent); tools.Spawn(tools.s_Small, 17.5f, 20.5f, parent);

        // Lookout Enemy inside top turret (4.0 wide x 3.0 tall pocket!)
        tools.SpawnRandomEnemy(15.0f, 18.85f, parent);

        // Watchtower Roof Plank (6x1). Base = 21.0 -> Center Y = 21.5, Top = 22.0
        tools.Spawn(tools.s_Plank, 15.0f, 21.5f, parent);

        // Twin Triangles on Right Watchtower Roof (1.05x1.05). Base = 22.0 -> Center Y = 22.525
        tools.Spawn(tools.s_Triangle, 13.0f, 22.525f, parent);
        tools.Spawn(tools.s_Triangle, 17.0f, 22.525f, parent);
    }
}
#endif