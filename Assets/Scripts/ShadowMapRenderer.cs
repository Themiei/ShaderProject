using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShadowMapRenderer : MonoBehaviour
{
    [Header("Shadow Camera Coverage")]

    [SerializeField, Min(0.1f)]
    private float shadowSIze = 20f;

    [SerializeField, Min(0.1f)]
    private float shadowDepth = 40f;
}
