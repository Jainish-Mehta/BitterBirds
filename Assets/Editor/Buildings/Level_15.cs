#if UNITY_EDITOR
using UnityEngine;

public class Level_15 : StructureBlueprint
{
    public override string Name => "Level_15";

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
        // 1. FAR-LEFT BARREL & TNT STACK  (X: [-12.0, -10.0], Floor Y = 0.0)
        // ======================================================================
        GameObject farLeftStack = CreateGroup("FarLeft_Barrel_TNT", parent);

        tools.Spawn(tools.w_SolidCrate, -11.0f, 1.0f, farLeftStack); // X: [-12, -10], Y: [0, 2]
        tools.Spawn(tools.tnt, -11.0f, 3.0f, farLeftStack); // X: [-12, -10], Y: [2, 4]


        // ======================================================================
        // 2. LEFT LOWER BARN  (X: [-7.0, +7.0], Floor Y = 0.0 to 8.5)
        // ======================================================================
        GameObject leftLowerBarn = CreateGroup("Left_Lower_Barn", parent);

        // Outer sloped barn roofs (1x1)
        tools.Spawn("Wooden Ramp", -6.5f, 0.5f, leftLowerBarn, rotationZ: 0f, flipX: true);
        tools.Spawn("Wooden Ramp", 6.5f, 0.5f, leftLowerBarn, rotationZ: 0f, flipX: false);

        // Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0
        tools.Spawn(tools.w_Pillar, -5.5f, 3.0f, leftLowerBarn); // X: [-6, -5]
        tools.Spawn(tools.w_Pillar, -0.5f, 3.0f, leftLowerBarn); // X: [-1,  0]
        tools.Spawn(tools.w_Pillar, 0.5f, 3.0f, leftLowerBarn); // X: [ 0,  1]
        tools.Spawn(tools.w_Pillar, 5.5f, 3.0f, leftLowerBarn); // X: [ 5,  6]

        // Left Bay ([-5, -1], 4.0 wide): Enemy (cow replacement) + Pink Balloon
        tools.SpawnRandomEnemy(-3.0f, 0.85f, leftLowerBarn);     // 0.9 clear each side
        tools.Spawn("Balloon Pink", -3.0f, 4.5f, leftLowerBarn);

        // Right Bay ([1, 5], 4.0 wide): Enemy (cow replacement) + Yellow Balloon
        tools.SpawnRandomEnemy(3.0f, 0.85f, leftLowerBarn);      // 0.9 clear each side
        tools.Spawn("Balloon Yellow", 3.0f, 4.5f, leftLowerBarn);

        // Lower Barn Deck (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, -3.0f, 6.5f, leftLowerBarn);  // X: [-6, 0]
        tools.Spawn(tools.w_Plank, 3.0f, 6.5f, leftLowerBarn);  // X: [ 0, 6]

        // 3 Hay Bales (1x1) + Bunny Enemy on top of Lower Barn Deck
        tools.Spawn(tools.w_Boulder, -4.5f, 7.5f, leftLowerBarn);
        tools.Spawn(tools.w_Boulder, -2.0f, 7.5f, leftLowerBarn);
        tools.Spawn(tools.w_Boulder, 0.5f, 7.5f, leftLowerBarn);
        tools.SpawnRandomEnemy(3.5f, 7.85f, leftLowerBarn);          // X: [2.4, 4.6]
        tools.Spawn(tools.w_Triangle, 5.4f, 7.525f, leftLowerBarn);  // X: [4.875, 5.925]


        // ======================================================================
        // 3. FLOATING UPPER BARN  (Place your floating grass island top at Y = 14.0, X: [-6.5, +6.5])
        // ======================================================================
        GameObject upperBarn = CreateGroup("Floating_Upper_Barn", parent);

        // Left Porch Enemy (bunny pig)
        tools.SpawnRandomEnemy(-4.0f, 14.85f, upperBarn);        // X: [-5.1, -2.9]

