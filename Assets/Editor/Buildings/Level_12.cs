#if UNITY_EDITOR
using UnityEngine;

public class Level_12 : StructureBlueprint
{
    public override string Name => "Level_12";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // ======================================================================
        // 1. FRONT RAMP & GROUND GUARD (Y = 0 to 1.0)
        // ======================================================================
        // Ramp at X = -10.0 facing right
        tools.Spawn("Wooden Ramp", -10.0f, 0.5f, parent, rotationZ: 0f, flipX: true);

        // Ground Guard Pig
        tools.SpawnRandomEnemy(-11.5f, 0.8f, parent);


        // ======================================================================
        // 2. UNBREAKABLE 12-UNIT FOUNDATION (Y = 0 to 3.0)
        // ======================================================================
        // 6 Base Crates (2x2) spanning seamlessly from X = -6.0 to X = 6.0! Top = 2.0
        tools.Spawn(tools.s_Crate, -5.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, -3.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, -1.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 1.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 3.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 5.0f, 1.0f, parent);

        // Lower Planks (6x1). Meeting seamlessly at X = 0.0. Top = 3.0
        tools.Spawn(tools.s_Plank, -3.0f, 2.5f, parent);
        tools.Spawn(tools.s_Plank, 3.0f, 2.5f, parent);


        // ======================================================================
        // 3. FIRST FLOOR: 4 PILLARS (Center Seam 100% Supported!) - Y = 3.0 to 9.0
        // ======================================================================
        tools.Spawn(tools.s_Pillar, -5.5f, 6.0f, parent); // Outer Left
        tools.Spawn(tools.w_Pillar, -0.5f, 6.0f, parent); // Inner Left
        tools.Spawn(tools.w_Pillar, 0.5f, 6.0f, parent); // Inner Right
        tools.Spawn(tools.s_Pillar, 5.5f, 6.0f, parent); // Outer Right

        // Left Guard Pig (Safe 4-unit gap from -5.0 to -1.0)
        tools.SpawnRandomEnemy(-3.0f, 3.8f, parent);

        // Right Guard Pig (Safe 4-unit gap from 1.0 to 5.0)
        tools.SpawnRandomEnemy(3.0f, 3.8f, parent);


        // ======================================================================
        // 4. SECOND FLOOR DECK (Y = 9.0 to 10.0)
        // ======================================================================
        // 100% supported at both ends! Top = 10.0
        tools.Spawn(tools.w_Plank, -3.0f, 9.5f, parent);
        tools.Spawn(tools.w_Plank, 3.0f, 9.5f, parent);


        // ======================================================================
        // 5. FLAT TIER 3 PLATFORM: FRAMES & TNT (Y = 10.0 to 12.0)
        // ======================================================================
        // Left Stone Frame (2x2). Spans -3.0 to -1.0. Top = 12.0
        tools.Spawn("Stone Frame", -2.0f, 11.0f, parent);

        // Center TNT (2x2). Spans -1.0 to 1.0. Top = 12.0
        tools.Spawn(tools.tnt, 0.0f, 11.0f, parent);

        // Right Stone Frame (2x2). Spans 1.0 to 3.0. Top = 12.0
        tools.Spawn("Stone Frame", 2.0f, 11.0f, parent);

        // Upper Roof Plank (6x1). Spans -3.0 to 3.0! Rests on all 3! Top = 13.0
        tools.Spawn(tools.s_Plank, 0.0f, 12.5f, parent);


        // ======================================================================
        // 6. ROOFTOP: THE KING PIG (Cleaned up! No overlapping!)
        // ======================================================================
        // The King Pig gets the center all to himself!
        tools.SpawnRandomEnemy(0.0f, 13.8f, parent);

        // Roof Spire Triangles pushed to the absolute edges (X = -2.5 and 2.5)
        tools.Spawn(tools.s_Triangle, -2.5f, 13.525f, parent);
        tools.Spawn(tools.s_Triangle, 2.5f, 13.525f, parent);

        // --- MOVED PROPS TO THE GRASS SO THEY DON'T CROWD THE ROOF ---
        // Secret Golden Chest on the far right of the castle!
        tools.Spawn("Chest", 8.0f, 1.0f, parent); // Assuming 2x2, Y center = 1.0

        // Rubber duck sitting safely near the ramp
        tools.Spawn("Duck", -13.25f, 0.5f, parent);


        // ======================================================================
        // 7. SAFE WIND GEYSER (Cleanly separated at X = -8.0)
        // ======================================================================
        GameObject windVent = new GameObject("Wind_Updraft_Geyser");
        windVent.transform.parent = parent.transform;

        windVent.transform.position = new Vector2(-8.0f, 6.0f);

        BoxCollider2D col = windVent.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.usedByEffector = true;
        // Make the tunnel slightly thicker to catch fast objects!
        col.size = new Vector2(3.5f, 12.0f);

        AreaEffector2D effector = windVent.AddComponent<AreaEffector2D>();
        effector.forceAngle = 90f;

        // --- THE FIX: CATCH HIGH-SPEED BIRDS! ---
        // Increase the lifting force significantly
        effector.forceMagnitude = 60f;

        // Add Damping. This acts like a wall of air that instantly slows down 
        // the bird's horizontal speed, forcing it to get sucked upward!
        effector.linearDamping = 5f; // <--- CHANGED FROM 'drag' TO 'linearDamping'
    }
}
#endif