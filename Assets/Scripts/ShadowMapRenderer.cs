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

    [SerializeField, Min(0.1f)]
    private float nearClip = 0.1f;

    [SerializeField]
    private LayerMask shadowCasterLayers = ~0;

    [Header("URP Renderer")]

    [SerializeField, Min(0)]
    private int shadowRendererIndex = 0;

    [Header("Shadow Map")]

    [SerializeField, Range(128, 4096)]
    private int shadowMapResolution = 1024;

    [SerializeField, Range(0f, 0.02f)]
    private float shadowBias = 0.02f;

    [SerializeField]
    private bool flipShadowUVY = false;

    [Header("Debug")]

    [SerializeField]
    private bool showDebugTexture = true;

    [SerializeField]
    private bool showShadowGizmo = true;


    private Camera lightCamera;
    private GameObject lightCameraObject;
    private RenderTexture shadowMap;

}