        // Center Barn Pillars (1x6). Base = 14.0 -> Center Y = 17.0, Top = 20.0
        tools.Spawn(tools.w_Pillar, -1.5f, 17.0f, upperBarn);    // X: [-2, -1]
        tools.Spawn(tools.w_Pillar, 3.5f, 17.0f, upperBarn);    // X: [ 3,  4]

        // Inside Center Barn ([-1, 3], 4.0 wide): TNT (2x2) + Stove (s_Boulder 1x1)
        tools.Spawn(tools.tnt, 0.5f, 15.0f, upperBarn);    // X: [-0.5, 1.5], Y: [14, 16]
        tools.Spawn(tools.s_Boulder, 2.3f, 14.5f, upperBarn);    // X: [ 1.8, 2.8], Y: [14, 15]

        // Right Porch Hay Bale + Sloped Ramp
        tools.Spawn(tools.w_Boulder, 5.0f, 14.5f, upperBarn);    // X: [4.5, 5.5]
        tools.Spawn("Wooden Ramp", 6.0f, 14.5f, upperBarn, rotationZ: 0f, flipX: false); // X: [5.5, 6.5]

        // Upper Barn Floor Deck (6x1). Base = 20.0 -> Center Y = 20.5, Top = 21.0
        tools.Spawn(tools.w_Plank, 1.0f, 20.5f, upperBarn);      // X: [-2, 4]

        // Loft Walls (3x w_Small stacked -> Y: [21.0, 24.0]) + Top Pig (4.0 wide x 3.0 tall!)
        tools.Spawn(tools.w_Small, -1.5f, 21.5f, upperBarn); tools.Spawn(tools.w_Small, 3.5f, 21.5f, upperBarn);
        tools.Spawn(tools.w_Small, -1.5f, 22.5f, upperBarn); tools.Spawn(tools.w_Small, 3.5f, 22.5f, upperBarn);
        tools.Spawn(tools.w_Small, -1.5f, 23.5f, upperBarn); tools.Spawn(tools.w_Small, 3.5f, 23.5f, upperBarn);
        tools.SpawnRandomEnemy(1.0f, 21.85f, upperBarn);         // 0.9 clear each side, 1.3 headroom!

        // Loft Roof Plank (6x1). Base = 24.0 -> Center Y = 24.5, Top = 25.0
        tools.Spawn(tools.w_Plank, 1.0f, 24.5f, upperBarn);      // X: [-2, 4]

        // Peaked Barn Roof (Ramps + Center Triangle)
        tools.Spawn("Wooden Ramp", -0.5f, 25.5f, upperBarn, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_Triangle, 1.0f, 25.525f, upperBarn);
        tools.Spawn("Wooden Ramp", 2.5f, 25.5f, upperBarn, rotationZ: 0f, flipX: false);


        // ======================================================================
        // 4. RIGHT BARN: STEPPED FARM SHED  (X: [8.5, 22.5], Floor Y = 0.0)
        // ======================================================================
        GameObject rightBarn = CreateGroup("Right_Farm_Shed", parent);

        // Outer sloped barn roofs (1x1)
        tools.Spawn("Wooden Ramp", 9.0f, 0.5f, rightBarn, rotationZ: 0f, flipX: true);
        tools.Spawn("Wooden Ramp", 22.0f, 0.5f, rightBarn, rotationZ: 0f, flipX: false);

        // Floor 1 Pillars (1x6). Base = 0.0 -> Center Y = 3.0, Top = 6.0
        tools.Spawn(tools.w_Pillar, 10.0f, 3.0f, rightBarn); // X: [ 9.5, 10.5]
        tools.Spawn(tools.w_Pillar, 15.0f, 3.0f, rightBarn); // X: [14.5, 15.5]
        tools.Spawn(tools.w_Pillar, 16.0f, 3.0f, rightBarn); // X: [15.5, 16.5]
        tools.Spawn(tools.w_Pillar, 21.0f, 3.0f, rightBarn); // X: [20.5, 21.5]

