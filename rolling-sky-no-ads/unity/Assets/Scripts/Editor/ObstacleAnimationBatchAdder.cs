using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ObstacleAnimationBatchAdder : EditorWindow
{
    private string basePath = "Assets/Resources/Classic1471/Prefabs/";
    private bool addController = true;
    private bool setAutonomousFalse = true;
    private bool setBaseVelocityToOne = true;

    // Your exact list of obstacles
    private static readonly List<string> ObstacleNames = new List<string>
    {
        "TetrisDownOneLine01", "TetrisDownOneLine02", "TetrisDownOneLine03", "TetrisDownOneLine04",
        "TetrisDownOneLine05", "TetrisDownOneLine06", "TetrisDownOneLine07", "TetrisDownOneLine08",
        "OneBlockInToOffD", "OneBlockInToOff", "OneBlockOffToInD", "EnemyRotateFourBlock",
        "EnemyRetroSnaker01", "EnemyRetroSnaker02", "EnemySnakerWallRight", "EnemySnakerWallLeft",
        "EnemySnakerFrontMove", "EnemySnakerCoiled01", "EnemySnakerLeftMove", "EnemySnakerRightMove",
        "EnemyVerticalCannon", "EnemyJumpFromR1", "EnemyJumpFromL1", "EnemyJumpFromL2",
        "EnemyJumpFromR2", "EnemyLeaningGeneralCube3", "EnemyLeaningRiser", "EnemyMiracle",
        "EnemyLeaningTower", "EnemyCollapseTower", "EnemyTower", "EnemyFallHammerL", "EnemyFallHammerR",
        "EnemyTombstone", "EnemyGhost", "EnemyGhostL", "EnemyGhostR", "EnemyWitchSoup",
        "EnemySkeletonHand", "EnemySkeletonL", "EnemySkeletonR", "EnemySkeleton1", "EnemySkeleton2",
        "EnemyGhostFormation1", "EnemyGhostFormation2", "EnemyBatSwarm", "EnemyPumpkinLantern",
        "EnemyDoorOpen", "EnemyDoorClose", "EnemyUFO", "EnemyChrisCard_Tree", "EnemyChrisCard_Snowman",
        "EnemyChrisCard_Spirit", "EnemyChrisCard_GingerbreadMan", "EnemyChrisCard_Reindeer",
        "EnemyChrisCard_Environmental", "EnemyChrisCard_SantaClaus", "ChristmasTreeTo3D", "SnowManTo3D",
        "ChristmasManTo3D", "CakeManTo3D", "ChristmasManRoller", "JingleDoorSafe", "ChristmasMan3D",
        "SnowMan3D", "CakeManToLeft", "CakeManToRight", "GiftBallnoon", "Fireworks", "RotateChristmasTree",
        "EnemyPanda", "EnemyPendulumL", "EnemyPendulumR", "EnemyStakesL", "EnemyStakesR",
        "EnemyExtendTile1", "EnemyExtendTile2", "EnemyExtendTile3", "EnemyExtendTile4", "EnemyExtendFictitious",
        "EnemyDestroy1Left", "EnemyDestroy1Right", "EnemyDestroy2Left", "EnemyDestroy2Right", "EnemyBee",
        "SuperJumper", "EnemyGamePad", "EnemyPlane", "EnemyDestroy3", "EnemyCube1", "EnemyCube3",
        "EnemyCube3Pillar", "EnemyCube4", "EnemyCube5", "EnemyCube6", "EnemyCube9", "EnemyHalfround",
        "TurnTile", "EnemyLv20RollerLeft", "EnemyLv20Rollerright", "EnemyLevel23TileDown", "EnemyPoker1",
        "EnemyPoker2Left", "EnemyPoker2Right", "EnemyPoker3Left", "EnemyPoker3Right", "EnemySuccessiveJump",
        "EnemyMagicDove", "EnemyPoker1Lean", "EnemyPokerTree", "EnemyPokerTreeSlider", "EnemyTileWhite",
        "EnemyTileBlack", "EnemyUmbrellaLeft", "EnemyUmbrellaRight", "EnemyPokerDoor", "EnemyBigJoker",
        "EnemySmallJoker", "EnemySoldierLeft", "EnemySoldierRight", "PickDownLv25Cube", "PickDownLv25Cube1",
        "EnemyLv25Brigde", "SimulationJumpTitle", "EnemyLv25Sound", "EnemyLv25SoundLeft", "EnemyLv25SoundRight",
        "EnemyLv25AirEye", "EnemyLv25Sound3", "EnemyLv25CocountTree", "EnemyLv25XiaoBianLeft", "EnemyLv25XiaoBianRight",
        "EnemyLv25Tape", "EnemyLv25CubeLive", "EnemyLv25CubeDie", "EnemyLv25MoveDici", "EnemyLv25DownLightning",
        "EnemyLv25Gyroscope", "SuperJumperFictitious", "EnemyLv25Spring", "BackwardQueryLv26shunyiStart",
        "BackwardQueryLv26shunyiEnd", "EnemyLv26Door", "EnemyLv26Pillars1", "EnemyLv26Pillars2", "EnemyLv26God1",
        "EnemyLv26God2", "EnemyLv26FirePlace", "EnemyLv26Castle", "EnemyLv26Dici", "EnemyLv26DaDiShuLife",
        "EnemyLv26DaDiShuDie", "EnemyLv26Owl", "EnemyLv26Tree", "EnemyLv34Snow", "EnemyLv28Wall", "EnemyLv28Wall2",
        "BeanLv28BouncePlate", "BeanLv28BasketballStandsLeft", "BeanLv28BasketballStandsRight", "BeanLv28BasketballStandsCenter",
        "EnemyLv28BlackPlayer", "EnemyLv28PlayerLeft", "EnemyLv28PlayerRight", "EnemyLv28HatPlayer", "EnemyLv28Tyre",
        "EnemyLv28Doors", "EnemyLv28Doors2", "EnemyLv28NetDie", "EnemySimulationDie", "BeanLv28Button", "BeanJump10Tile",
        "BeanBack6Tile", "EnemyLv30MoveAfterTile", "EnemyLv30MoveBeforeTile", "BeanLv32StartReverse", "BeanLv32EndReverse",
        "EnemyLv32HorizontalLever", "EnemyLv32VerticalLever", "EnemyLv32Door", "EnemyLv32AirWheel", "EnemyLv32LightLeft",
        "EnemyLv32LightRight", "EnemyLv32Cannon", "EnemyLv34BigCane", "EnemyLv34Tree1", "EnemyLv37Forward1Tile",
        "EnemyLv37Forward2Tile", "EnemyLv37Forward3Tile", "EnemyLv37Forward4Tile", "EnemyLv37Forward5Tile",
        "EnemyLv37Frisbee", "EnemyLv37Pan", "EnemyLv37Sound", "EnemyLv37RobotLeft", "EnemyLv37RobotRight", "EnemyLv37Door",
        "EnemyLv37KeyboardLeft", "EnemyLv37KeyboardRight", "EnemyLv37Gear", "EnemyLv40PyramidBack", "EnemyLv40PyramidLeft",
        "EnemyLv40PyramidRight", "EnemyLv40Bug", "EnemyLv40Door", "EnemyLv40Column1", "EnemyLv40Column2", "EnemyLv40Eye",
        "EnemyLv40BackTriangle", "EnemyLv40Triangle", "EnemyLv40Snake", "EnemyLv40LeftWall", "EnemyLv40RightWall",
        "EnemyLv40_5TileLeft", "EnemyLv40_5TileRight", "EnemyLv40_4TileLeft", "EnemyLv40_4TileRight", "EnemyLv40_3TileLeft",
        "EnemyLv40_3TileRight", "EnemyLv40_2TileLeft", "EnemyLv40_2TileRight", "BeanLv40ShowButton", "BeanLv40HideButton",
        "EnemyLv40_CrossLeft", "EnemyLv40_CrossRight", "EnemyLv30Frankenstein", "EnemyLv30Corpse", "EnemyLv30WitchRight",
        "EnemyLv30SpiderDie", "EnemyLv30SpiderLife", "EnemyLv30Pumpkin", "EnemyLv30Tombstone", "EnemyLv30Vampire",
        "EnemyLv30Pumpkin2", "EnemyLv30Door", "EnemyLv30Vampire2", "EnemyLv30WitchLeft", "BeanLv30Cobweb",
        "EnemyLv42ThreeGlass", "EnemyLv42Column", "EnemyLv42Rise", "EnemyLv42FieryRings", "EnemyLv42PendulumLeft",
        "EnemyLv42PendulumRight", "EnemyLv42MonocycleRight", "EnemyLv42MonocycleLeft", "EnemyLv42ClownUp",
        "BeanLv42ClownDown", "EnemyLv42TrojanLeft", "EnemyLv42TrojanRight", "EnemyLv42Door", "SimulationAirKillBall",
        "EnemyLv42Circle", "Enemy_807_Level69_mofang", "Enemy_808_Level69_yanjing", "Enemy_809_Level69_banyuanL", "Enemy_810_Level69_banyuanR"
    };

    [MenuItem("Tools/Obstacle Animation Batch Adder")]
    public static void ShowWindow()
    {
        GetWindow<ObstacleAnimationBatchAdder>("Batch Adder");
    }

    private void OnGUI()
    {
        GUILayout.Label("Batch Apply ObstacleAnimationController", EditorStyles.boldLabel);
        GUILayout.Space(10);

        basePath = EditorGUILayout.TextField("Prefab Base Path:", basePath);
        GUILayout.Space(10);

        addController = EditorGUILayout.Toggle("Add ObstacleAnimationController", addController);
        setAutonomousFalse = EditorGUILayout.Toggle("Set autonomousMode = false", setAutonomousFalse);
        setBaseVelocityToOne = EditorGUILayout.Toggle("Set baseVelocity = 1f", setBaseVelocityToOne);

        GUILayout.Space(20);
        if (GUILayout.Button("APPLY TO ALL " + ObstacleNames.Count + " OBSTACLES", GUILayout.Height(40)))
        {
            ApplyBatch();
        }
    }

    private void ApplyBatch()
    {
        int successCount = 0;
        int skippedCount = 0;

        EditorUtility.DisplayProgressBar("Processing Obstacles", "Starting...", 0f);

        for (int i = 0; i < ObstacleNames.Count; i++)
        {
            string name = ObstacleNames[i];
            string path = basePath + name + ".prefab";

            EditorUtility.DisplayProgressBar("Processing Obstacles", "Processing: " + name, (float)i / ObstacleNames.Count);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning("BatchAdder: Could not find prefab at " + path);
                skippedCount++;
                continue;
            }

            // In Unity 2017, we must instantiate, modify, and replace
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            bool modified = false;

            // Find all Animation components in the prefab hierarchy
            Animation[] animations = instance.GetComponentsInChildren<Animation>(true);

            foreach (Animation anim in animations)
            {
                // Only apply to objects that actually have an Animation component
                ObstacleAnimationController controller = anim.GetComponent<ObstacleAnimationController>();

                if (addController && controller == null)
                {
                    controller = anim.gameObject.AddComponent<ObstacleAnimationController>();
                    modified = true;
                }

                if (controller != null)
                {
                    if (setAutonomousFalse)
                    {
                        controller.autonomousMode = false;
                        modified = true;
                    }
                    if (setBaseVelocityToOne)
                    {
                        controller.baseVelocity = 1f;
                        controller.syncWithLevelSpeed = true;
                        modified = true;
                    }
                }
            }

            if (modified)
            {
                // Save changes back to the prefab
                PrefabUtility.ReplacePrefab(instance, prefab, ReplacePrefabOptions.ConnectToPrefab);
                successCount++;
            }
            else
            {
                skippedCount++;
            }

            DestroyImmediate(instance);
        }

        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(string.Format("BatchAdder: Finished! Modified {0} prefabs. Skipped {1} (no Animation component or already configured).", successCount, skippedCount));
    }
}