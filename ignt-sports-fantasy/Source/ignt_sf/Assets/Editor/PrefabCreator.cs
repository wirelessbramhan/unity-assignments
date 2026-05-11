using UnityEngine;
using UnityEditor;

namespace com.krafton.fantasysports
{
    public class PrefabCreator : MonoBehaviour
    {
        [MenuItem("GameObject/UI/UI", false, 10)]
        static void CreateCustomGameObject(MenuCommand menuCommand)
        {
            // Create a custom game object
            GameObject prefab = Resources.Load("New Folder/_------------UI-----------_") as GameObject;
            GameObject go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            // Ensure it gets reparented if this was a context click (otherwise does nothing)
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            // Register the creation in the undo system
            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
            Selection.activeObject = go;
        }
    }
}
