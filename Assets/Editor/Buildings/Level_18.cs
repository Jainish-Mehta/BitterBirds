#if UNITY_EDITOR
using UnityEngine;

public class Level_18 : StructureBlueprint
{
    public override string Name => "Level_18";

    private GameObject CreateGroup(string groupName, GameObject root)
    {
        GameObject group = new GameObject(groupName);
        group.transform.SetParent(root.transform, false);
        group.transform.localPosition = Vector3.zero;
        return group;
    }

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // 1. MAIN FLOATING GROUND ISLAND  (X: [-24.0, +24.0], Flat Top Y = 0.0)
        // ======================================================================
        GameObject groundGroup = CreateGroup("Main_Ground_Island", parent);

        var mainIslandPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-22.0f, -3.0f), // Bottom-Left
            new StructureGeneratorWindow.TerrainPoint(-24.0f,  0.0f), // Top-Left
            new StructureGeneratorWindow.TerrainPoint( 24.0f,  0.0f), // Top-Right
            new StructureGeneratorWindow.TerrainPoint( 22.0f, -3.0f), // Bottom-Right
        };
        tools.SpawnTerrain("Main_Arena_Terrain", mainIslandPts, groundGroup);


        // ======================================================================
        // 2. CENTER BOSS SHRINE  (X: [-7.0, +7.0], Open 7.0-wide Boss Throne!)
        // ======================================================================
        GameObject bossGroup = CreateGroup("Center_Boss_Shrine", parent);

        // Side Stone Ramps (1x1)
        tools.Spawn("Stone Ramp Right", -6.5f, 0.5f, bossGroup); // Slopes UP toward center
        tools.Spawn("Stone Ramp Left",   6.5f, 0.5f, bossGroup); // Slopes DOWN to right

        // Stepped Stone Base (6x s_Crate 2x2 -> X: [-6.0, +6.0], Y: [0.0, 2.0])
        tools.Spawn(tools.s_Crate, -5.0f, 1.0f, bossGroup);
        tools.Spawn(tools.s_Crate, -3.0f, 1.0f, bossGroup);
        tools.Spawn(tools.s_Crate, -1.0f, 1.0f, bossGroup);
        tools.Spawn(tools.s_Crate,  1.0f, 1.0f, bossGroup);
        tools.Spawn(tools.s_Crate,  3.0f, 1.0f, bossGroup);
        tools.Spawn(tools.s_Crate,  5.0f, 1.0f, bossGroup);

        // Center Throne Plank (6x1). Base = 2.0 -> Center Y = 2.5, Top = 3.0
        tools.Spawn(tools.s_Plank, 0.0f, 2.5f, bossGroup);

        // Flanking Hollow Stone Frames (2x2 -> Y: [2.0, 4.0], Inner gap = 7.0 units!)
        tools.Spawn("Stone Frame", -4.5f, 3.0f, bossGroup); // X: [-5.5, -3.5]
        tools.Spawn("Stone Frame",  4.5f, 3.0f, bossGroup); // X: [ 3.5,  5.5]

        // --- BOSS MONSTER SPOT (7.0-unit wide open throne!) ---
        // Once you add "BossMonster" to Structure Builder, swap these two lines:
        tools.SpawnRandomEnemy(0.0f, 3.85f, bossGroup);
        // tools.Spawn("BossMonster", 0.0f, 4.5f, bossGroup);


        // ======================================================================
        // 3. LEFT INNER HUT  (X: [-14.0, -8.0], center = -11.0, Floor Y = 0.0)
        // ======================================================================
        GameObject leftHut = CreateGroup("Left_Inner_Hut", parent);

        tools.Spawn(tools.s_Pillar, -13.5f, 3.0f, leftHut);
        tools.Spawn(tools.s_Pillar,  -8.5f, 3.0f, leftHut);
        tools.SpawnRandomEnemy(-11.0f, 0.85f, leftHut);     // 4.0-wide pocket

        tools.Spawn(tools.s_Plank, -11.0f, 6.5f, leftHut);  // Y: [6, 7]
        tools.Spawn("Wooden Ramp", -13.0f, 7.5f, leftHut, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.tnt,     -11.0f, 8.0f, leftHut);  // 2x2: Y: [7, 9]
        tools.Spawn("Wooden Ramp",  -9.0f, 7.5f, leftHut, rotationZ: 0f, flipX: false);
        tools.Spawn(tools.w_Triangle, -11.0f, 9.525f, leftHut);


        // ======================================================================
        // 4. RIGHT INNER HUT  (X: [8.0, 14.0], center = 11.0, Floor Y = 0.0)
        // ======================================================================
        GameObject rightHut = CreateGroup("Right_Inner_Hut", parent);

        tools.Spawn(tools.s_Pillar,  8.5f, 3.0f, rightHut);
        tools.Spawn(tools.s_Pillar, 13.5f, 3.0f, rightHut);
        tools.SpawnRandomEnemy(11.0f, 0.85f, rightHut);     // 4.0-wide pocket

        tools.Spawn(tools.s_Plank, 11.0f, 6.5f, rightHut);  // Y: [6, 7]
        tools.Spawn("Wooden Ramp",  9.0f, 7.5f, rightHut, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.tnt,     11.0f, 8.0f, rightHut);  // 2x2: Y: [7, 9]
        tools.Spawn("Wooden Ramp", 13.0f, 7.5f, rightHut, rotationZ: 0f, flipX: false);
        tools.Spawn(tools.w_Triangle, 11.0f, 9.525f, rightHut);


        // ======================================================================
        // 5. LEFT OUTER FORTRESS  (X: [-22.0, -16.0], center = -19.0, Floor Y = 0.0)
        // ======================================================================
        GameObject leftFort = CreateGroup("Left_Outer_Fortress", parent);

        // Stone Foundation (2x2 crates + 6x1 plank -> Top = 3.0)
        tools.Spawn(tools.s_Crate, -21.0f, 1.0f, leftFort);
        tools.Spawn(tools.s_Crate, -19.0f, 1.0f, leftFort);
        tools.Spawn(tools.s_Crate, -17.0f, 1.0f, leftFort);
        tools.Spawn(tools.s_Plank, -19.0f, 2.5f, leftFort);

        // Lower Wood Chamber (1x6 pillars -> Y: [3.0, 9.0])
        tools.Spawn(tools.w_Pillar, -21.5f, 6.0f, leftFort);
        tools.Spawn(tools.w_Pillar, -16.5f, 6.0f, leftFort);
        tools.SpawnRandomEnemy(-19.0f, 3.85f, leftFort);    // 4.0-wide pocket
        tools.Spawn(tools.w_Plank,  -19.0f, 9.5f, leftFort);

        // Upper Wood Chamber (3x w_Small -> Y: [10.0, 13.0])
        tools.Spawn(tools.w_Small, -21.5f, 10.5f, leftFort); tools.Spawn(tools.w_Small, -16.5f, 10.5f, leftFort);
        tools.Spawn(tools.w_Small, -21.5f, 11.5f, leftFort); tools.Spawn(tools.w_Small, -16.5f, 11.5f, leftFort);
        tools.Spawn(tools.w_Small, -21.5f, 12.5f, leftFort); tools.Spawn(tools.w_Small, -16.5f, 12.5f, leftFort);
        tools.SpawnRandomEnemy(-19.0f, 10.85f, leftFort);   // 4.0 wide x 3.0 tall
        tools.Spawn(tools.w_Plank, -19.0f, 13.5f, leftFort);

        // Top Lookout & Flanking Triangles (3.85-wide gap)
        tools.Spawn(tools.i_Triangle, -21.45f, 14.525f, leftFort);
        tools.Spawn(tools.w_Triangle, -16.55f, 14.525f, leftFort);
        tools.SpawnRandomEnemy(-19.0f, 14.85f, leftFort);


        // ======================================================================
        // 6. RIGHT OUTER FORTRESS  (X: [16.0, 22.0], center = 19.0, Floor Y = 0.0)
        // ======================================================================
        GameObject rightFort = CreateGroup("Right_Outer_Fortress", parent);

        tools.Spawn(tools.s_Crate, 17.0f, 1.0f, rightFort);
        tools.Spawn(tools.s_Crate, 19.0f, 1.0f, rightFort);
        tools.Spawn(tools.s_Crate, 21.0f, 1.0f, rightFort);
        tools.Spawn(tools.s_Plank, 19.0f, 2.5f, rightFort);

        tools.Spawn(tools.w_Pillar, 16.5f, 6.0f, rightFort);
        tools.Spawn(tools.w_Pillar, 21.5f, 6.0f, rightFort);
        tools.SpawnRandomEnemy(19.0f, 3.85f, rightFort);    // 4.0-wide pocket
        tools.Spawn(tools.w_Plank,  19.0f, 9.5f, rightFort);

        tools.Spawn(tools.w_Small, 16.5f, 10.5f, rightFort); tools.Spawn(tools.w_Small, 21.5f, 10.5f, rightFort);
        tools.Spawn(tools.w_Small, 16.5f, 11.5f, rightFort); tools.Spawn(tools.w_Small, 21.5f, 11.5f, rightFort);
        tools.Spawn(tools.w_Small, 16.5f, 12.5f, rightFort); tools.Spawn(tools.w_Small, 21.5f, 12.5f, rightFort);
        tools.SpawnRandomEnemy(19.0f, 10.85f, rightFort);   // 4.0 wide x 3.0 tall
        tools.Spawn(tools.w_Plank, 19.0f, 13.5f, rightFort);

        tools.Spawn(tools.w_Triangle, 16.55f, 14.525f, rightFort);
        tools.Spawn(tools.i_Triangle, 21.45f, 14.525f, rightFort);
        tools.SpawnRandomEnemy(19.0f, 14.85f, rightFort);


        // ======================================================================
        // 7. LEFT FLOATING SHELF  (X: [-14.5, -8.5], Top Y = 14.0)
        // ======================================================================
        GameObject leftShelf = CreateGroup("Left_Floating_Shelf", parent);

        var leftShelfPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-13.5f, 12.0f),
            new StructureGeneratorWindow.TerrainPoint(-14.5f, 14.0f),
            new StructureGeneratorWindow.TerrainPoint( -8.5f, 14.0f),
            new StructureGeneratorWindow.TerrainPoint( -9.5f, 12.0f),
        };
        tools.SpawnTerrain("Left_Shelf_Terrain", leftShelfPts, leftShelf);

        tools.Spawn(tools.s_Boulder,    -13.5f, 14.5f, leftShelf);
        tools.Spawn(tools.w_SolidCrate, -11.5f, 15.0f, leftShelf);
        tools.Spawn(tools.w_Triangle,   -11.5f, 16.525f, leftShelf);
        tools.Spawn("Wooden Ramp",       -9.5f, 14.5f, leftShelf, rotationZ: 0f, flipX: false);


        // ======================================================================
        // 8. RIGHT FLOATING SHELF  (X: [8.5, 14.5], Top Y = 14.0)
        // ======================================================================
        GameObject rightShelf = CreateGroup("Right_Floating_Shelf", parent);

        var rightShelfPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint( 9.5f, 12.0f),
            new StructureGeneratorWindow.TerrainPoint( 8.5f, 14.0f),
            new StructureGeneratorWindow.TerrainPoint(14.5f, 14.0f),
            new StructureGeneratorWindow.TerrainPoint(13.5f, 12.0f),
        };
        tools.SpawnTerrain("Right_Shelf_Terrain", rightShelfPts, rightShelf);

        tools.Spawn("Wooden Ramp",        9.5f, 14.5f, rightShelf, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_SolidCrate,  11.5f, 15.0f, rightShelf);
        tools.Spawn(tools.w_Triangle,    11.5f, 16.525f, rightShelf);
        tools.Spawn(tools.s_Boulder,     13.5f, 14.5f, rightShelf);


        // ======================================================================
        // 9. CENTER TOP FLOATING PAGODA ISLAND  (X: [-6.0, +6.0], Top Y = 19.0)
        // ======================================================================
        GameObject topIsland = CreateGroup("Center_Top_Island", parent);

        var topIslandPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-5.0f, 17.0f),
            new StructureGeneratorWindow.TerrainPoint(-6.0f, 19.0f),
            new StructureGeneratorWindow.TerrainPoint( 6.0f, 19.0f),
            new StructureGeneratorWindow.TerrainPoint( 5.0f, 17.0f),
        };
        tools.SpawnTerrain("Top_Pagoda_Terrain", topIslandPts, topIsland);

        // Left Pagoda (X: [-6.0, 0.0], center = -3.0)
        tools.Spawn(tools.w_Small, -5.5f, 19.5f, topIsland); tools.Spawn(tools.w_Small, -0.5f, 19.5f, topIsland);
        tools.Spawn(tools.w_Small, -5.5f, 20.5f, topIsland); tools.Spawn(tools.w_Small, -0.5f, 20.5f, topIsland);
        tools.Spawn(tools.w_Small, -5.5f, 21.5f, topIsland); tools.Spawn(tools.w_Small, -0.5f, 21.5f, topIsland);
        tools.SpawnRandomEnemy(-3.0f, 19.85f, topIsland);
        tools.Spawn(tools.w_Plank, -3.0f, 22.5f, topIsland);
        tools.Spawn("Wooden Ramp", -4.5f, 23.5f, topIsland, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Triangle, -3.0f, 23.525f, topIsland);
        tools.Spawn("Wooden Ramp", -1.5f, 23.5f, topIsland, rotationZ: 0f, flipX: false);

        // Right Pagoda (X: [0.0, 6.0], center = 3.0)
        tools.Spawn(tools.w_Small, 0.5f, 19.5f, topIsland); tools.Spawn(tools.w_Small, 5.5f, 19.5f, topIsland);
        tools.Spawn(tools.w_Small, 0.5f, 20.5f, topIsland); tools.Spawn(tools.w_Small, 5.5f, 20.5f, topIsland);
        tools.Spawn(tools.w_Small, 0.5f, 21.5f, topIsland); tools.Spawn(tools.w_Small, 5.5f, 21.5f, topIsland);
        tools.SpawnRandomEnemy(3.0f, 19.85f, topIsland);
        tools.Spawn(tools.w_Plank, 3.0f, 22.5f, topIsland);
        tools.Spawn("Wooden Ramp", 1.5f, 23.5f, topIsland, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Triangle, 3.0f, 23.525f, topIsland);
        tools.Spawn("Wooden Ramp", 4.5f, 23.5f, topIsland, rotationZ: 0f, flipX: false);
    }
}
#endif