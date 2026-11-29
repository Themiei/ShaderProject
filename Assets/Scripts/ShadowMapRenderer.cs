using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShadowMapRenderer : MonoBehaviour
{
    [Header("Shadow Camera Coverage")]

    [SerializeField, Min(0.1f)]
    private float shadowSize = 20f;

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

    private static readonly int ShadowMapID = Shader.PropertyToID("_shadowMap");
    private static readonly int ShadowViewID = Shader.PropertyToID("_shadowView");
    private static readonly int ShadowSizeID = Shader.PropertyToID("_shadowSize");
    private static readonly int ShadowFlipYID = Shader.PropertyToID("_shadowFlipY");
    private static readonly int ShadowBiasID = Shader.PropertyToID("_shadowBias");
    private static readonly int ShadowNearFarID = Shader.PropertyToID("_shadowNearFar");
    private static readonly int ShadowCameraPosID = Shader.PropertyToID("_shadowCameraPosition");
    private static readonly int ShadowCameraForwardID = Shader.PropertyToID("_shadowCameraForward");
    private static readonly int ShadowsEnabledID = Shader.PropertyToID("_customShadowsEnabled");

    void OnEnable()
    {
        CreateShadowCamera();
        UpdateShadowCamera();
        PublishShadowData();

        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
    }

    void CreateShadowCamera()
    {
        int resolution = Mathf.Clamp(shadowMapResolution, 128, 4096);

        shadowMap = new RenderTexture(resolution, resolution, 24, RenderTextureFormat.RFloat)
        {
            name = "ShadowMap",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
            useMipMap = false,
            autoGenerateMips = false,
            antiAliasing = 1
        };

        shadowMap.Create();

        lightCameraObject = new GameObject("light Camera");
        lightCameraObject.transform.SetParent(transform, false);

        lightCamera = lightCameraObject.AddComponent<Camera>();

        lightCamera.enabled = true;
        lightCamera.orthographic = true;
        lightCamera.aspect = 1f;
        lightCamera.clearFlags = CameraClearFlags.SolidColor;
        lightCamera.backgroundColor = Color.white;
        lightCamera.targetTexture = shadowMap;
        lightCamera.cullingMask = shadowCasterLayers;
        lightCamera.depth = -100f;
        lightCamera.allowHDR = false;
        lightCamera.allowMSAA = false;
        lightCamera.useOcclusionCulling = false;

        UniversalAdditionalCameraData data = lightCamera.GetUniversalAdditionalCameraData();
        data.renderType = CameraRenderType.Base;
        data.renderShadows = false;
        data.renderPostProcessing = false;
        data.requiresColorTexture = false;
        data.requiresDepthTexture = false;
        data.SetRenderer(shadowRendererIndex);
    }

    Vector3 GetLightDirection()
    {
        return(transform.rotation * Vector3.down).normalized;

    }

    void UpdateShadowCamera()
    {
        if (lightCamera == null)
            return;

        lightCamera.transform.position = transform.position;
        lightCamera.transform.rotation = Quaternion.LookRotation(GetLightDirection());
        lightCamera.orthographic = true;
        lightCamera.aspect = 1f;
        lightCamera.orthographicSize = Mathf.Max(0.1f, shadowSize) * 0.5f;
        lightCamera.nearClipPlane = Mathf.Max(0.01f, nearClip);
        lightCamera.farClipPlane = Mathf.Max(shadowDepth, lightCamera.nearClipPlane + 0.1f);
        lightCamera.cullingMask = shadowCasterLayers;

    }

    void PublishShadowData()
    {
        if (lightCamera == null || shadowMap == null)
            return;

        Shader.SetGlobalTexture(ShadowMapID, shadowMap);
        Shader.SetGlobalMatrix(ShadowViewID, lightCamera.worldToCameraMatrix);
        Shader.SetGlobalFloat(ShadowSizeID, Mathf.Max(shadowSize, 0.1f));
        Shader.SetGlobalFloat(ShadowFlipYID, flipShadowUVY ? 1f : 0f);
        Shader.SetGlobalFloat(ShadowBiasID, shadowBias);

        Shader.SetGlobalVector(ShadowNearFarID, new Vector4(lightCamera.nearClipPlane, lightCamera.farClipPlane, 0f, 0f));
        Shader.SetGlobalVector(ShadowCameraPosID, lightCamera.transform.forward);
        Shader.SetGlobalVector(ShadowCameraForwardID, lightCamera.transform.forward);
    }

    void LateUpdate()
    {
        if (lightCamera == null)
            return;

        UpdateShadowCamera();
        PublishShadowData();
    }

    void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (lightCamera == null)
            return;

        if(camera == lightCamera)
        {
            UpdateShadowCamera();
            PublishShadowData();
            Shader.SetGlobalFloat(ShadowsEnabledID, 0f);
        }
        else
        {
            PublishShadowData();
        }
    }

    void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if(camera == lightCamera)
        {
            Shader.SetGlobalFloat(ShadowsEnabledID, 1f);
        }
    }

    void OnGUI()
    {
        if(showDebugTexture && shadowMap != null)
        {
            GUI.DrawTexture(new Rect(10, 10, 25, 256), shadowMap, ScaleMode.ScaleToFit, false);
        }
    }
}
