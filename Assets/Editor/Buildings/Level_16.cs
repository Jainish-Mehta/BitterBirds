#if UNITY_EDITOR
using UnityEngine;

public class Level_16 : StructureBlueprint
{
    public override string Name => "Level_16";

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
        // 1. LEFT TOWER  (X: [-18.5, -11.5], center = -14.5, Floor Y = 0.0)
        // ======================================================================
        GameObject leftTower = CreateGroup("Left_Tower", parent);

        // Entry Wooden Ramp (1x1, flipX = true slopes UP toward the right)
        tools.Spawn("Wooden Ramp", -18.0f, 0.5f, leftTower, rotationZ: 0f, flipX: true); // X: [-18.5, -17.5]

        // Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0
        tools.Spawn(tools.i_Pillar, -17.0f, 3.0f, leftTower); // X: [-17.5, -16.5] (Ice left wall)
        tools.Spawn(tools.w_Pillar, -12.0f, 3.0f, leftTower); // X: [-12.5, -11.5]
        tools.Spawn(tools.w_Small, -14.5f, 0.5f, leftTower); // Ground accent (wrench stand-in)

        // Floor 1 Plank (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, -14.5f, 6.5f, leftTower);  // X: [-17.5, -11.5]

        // Floor 2 Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0
        tools.Spawn(tools.w_Pillar, -17.0f, 10.0f, leftTower); // X: [-17.5, -16.5]
        tools.Spawn(tools.i_Pillar, -12.0f, 10.0f, leftTower); // X: [-12.5, -11.5] (Ice right wall)

        // Enemy inside 4.0-wide pocket ([-16.5, -12.5], 0.9 clear each side)
        tools.SpawnRandomEnemy(-14.5f, 7.85f, leftTower);

        // Floor 2 Stone Roof (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0
        tools.Spawn(tools.s_Plank, -14.5f, 13.5f, leftTower);

        // Top Crown: Flanking Stone Triangles (1.05x1.05) + Open-Sky Enemy (3.85 gap!)
        tools.Spawn(tools.s_Triangle, -16.95f, 14.525f, leftTower); // X: [-17.475, -16.425]
        tools.Spawn(tools.s_Triangle, -12.05f, 14.525f, leftTower); // X: [-12.575, -11.525]
        tools.SpawnRandomEnemy(-14.5f, 14.85f, leftTower);          // 0.825 clear each side


        // ======================================================================
        // 2. LEFT VALLEY, QUARTER-PIPE & ROCK CLIFF  (X: [-11.5, +2.0])
        // ======================================================================
        GameObject leftCliffGroup = CreateGroup("Left_Valley_And_Cliff", parent);

        // Ground Enemy in the 3.5-unit flat gap between Left Tower (-11.5) and Quarter-Pipe (-8.0)
        tools.SpawnRandomEnemy(-9.75f, 0.85f, leftCliffGroup); // 0.65 clear each side

        // Curved Stone Quarter-Pipe (4x4). Floor = 0.0 -> Center Y = 2.0, Top = 4.0
        // Spans X: [-8.0, -4.0], Y: [0.0, 4.0] flush against Left Rock Cliff!
        tools.Spawn("Stone_QuarterPipe", -6.0f, 2.0f, leftCliffGroup);

