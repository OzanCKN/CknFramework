using Ckn.Framework.Core.Services;
using UnityEditor;
using UnityEngine;

namespace Ckn.Framework.Core.Editor;

/// <summary>
/// GameFlowManager servisinin Inspector üzerinden kontrolünü sağlayan özel editor.
/// Oyun durumu geçişlerini kolaylaştırır.
/// </summary>
[CustomEditor(typeof(GameFlowManager))]
public class GameFlowManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GameFlowManager manager = (GameFlowManager)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Oyun Durumu", manager.CurrentState.ToString());

        if (GUILayout.Button("Menüye Dön"))
            manager.ChangeState(GameState.Menu);
        if (GUILayout.Button("Oyun Başlat"))
            manager.ChangeState(GameState.Playing);
        if (GUILayout.Button("Duraklat"))
            manager.ChangeState(GameState.Paused);
        if (GUILayout.Button("Oyun Bitti"))
            manager.ChangeState(GameState.GameOver);
    }
}