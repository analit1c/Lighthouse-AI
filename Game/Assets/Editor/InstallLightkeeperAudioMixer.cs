using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public static class InstallLightkeeperAudioMixer
{
    private const string ScenePath = "Assets/Scenes/MainMenu.unity";
    private const string MixerPath = "Assets/Audio/LightkeeperAudioMixer.mixer";

    [MenuItem("LIGHTKEEPER/Audio/Install Mixer Controller")]
    public static void Install()
    {
        AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);

        if (mixer == null)
        {
            Debug.LogError("LIGHTKEEPER: Audio mixer asset not found.");
            return;
        }

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        LightkeeperAudioMixerController controller =
            Object.FindFirstObjectByType<LightkeeperAudioMixerController>();

        if (controller == null)
        {
            GameObject manager = new GameObject("LightkeeperAudioMixerController");
            controller = manager.AddComponent<LightkeeperAudioMixerController>();
        }

        SerializedObject serializedController = new SerializedObject(controller);
        serializedController.FindProperty("audioMixer").objectReferenceValue = mixer;
        serializedController.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("LIGHTKEEPER: Mixer controller installed and mixer assigned.");
    }
}
