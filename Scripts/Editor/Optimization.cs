
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class OptimizeVegetation
{
    [MenuItem("Tools/Optimize Vegetation")]
    public static void Optimize()
    {
        MeshRenderer[] renderers =
            Object.FindObjectsByType<MeshRenderer>(
                FindObjectsSortMode.None);

        int count = 0;

        foreach (MeshRenderer renderer in renderers)
        {
            Transform current = renderer.transform;

            while (current != null)
            {
                string name = current.name.ToLower();

                if (name.Contains("nature_grass") ||
                    name.Contains("nature_flower"))
                {
                    Undo.RecordObject(renderer, "Optimize Vegetation");

                    renderer.shadowCastingMode =
                        ShadowCastingMode.Off;

                    PrefabUtility.RecordPrefabInstancePropertyModifications(
                        renderer);

                    count++;
                    break;
                }

                current = current.parent;
            }
        }

        Debug.Log("Optimized " + count + " vegetation renderers.");
    }
}