        // Procedural Left Rock Cliff (CLOCKWISE: Bottom-Left -> Top-Left -> Top-Right -> Bottom-Right)
        var leftCliffPoints = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-4.0f, 0.0f),
            new StructureGeneratorWindow.TerrainPoint(-4.0f, 9.0f),
            new StructureGeneratorWindow.TerrainPoint( 2.0f, 9.0f),
            new StructureGeneratorWindow.TerrainPoint( 2.0f, 0.0f),
        };
        tools.SpawnTerrain("Left_Rock_Cliff", leftCliffPoints, leftCliffGroup);

        // Wooden Outpost sitting solidly on top of Left Cliff (Y = 9.0, center X = -1.0)
        tools.Spawn(tools.w_Small, -3.5f, 9.5f, leftCliffGroup); tools.Spawn(tools.w_Small, 1.5f, 9.5f, leftCliffGroup);
        tools.Spawn(tools.w_Small, -3.5f, 10.5f, leftCliffGroup); tools.Spawn(tools.w_Small, 1.5f, 10.5f, leftCliffGroup);
        tools.Spawn(tools.w_Small, -3.5f, 11.5f, leftCliffGroup); tools.Spawn(tools.w_Small, 1.5f, 11.5f, leftCliffGroup);

        // Lower Cliff Enemy (4.0 wide x 3.0 tall pocket -> 0.9 clear sides, 1.3 headroom)
        tools.SpawnRandomEnemy(-1.0f, 9.85f, leftCliffGroup);

        // Stone Roof Plank (6x1). Base = 12.0 -> Center Y = 12.5, Top = 13.0
        tools.Spawn(tools.s_Plank, -1.0f, 12.5f, leftCliffGroup);

        // Top Helmet Enemy (open sky above!)
        tools.SpawnRandomEnemy(-1.0f, 13.85f, leftCliffGroup);


        // ======================================================================
        // 3. CENTER VALLEY BOWL  (X: [2.0, 10.0], center = 6.0, Floor Y = 0.0)
        // ======================================================================
        GameObject centerBowl = CreateGroup("Center_Valley_Bowl", parent);

        // Curved U-Shaped Stone Bowl (8x4). Floor = 0.0 -> Center Y = 2.0, Top Lip = 4.0
        tools.Spawn("Stone_HalfPipe_Bowl", 6.0f, 2.0f, centerBowl);

        // Enemy sitting cleanly in the curved valley (~0.75 inner track surface)
        tools.SpawnRandomEnemy(6.0f, 1.7f, centerBowl);


        // ======================================================================
        // 4. RIGHT TOWER  (X: [10.0, 16.0], center = 13.0, Floor Y = 0.0)
        // ======================================================================
        GameObject rightTower = CreateGroup("Right_Tower", parent);

        // Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0
        tools.Spawn(tools.w_Pillar, 10.5f, 3.0f, rightTower); // X: [10, 11]
        tools.Spawn(tools.i_Pillar, 15.5f, 3.0f, rightTower); // X: [15, 16] (Ice right wall)
        tools.Spawn(tools.w_Small, 13.0f, 0.5f, rightTower); // Ground accent

        // Floor 1 Plank (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, 13.0f, 6.5f, rightTower);  // X: [10, 16]

        // Floor 2 Pillars (1x6). Base = 7.0 -> Center Y = 10.0, Top = 13.0
        tools.Spawn(tools.i_Pillar, 10.5f, 10.0f, rightTower); // Ice left wall
        tools.Spawn(tools.w_Pillar, 15.5f, 10.0f, rightTower);

        // Enemy inside 4.0-wide pocket ([11, 15], 0.9 clear each side)
        tools.SpawnRandomEnemy(13.0f, 7.85f, rightTower);

        // Floor 2 Stone Roof (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0
        tools.Spawn(tools.s_Plank, 13.0f, 13.5f, rightTower);

        // Top Crown: Flanking Stone Triangles (1.05x1.05) + Open-Sky Enemy (3.85 gap!)
        tools.Spawn(tools.s_Triangle, 10.55f, 14.525f, rightTower);
        tools.Spawn(tools.s_Triangle, 15.45f, 14.525f, rightTower);
        tools.SpawnRandomEnemy(13.0f, 14.85f, rightTower);


        // ======================================================================
        // 5. RIGHT BOULDER BOWL  (X: [16.0, 24.0], center = 20.0, Floor Y = 0.0)
        // ======================================================================
        GameObject boulderBowl = CreateGroup("Right_Boulder_Bowl", parent);

        // Curved U-Shaped Stone Bowl (8x4). Floor = 0.0 -> Center Y = 2.0, Top Lip = 4.0
        tools.Spawn("Stone_HalfPipe_Bowl", 20.0f, 2.0f, boulderBowl);

        // Cluster of 7 rolling boulders (1x1) cleanly spaced above the curved floor
        tools.Spawn(tools.w_Boulder, 18.25f, 1.6f, boulderBowl);
        tools.Spawn(tools.s_Boulder, 19.40f, 1.6f, boulderBowl);
        tools.Spawn(tools.w_Boulder, 20.55f, 1.6f, boulderBowl);
        tools.Spawn(tools.s_Boulder, 21.70f, 1.6f, boulderBowl);

        tools.Spawn(tools.s_Boulder, 18.85f, 2.7f, boulderBowl);
        tools.Spawn(tools.w_Boulder, 20.00f, 2.7f, boulderBowl);
        tools.Spawn(tools.s_Boulder, 21.15f, 2.7f, boulderBowl);


        // ======================================================================
        // 6. RIGHT ROCK CLIFF & OUTPOST  (X: [24.0, 31.0], Floor Y = 0.0)
        // ======================================================================
        GameObject rightCliffGroup = CreateGroup("Right_Cliff_And_Outpost", parent);

        // Procedural Right Rock Cliff (CLOCKWISE)
        var rightCliffPoints = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(24.0f, 0.0f),
            new StructureGeneratorWindow.TerrainPoint(24.0f, 9.0f),
            new StructureGeneratorWindow.TerrainPoint(30.0f, 9.0f),
            new StructureGeneratorWindow.TerrainPoint(30.0f, 0.0f),
        };
        tools.SpawnTerrain("Right_Rock_Cliff", rightCliffPoints, rightCliffGroup);

        // Wooden Outpost sitting solidly on top of Right Cliff (Y = 9.0, center X = 27.0)
        tools.Spawn(tools.w_Small, 24.5f, 9.5f, rightCliffGroup); tools.Spawn(tools.w_Small, 29.5f, 9.5f, rightCliffGroup);
        tools.Spawn(tools.w_Small, 24.5f, 10.5f, rightCliffGroup); tools.Spawn(tools.w_Small, 29.5f, 10.5f, rightCliffGroup);
        tools.Spawn(tools.w_Small, 24.5f, 11.5f, rightCliffGroup); tools.Spawn(tools.w_Small, 29.5f, 11.5f, rightCliffGroup);

        // Lower Cliff Enemy (4.0 wide x 3.0 tall pocket)
        tools.SpawnRandomEnemy(27.0f, 9.85f, rightCliffGroup);

        // Stone Roof Plank (6x1). Base = 12.0 -> Center Y = 12.5, Top = 13.0
        tools.Spawn(tools.s_Plank, 27.0f, 12.5f, rightCliffGroup);

        // Top Helmet Enemy (open sky above!)
        tools.SpawnRandomEnemy(27.0f, 13.85f, rightCliffGroup);

        // Far-Right Wooden Wall Buttress (matches reference image)
        tools.Spawn(tools.w_Pillar, 30.5f, 3.0f, rightCliffGroup); // Y: [0, 6]
        tools.Spawn(tools.w_Small, 30.5f, 6.5f, rightCliffGroup); // Y: [6, 7]
        tools.Spawn(tools.w_Small, 30.5f, 7.5f, rightCliffGroup); // Y: [7, 8]
        tools.Spawn(tools.w_Small, 30.5f, 8.5f, rightCliffGroup); // Y: [8, 9]
    }
}
#endif