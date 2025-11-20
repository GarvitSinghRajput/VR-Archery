using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class RemoveShadowsMesh 
{

    [MenuItem("WebmobrilVR/RemoveShadows")]
    public static void RemoveMeshShadow()
    {
        MeshRenderer[] meshRenderers = GameObject.FindObjectsOfType<MeshRenderer>();
        foreach (var vRenderer in meshRenderers)
        {
            vRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        SkinnedMeshRenderer[] skinnedMeshRenderers = GameObject.FindObjectsOfType<SkinnedMeshRenderer>();
        foreach (var meshRenderer in skinnedMeshRenderers)
        {
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
    
}