        // Ground Bays (each 4.0 wide): Enemies (cow replacements)
        tools.SpawnRandomEnemy(12.5f, 0.85f, rightBarn);
        tools.SpawnRandomEnemy(18.5f, 0.85f, rightBarn);

        // Floor 1 Deck (6x1). Base = 6.0 -> Center Y = 6.5, Top = 7.0
        tools.Spawn(tools.w_Plank, 12.5f, 6.5f, rightBarn);  // X: [ 9.5, 15.5]
        tools.Spawn(tools.w_Plank, 18.5f, 6.5f, rightBarn);  // X: [15.5, 21.5]

        // Tier 2 Left Porch: Sloped Ramp + Barrel (2x2) + Duck (1x1)!
        tools.Spawn("Wooden Ramp", 10.0f, 7.5f, rightBarn, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.w_SolidCrate, 12.5f, 8.0f, rightBarn); // X: [11.5, 13.5], Y: [7, 9]
        tools.Spawn("Duck", 12.5f, 9.5f, rightBarn); // X: [12.0, 13.0], Y: [9, 10]

        // Tier 2 Right Chamber (Y: 7.0 to 13.0): Pillars + Enemy (cow replacement)
        tools.Spawn(tools.w_Pillar, 16.0f, 10.0f, rightBarn);
        tools.Spawn(tools.w_Pillar, 21.0f, 10.0f, rightBarn);
        tools.SpawnRandomEnemy(18.5f, 7.85f, rightBarn);         // 0.9 clear each side

        // Tier 2 Roof Deck (6x1). Base = 13.0 -> Center Y = 13.5, Top = 14.0
        tools.Spawn(tools.w_Plank, 18.5f, 13.5f, rightBarn);     // X: [15.5, 21.5]

        // Tier 3 Loft Walls (3x w_Small stacked -> Y: [14.0, 17.0]) + Pig
        tools.Spawn(tools.w_Small, 16.0f, 14.5f, rightBarn); tools.Spawn(tools.w_Small, 21.0f, 14.5f, rightBarn);
        tools.Spawn(tools.w_Small, 16.0f, 15.5f, rightBarn); tools.Spawn(tools.w_Small, 21.0f, 15.5f, rightBarn);
        tools.Spawn(tools.w_Small, 16.0f, 16.5f, rightBarn); tools.Spawn(tools.w_Small, 21.0f, 16.5f, rightBarn);
        tools.SpawnRandomEnemy(18.5f, 14.85f, rightBarn);        // 0.9 clear each side, 1.3 headroom!

        // Loft Roof Plank (6x1). Base = 17.0 -> Center Y = 17.5, Top = 18.0
        tools.Spawn(tools.w_Plank, 18.5f, 17.5f, rightBarn);     // X: [15.5, 21.5]

        // Top Peak: TNT (2x2) + Flanking Wooden Ramps + Triangle!
        tools.Spawn("Wooden Ramp", 16.5f, 18.5f, rightBarn, rotationZ: 0f, flipX: true);
        tools.Spawn(tools.tnt, 18.5f, 19.0f, rightBarn);  // X: [17.5, 19.5], Y: [18, 20]
        tools.Spawn("Wooden Ramp", 20.5f, 18.5f, rightBarn, rotationZ: 0f, flipX: false);
        tools.Spawn(tools.w_Triangle, 18.5f, 20.525f, rightBarn);


        // ======================================================================
        // 5. FAR-RIGHT BARREL & EGG  (X: [24.0, 26.0], Floor Y = 0.0)
        // ======================================================================
        GameObject farRightStack = CreateGroup("FarRight_Barrel_Egg", parent);

        tools.Spawn(tools.w_SolidCrate, 25.0f, 1.0f, farRightStack); // X: [24, 26], Y: [0, 2]
        tools.Spawn(tools.w_Boulder, 25.0f, 2.5f, farRightStack); // X: [24.5, 25.5], Y: [2, 3]
    }
}
#endif