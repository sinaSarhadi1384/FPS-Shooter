
using UnityEngine;

[RequireComponent(typeof(SoundAwareness))]
public class SoundAwarenessDebugUI : MonoBehaviour
{
    private SoundAwareness soundAwareness;

    private GUIStyle labelStyle;
    private GUIStyle titleStyle;

    private bool stylesInitialized;

    private void Awake()
    {
        soundAwareness = GetComponent<SoundAwareness>();
    }

    private void OnGUI()
    {
        if (!stylesInitialized)
        {
            InitializeStyles();
            stylesInitialized = true;
        }

        GUILayout.BeginArea(new Rect(15f, 265f, 340f, 160f));

        GUI.Box(new Rect(0f, 0f, 340f, 160f), "");

        GUILayout.BeginVertical();

        GUILayout.Label("SOUND AWARENESS DEBUG", titleStyle);

        GUILayout.Space(10f);

        GUILayout.Label(
            $"Last Sound Position: {soundAwareness.LastKnownSoundPosition:F2}",
            labelStyle
        );

        GUILayout.Label(
            $"Received Intensity: {soundAwareness.LastHeardSoundIntensity:F2}",
            labelStyle
        );

        GUILayout.HorizontalSlider(
            soundAwareness.LastHeardSoundIntensity,
            0f,
            20f,
            GUILayout.Width(310f)
        );

        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    private void InitializeStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            normal = { textColor = Color.white }
        };

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };
    }
}
