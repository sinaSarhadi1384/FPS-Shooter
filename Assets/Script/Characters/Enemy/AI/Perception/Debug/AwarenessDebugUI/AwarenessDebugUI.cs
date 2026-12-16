
using UnityEngine;

[RequireComponent(typeof(Awareness))]
public class AwarenessDebugUI : MonoBehaviour
{
    private Awareness awareness;

    private GUIStyle labelStyle;
    private GUIStyle titleStyle;

    private bool stylesInitialized;

    private void Awake()
    {
        awareness = GetComponent<Awareness>();
    }

    private void OnGUI()
    {
        if (!stylesInitialized)
        {
            InitializeStyles();
            stylesInitialized = true;
        }

        GUILayout.BeginArea(new Rect(15f, 15f, 340f, 240f));

        GUI.Box(new Rect(0f, 0f, 340f, 240f), "");

        GUILayout.BeginVertical();

        GUILayout.Label("AWARENESS DEBUG", titleStyle);

        GUILayout.Space(10f);

        GUILayout.Label(
            $"Awareness: {awareness.AwarenessLevel:F1} / 100",
            labelStyle
        );

        GUILayout.HorizontalSlider(
            awareness.AwarenessLevel,
            0f,
            100f,
            GUILayout.Width(310f)
        );

        GUILayout.Space(8f);

        GUILayout.Label(
            $"Observation Strength: {awareness.ObservationStrength:F2}",
            labelStyle
        );

        GUILayout.HorizontalSlider(
            awareness.ObservationStrength,
            0f,
            1f,
            GUILayout.Width(310f)
        );

        GUILayout.Space(8f);

        GUILayout.Label(
            $"Visual Contact: {awareness.HasVisualContact}",
            labelStyle
        );

        GUILayout.Label(
            $"Player Identified: {awareness.IsPlayerIdentified}",
            labelStyle
        );

        GUILayout.Label(
            $"Last Known Position: {awareness.LastKnownVisualPosition}",
            labelStyle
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
