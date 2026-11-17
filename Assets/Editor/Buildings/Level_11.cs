#if UNITY_EDITOR
using UnityEngine;

public class Level_11 : StructureBlueprint
{
    public override string Name => "Level_11";

    public override void Build(StructureGeneratorWindow tools, GameObject parent)
    {
        // 1. FRONT RAMP & GROUND GUARD
        tools.Spawn("Wooden Ramp", -6.0f, 0.5f, parent, rotationZ: 0f, flipX: true);
        tools.SpawnRandomEnemy(-3.5f, 0.8f, parent);

        // 2. GROUND BUNKER
        tools.Spawn(tools.s_Crate, 0.0f, 1.0f, parent);
        tools.Spawn(tools.s_Crate, 3.0f, 1.0f, parent);
        tools.Spawn(tools.w_Plank, 1.5f, 2.5f, parent);
        tools.Spawn(tools.w_Pillar, -1.0f, 6.0f, parent);
        tools.Spawn(tools.w_Pillar, 4.0f, 6.0f, parent);
        tools.Spawn(tools.tnt, 1.5f, 4.0f, parent);
        tools.Spawn("Chest", 1.5f, 5.5f, parent);
        tools.Spawn(tools.s_Plank, 1.5f, 9.5f, parent);

        // 3. STONE ANCHOR FRAMES
        tools.Spawn("Stone Frame", -0.75f, 11.0f, parent);
        tools.Spawn("Stone Frame", 3.75f, 11.0f, parent);
        tools.SpawnRandomEnemy(1.5f, 10.8f, parent);

        // 4. SUSPENDED SKY PLANK
        GameObject skyPlank = tools.Spawn(tools.w_Plank, 1.5f, 14.5f, parent);
        Rigidbody2D plankRb = skyPlank.GetComponent<Rigidbody2D>();
        if (plankRb != null)
        {
            plankRb.angularDamping = 3.0f;
            plankRb.mass = 1.5f;
        }

        tools.SpawnRandomEnemy(1.5f, 15.8f, parent);
        tools.Spawn("Duck", 0.0f, 15.5f, parent);

        // 5. TOP BALLOONS
        tools.AttachBalloon("Balloon Pink", "Thread Normal", skyPlank, xOffset: -2.25f);
        tools.AttachBalloon("Balloon Yellow", "Thread Normal", skyPlank, xOffset: 2.25f);

        // ======================================================================
        // 6. PREFAB-SAFE INVISIBLE ANCHORS (MOVES WITH THE PREFAB EVERYWHERE!)
        // ======================================================================
        // Create Left Invisible Anchor
        GameObject anchorLeft = new GameObject("Anchor_Left");
        anchorLeft.transform.parent = parent.transform;
        anchorLeft.transform.position = new Vector2(-0.75f, 12.0f);
        Rigidbody2D rbLeft = anchorLeft.AddComponent<Rigidbody2D>();
        rbLeft.bodyType = RigidbodyType2D.Kinematic; // Never falls, never moves!

        // Create Right Invisible Anchor
        GameObject anchorRight = new GameObject("Anchor_Right");
        anchorRight.transform.parent = parent.transform;
        anchorRight.transform.position = new Vector2(3.75f, 12.0f);
        Rigidbody2D rbRight = anchorRight.AddComponent<Rigidbody2D>();
        rbRight.bodyType = RigidbodyType2D.Kinematic; // Never falls, never moves!

        // --- Left Rope ---
        DistanceJoint2D tetherLeft = skyPlank.AddComponent<DistanceJoint2D>();
        tetherLeft.connectedBody = rbLeft; // CONNECTED TO OUR LOCAL PREFAB CHILD!
        tetherLeft.autoConfigureConnectedAnchor = false;
        tetherLeft.anchor = skyPlank.transform.InverseTransformPoint(new Vector3(-0.75f, 14.0f, 0));
        tetherLeft.connectedAnchor = Vector2.zero; // Dead center of the anchor
        tetherLeft.autoConfigureDistance = false;
        tetherLeft.distance = 2.0f;
        tetherLeft.maxDistanceOnly = true;

        // --- Right Rope ---
        DistanceJoint2D tetherRight = skyPlank.AddComponent<DistanceJoint2D>();
        tetherRight.connectedBody = rbRight; // CONNECTED TO OUR LOCAL PREFAB CHILD!
        tetherRight.autoConfigureConnectedAnchor = false;
        tetherRight.anchor = skyPlank.transform.InverseTransformPoint(new Vector3(3.75f, 14.0f, 0));
        tetherRight.connectedAnchor = Vector2.zero; // Dead center of the anchor
        tetherRight.autoConfigureDistance = false;
        tetherRight.distance = 2.0f;
        tetherRight.maxDistanceOnly = true;
    }
}
#endif