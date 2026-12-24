#if UNITY_EDITOR
using UnityEngine;

public class Level_17 : StructureBlueprint
{
    public override string Name => "Level_17";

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
        // 1. LEFT SLOPED MOUNTAIN & WOODEN HOUSE  (X: [-19.0, -5.0], Floor Y = 0.0)
        // ======================================================================
        GameObject leftGroup = CreateGroup("Left_Mountain_And_House", parent);

        // Triangular Rock Slope (CLOCKWISE: Bottom-Left -> Peak -> Bottom-Right)
        var leftMountainPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-19.0f, 0.0f),
            new StructureGeneratorWindow.TerrainPoint(-11.0f, 7.0f),
            new StructureGeneratorWindow.TerrainPoint(-11.0f, 0.0f),
        };
        tools.SpawnTerrain("Left_Rock_Mountain", leftMountainPts, leftGroup);

        // Wooden House tucked flush on flat floor X: [-11.0, -5.0] (center = -8.0)
        tools.Spawn(tools.w_Pillar, -10.5f, 3.0f, leftGroup); // X: [-11, -10], Y: [0, 6]
        tools.Spawn(tools.w_Pillar, -5.5f, 3.0f, leftGroup); // X: [ -6,  -5], Y: [0, 6]

        // Lower Enemy in 4.0-wide pocket ([-10, -6], 0.9 clear each side)
        tools.SpawnRandomEnemy(-8.0f, 0.85f, leftGroup);

        // House Roof Deck (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, -8.0f, 6.5f, leftGroup);

        // Ice Corner Accents (1x1) + Sloped Wooden Ramps (1x1) framing the roof enemy
        tools.Spawn(tools.i_Small, -10.5f, 7.5f, leftGroup);
        tools.Spawn(tools.i_Small, -5.5f, 7.5f, leftGroup);
        tools.Spawn("Wooden Ramp", -10.5f, 8.5f, leftGroup, rotationZ: 0f, flipX: true);
        tools.Spawn("Wooden Ramp", -5.5f, 8.5f, leftGroup, rotationZ: 0f, flipX: false);

        // Big Roof Enemy (4.0-wide open gap, nothing placed on top!)
        tools.SpawnRandomEnemy(-8.0f, 7.85f, leftGroup);


        // ======================================================================
        // 2. FLOATING TRIANGULAR ROCK ISLAND  (X: [-11.5, -1.0], Top Y = 17.0)
        // ======================================================================
        GameObject islandGroup = CreateGroup("Floating_Triangle_Island", parent);

        // Floating Rock Island (CLOCKWISE, flat top at Y = 17.0 from X = -9.0 to -2.0)
        var floatingIslandPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(-11.5f, 14.0f), // Bottom-Left
            new StructureGeneratorWindow.TerrainPoint( -9.0f, 17.0f), // Top-Left
            new StructureGeneratorWindow.TerrainPoint( -2.0f, 17.0f), // Top-Right
            new StructureGeneratorWindow.TerrainPoint( -1.0f, 14.0f), // Bottom-Right
        };
        tools.SpawnTerrain("Floating_Rock_Island", floatingIslandPts, islandGroup);

        // Ramp on left side of island plateau (1x1, flipX = true)
        tools.Spawn("Wooden Ramp", -8.5f, 17.5f, islandGroup, rotationZ: 0f, flipX: true); // X: [-9, -8]

        // Lookout Tower (X: [-8.0, -2.0], center = -5.0, Y: [17.0, 20.0])
        tools.Spawn(tools.w_Small, -7.5f, 17.5f, islandGroup); tools.Spawn(tools.w_Small, -2.5f, 17.5f, islandGroup);
        tools.Spawn(tools.w_Small, -7.5f, 18.5f, islandGroup); tools.Spawn(tools.w_Small, -2.5f, 18.5f, islandGroup);
        tools.Spawn(tools.w_Small, -7.5f, 19.5f, islandGroup); tools.Spawn(tools.w_Small, -2.5f, 19.5f, islandGroup);

        // Lookout Enemy (4.0 wide x 3.0 tall pocket!)
        tools.SpawnRandomEnemy(-5.0f, 17.85f, islandGroup);

        // Ice Roof Plank (6x1). Base = 20.0 -> Center Y = 20.5, Top = 21.0
        tools.Spawn(tools.i_Plank, -5.0f, 20.5f, islandGroup);

        // Peaked Wood Roof (Ramps + Center Triangle)
        tools.Spawn("Wooden Ramp", -6.5f, 21.5f, islandGroup, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Triangle, -5.0f, 21.525f, islandGroup);
        tools.Spawn("Wooden Ramp", -3.5f, 21.5f, islandGroup, rotationZ: 0f, flipX: false);


        // ======================================================================
        // 3. CENTER HOUSE & SIDE TABLE  (X: [-3.0, +10.0], Floor Y = 0.0)
        // ======================================================================
        GameObject centerGroup = CreateGroup("Center_House_And_Table", parent);

        // --- Two-Story Wooden House (X: [-3.0, 3.0], center = 0.0) ---
        tools.Spawn(tools.w_Plank, 0.0f, 0.5f, centerGroup);  // Low base deck, Y: [0, 1]

        // Floor 1 Pillars (1x6). Base = 1.0 -> Center Y = 4.0, Top = 7.0
        tools.Spawn(tools.w_Pillar, -2.5f, 4.0f, centerGroup);
        tools.Spawn(tools.w_Pillar, 2.5f, 4.0f, centerGroup);

        // Inside Floor 1: TNT (2x2) + Stone Boulder (1x1)
        tools.Spawn(tools.tnt, -0.5f, 2.0f, centerGroup); // X: [-1.5, 0.5], Y: [1, 3]
        tools.Spawn(tools.s_Boulder, 1.2f, 1.5f, centerGroup); // X: [ 0.7, 1.7], Y: [1, 2]

        // Floor 1 Deck (6x1). Base = 7.0 -> Center Y = 7.5, Top = 8.0
        tools.Spawn(tools.w_Plank, 0.0f, 7.5f, centerGroup);

        // Floor 2 Walls (3-high ice/wood stacks -> Y: [8.0, 11.0])
        tools.Spawn(tools.i_Small, -2.5f, 8.5f, centerGroup); tools.Spawn(tools.i_Small, 2.5f, 8.5f, centerGroup);
        tools.Spawn(tools.w_Small, -2.5f, 9.5f, centerGroup); tools.Spawn(tools.w_Small, 2.5f, 9.5f, centerGroup);
        tools.Spawn(tools.w_Small, -2.5f, 10.5f, centerGroup); tools.Spawn(tools.w_Small, 2.5f, 10.5f, centerGroup);

        // Floor 2 Enemy (4.0 wide x 3.0 tall pocket)
        tools.SpawnRandomEnemy(0.0f, 8.85f, centerGroup);

        // Roof Plank (6x1). Base = 11.0 -> Center Y = 11.5, Top = 12.0
        tools.Spawn(tools.w_Plank, 0.0f, 11.5f, centerGroup);

        // Flanking Ramps + Open-Top Roof Enemy (4.0-wide gap!)
        tools.Spawn("Wooden Ramp", -2.5f, 12.5f, centerGroup, rotationZ: 0f, flipX: true);
        tools.Spawn("Wooden Ramp", 2.5f, 12.5f, centerGroup, rotationZ: 0f, flipX: false);
        tools.SpawnRandomEnemy(0.0f, 12.85f, centerGroup);

        // --- Side Low Table (X: [4.0, 10.0], center = 7.0) ---
        tools.Spawn(tools.w_Small, 4.5f, 0.5f, centerGroup);
        tools.Spawn(tools.w_Small, 9.5f, 0.5f, centerGroup);
        tools.Spawn(tools.w_Plank, 7.0f, 1.5f, centerGroup);  // Y: [1, 2]

        // Table Big Enemy + Ramp
        tools.SpawnRandomEnemy(6.2f, 2.85f, centerGroup);     // X: [5.1, 7.3]
        tools.Spawn("Wooden Ramp", 9.0f, 2.5f, centerGroup, rotationZ: 0f, flipX: true);


        // ======================================================================
        // 4. RIGHT STEEP CLIFF, CRANE & HANGING CAGE  (X: [5.0, 19.5])
        // ======================================================================
        GameObject rightGroup = CreateGroup("Right_Cliff_And_Crane", parent);

        // Steep Right Rock Cliff (CLOCKWISE, flat top at Y = 16.0 from X = 11.5 to 18.5)
        var rightCliffPts = new StructureGeneratorWindow.TerrainPoint[]
        {
            new StructureGeneratorWindow.TerrainPoint(11.5f,  0.0f), // Bottom-Left
            new StructureGeneratorWindow.TerrainPoint(11.5f, 16.0f), // Top-Left
            new StructureGeneratorWindow.TerrainPoint(18.5f, 16.0f), // Top-Right
            new StructureGeneratorWindow.TerrainPoint(19.5f,  0.0f), // Bottom-Right
        };
        tools.SpawnTerrain("Right_Rock_Cliff", rightCliffPts, rightGroup);

        // Crane Base Blocks on top of cliff (Y: [16.0, 18.0])
        tools.Spawn("Stone Frame", 12.5f, 17.0f, rightGroup); // 2x2: X [11.5, 13.5]
        tools.Spawn(tools.w_SolidCrate, 14.5f, 17.0f, rightGroup); // 2x2: X [13.5, 15.5]
        tools.Spawn("Stone Frame", 16.5f, 17.0f, rightGroup); // 2x2: X [15.5, 17.5]

        // Crane Gantry Arms (Kinematic so they stay cantilevered cleanly out to the left!)
        GameObject craneRight = tools.Spawn(tools.w_Plank, 14.5f, 18.5f, rightGroup); // X: [11.5, 17.5]
        GameObject craneLeft = tools.Spawn(tools.w_Plank, 8.0f, 18.5f, rightGroup); // X: [ 5.0, 11.0]
        if (craneRight != null) craneRight.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        if (craneLeft != null) craneLeft.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

        // Crane Left Tip Beak & Center Peak
        tools.Spawn("Wooden Ramp", 5.5f, 19.5f, rightGroup, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Triangle, 14.5f, 19.525f, rightGroup);

        // --- Hanging Swinging Cage (X: [5.0, 11.0], Y: [10.5, 11.5] -> 7.5 clear above table!) ---
        GameObject cagePlank = tools.Spawn(tools.w_Plank, 8.0f, 11.0f, rightGroup);
        if (cagePlank != null)
        {
            Rigidbody2D cageRb = cagePlank.GetComponent<Rigidbody2D>();
            if (cageRb != null) cageRb.angularDamping = 3.0f;
        }

        // Cage Side Lips (1x1) + Enemy inside 4.0-wide pocket!
        tools.Spawn(tools.w_Small, 5.5f, 12.0f, rightGroup);  // X: [5, 6]
        tools.Spawn(tools.w_Small, 10.5f, 12.0f, rightGroup); // X: [10, 11]
        tools.SpawnRandomEnemy(8.0f, 12.35f, rightGroup);     // 0.9 clear each side

        // Prefab-Safe Crane Ropes (Scale-proof InverseTransformPoint to Kinematic craneLeft!)
        if (craneLeft != null && cagePlank != null)
        {
            Rigidbody2D craneRb = craneLeft.GetComponent<Rigidbody2D>();
            float[] ropeXs = { 5.5f, 10.5f };

            foreach (float worldX in ropeXs)
            {
                DistanceJoint2D rope = cagePlank.AddComponent<DistanceJoint2D>();
                rope.connectedBody = craneRb;
                rope.autoConfigureConnectedAnchor = false;
                rope.anchor = cagePlank.transform.InverseTransformPoint(new Vector3(worldX, 11.5f, 0f));
                rope.connectedAnchor = craneLeft.transform.InverseTransformPoint(new Vector3(worldX, 18.0f, 0f));
                rope.autoConfigureDistance = false;
                rope.distance = 6.5f;
                rope.maxDistanceOnly = true;

                // Visual Thread Thick cable (0.2x2 stretched to 6.5 units tall)
                GameObject cable = tools.Spawn("Thread Thick", worldX, 14.75f, rightGroup);
                if (cable != null)
                {
                    Vector3 cs = cable.transform.localScale;
                    cable.transform.localScale = new Vector3(cs.x, cs.y * 3.25f, cs.z);
                }
            }
        }
    }
}
#endif