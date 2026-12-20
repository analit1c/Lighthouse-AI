#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

internal static class ZombieGameplayAnimatorBuilder
{
    private const string AnimationFbxPath = "Assets/Zombie/Animations/ZombieAnimations.fbx";
    private const string ControllerPath = "Assets/_Project/Prefabs/Zombies/ZombieGameplayAnimator.controller";
    private const string PrefabPath = "Assets/_Project/Prefabs/Zombies/ZombieEnemy.prefab";

    [MenuItem("Tools/Zombie/Build Gameplay Animator And Assign Prefab")]
    private static void BuildAndAssign()
    {
        var clips = AssetDatabase.LoadAllAssetsAtPath(AnimationFbxPath).OfType<AnimationClip>().ToArray();
        AnimationClip Find(string name) => clips.FirstOrDefault(clip => clip.name == name);
        var idle = Find("ZombieRig|Idle");
        var walk = Find("ZombieRig|WalkFWD");
        var attack1 = Find("ZombieRig|Attack1");
        var attack2 = Find("ZombieRig|Attack2");
        var damage = Find("ZombieRig|TakeDamage");
        if (idle == null || walk == null || attack1 == null || attack2 == null || damage == null)
        {
            Debug.LogError("Zombie Animator setup failed: one or more imported clips are missing.");
            return;
        }

        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Attack1", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Attack2", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("TakeDamage", AnimatorControllerParameterType.Trigger);

        var machine = controller.layers[0].stateMachine;
        var tree = new BlendTree
        {
            name = "Zombie Locomotion",
            blendType = BlendTreeType.Simple1D,
            blendParameter = "MoveSpeed",
            useAutomaticThresholds = false,
            hideFlags = HideFlags.HideInHierarchy
        };
        AssetDatabase.AddObjectToAsset(tree, controller);
        tree.AddChild(idle, 0f);
        tree.AddChild(walk, 1f);

        var locomotion = machine.AddState("Locomotion", new Vector3(220f, 120f));
        locomotion.motion = tree;
        machine.defaultState = locomotion;
        AddOneShot(machine, locomotion, "Attack1", attack1, 480f, 40f);
        AddOneShot(machine, locomotion, "Attack2", attack2, 480f, 120f);
        AddOneShot(machine, locomotion, "TakeDamage", damage, 480f, 200f);
        EditorUtility.SetDirty(controller);

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var animator = root.GetComponentInChildren<Animator>(true);
            if (animator == null) throw new System.InvalidOperationException("ZombieEnemy has no child Animator.");
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("ZombieGameplayAnimator created and assigned. Locomotion uses a MoveSpeed Blend Tree; root motion is disabled.");
    }

    private static void AddOneShot(AnimatorStateMachine machine, AnimatorState locomotion, string trigger, AnimationClip clip, float x, float y)
    {
        var state = machine.AddState(trigger, new Vector3(x, y));
        state.motion = clip;
        var enter = machine.AddAnyStateTransition(state);
        enter.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        enter.hasExitTime = false;
        enter.duration = .08f;
        enter.canTransitionToSelf = false;

        var exit = state.AddTransition(locomotion);
        exit.hasExitTime = true;
        exit.exitTime = .95f;
        exit.duration = .12f;
        exit.interruptionSource = TransitionInterruptionSource.None;
    }
}
#endif