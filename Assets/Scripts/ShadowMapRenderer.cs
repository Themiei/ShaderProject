using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class ShadowMapRenderer : MonoBehaviour
{
    public const int MaxShadows = 4;

    [Header("Shadow Slot")]
    [SerializeField, Range(0, MaxShadows - 1)]
    private int shadowSlot = 0;
    public int ShadowSlot => shadowSlot;

    static readonly Matrix4x4[] shadowViews = new Matrix4x4[MaxShadows];
    static readonly Vector4[] shadowCamPoss = new Vector4[MaxShadows];
    static readonly Vector4[] shadowCamFwds = new Vector4[MaxShadows];
    static readonly Vector4[] shadowNearFars = new Vector4[MaxShadows];
    static readonly Vector4[] shadowSettingss = new Vector4[MaxShadows];
    static readonly Vector4[] shadowTexelSizes = new Vector4[MaxShadows];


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
    public const int ShadowResolution = 2048;

    [SerializeField, Range(0f, 0.02f)]
    private float shadowBias = 0.02f;

    [SerializeField]
    private bool flipShadowUVY = false;

    [Header("Debug")]

    [SerializeField]
    private bool showDebugTexture = true;

    [SerializeField]
    private bool showShadowGizmo = true;

    public ShadowMode Mode { get => shadowMode; set => shadowMode = value; }

    static RenderTexture shadowArray;

    public enum ShadowMode 
    { 
        Hard = 0, 
        PCF = 1, 
        PCSS = 2 
    }

    [SerializeField] 
    private ShadowMode shadowMode = ShadowMode.PCF;

    [SerializeField, Range(1, 4)]
    private int pcfRadius = 2;          

    [SerializeField, Range(0.5f, 4f)]
    private float pcfSpread = 1f;       

    [SerializeField, Range(0f, 0.3f)]
    private float pcssLightSize = 0.05f;    

    [SerializeField, Range(2f, 32f)]
    private float pcssSearchTexels = 12f;   

    [SerializeField, Range(2f, 32f)]
    private float pcssMaxTexels = 16f;
    static int activeCount;

    private Camera lightCamera;
    private GameObject lightCameraObject;
    private RenderTexture shadowMap;

    private static readonly int CurrentCamPosID = Shader.PropertyToID("_shadowCameraPosition");
    private static readonly int CurrentCamFwdID = Shader.PropertyToID("_shadowCameraForward");
    private static readonly int CurrentNearFarID = Shader.PropertyToID("_shadowNearFar");
    private static readonly int PcfRadiusID = Shader.PropertyToID("_shadowPcfRadius");
    private static readonly int PcfSpreadID = Shader.PropertyToID("_shadowPcfSpread");
    private static readonly int ShadowModeID = Shader.PropertyToID("_shadowMode");
    private static readonly int PcssLightSizeID = Shader.PropertyToID("_pcssLightSize");
    private static readonly int PcssSearchID = Shader.PropertyToID("_pcssSearchTexels");
    private static readonly int PcssMaxID = Shader.PropertyToID("_pcssMaxTexels");

    private static readonly int ShadowViewsID = Shader.PropertyToID("_shadowViews");
    private static readonly int ShadowCamPositionsID = Shader.PropertyToID("_shadowCamPositions");
    private static readonly int ShadowCamForwardsID = Shader.PropertyToID("_shadowCamForwards");
    private static readonly int ShadowSettingsArrID = Shader.PropertyToID("_shadowSettingsArr");
    private static readonly int ShadowTexelSizesID = Shader.PropertyToID("_shadowTexelSizes");
    private static readonly int ShadowNearFarsID = Shader.PropertyToID("_shadowNearFars");
    private static readonly int ShadowMapArrayID = Shader.PropertyToID("_shadowMapArray");

    void OnEnable()
    {
        CreateShadowCamera();
        UpdateShadowCamera();
        EnsureShadowArray();
        PublishShadowData();
        activeCount++;
        RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;

    }

    public void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if(camera == lightCamera)
        {
            Graphics.CopyTexture(shadowMap, 0, 0, shadowArray, shadowSlot, 0);
        }

    }
    static void EnsureShadowArray()
    {
        if(shadowArray == null)
        {
            shadowArray = new RenderTexture(ShadowResolution, ShadowResolution, 0, RenderTextureFormat.RFloat)
            {
                name = "ShadowMapArray",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                useMipMap = false,
                autoGenerateMips = false,
                antiAliasing = 1,
                dimension = UnityEngine.Rendering.TextureDimension.Tex2DArray,
                volumeDepth = MaxShadows
            };
            shadowArray.Create();
        }
    }

    void CreateShadowCamera()
    {
        int resolution = Mathf.Clamp(ShadowResolution, 128, 4096);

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

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
        shadowSettingss[shadowSlot] = Vector4.zero;
        Shader.SetGlobalVectorArray(ShadowSettingsArrID, shadowSettingss);

        if (lightCameraObject != null)
        {
            lightCamera.targetTexture = null;
            DestroyImmediate(lightCameraObject);
        }

        if (shadowMap != null)
        {
            shadowMap.Release();
            Destroy(shadowMap);
        }

        shadowMap = null;
        lightCameraObject = null;
        lightCamera = null;

        activeCount--;
        if(activeCount == 0)
        {
            if (shadowArray != null)
            {
                shadowArray.Release();
                Destroy(shadowArray);
                shadowArray = null;
            }
        }


    }
    void PublishShadowData()
    {
        if (lightCamera == null || shadowMap == null)
            return;
        shadowViews[shadowSlot] = lightCamera.worldToCameraMatrix;
        shadowCamPoss[shadowSlot] = lightCamera.transform.position;
        shadowCamFwds[shadowSlot] = lightCamera.transform.forward;
        shadowNearFars[shadowSlot] = new Vector4(lightCamera.nearClipPlane, lightCamera.farClipPlane, 0f, 0f);
        shadowTexelSizes[shadowSlot] = new Vector4(1f / shadowMap.width, 1f / shadowMap.height, shadowMap.width, shadowMap.height);
        shadowSettingss[shadowSlot] = new Vector4(Mathf.Max(shadowSize, 0.1f), shadowBias, flipShadowUVY ? 1f : 0f, 1f);

        Shader.SetGlobalMatrixArray(ShadowViewsID, shadowViews);
        Shader.SetGlobalVectorArray(ShadowCamPositionsID, shadowCamPoss);
        Shader.SetGlobalVectorArray(ShadowCamForwardsID, shadowCamFwds);
        Shader.SetGlobalVectorArray(ShadowNearFarsID, shadowNearFars);
        Shader.SetGlobalVectorArray(ShadowSettingsArrID, shadowSettingss);
        Shader.SetGlobalVectorArray(ShadowTexelSizesID, shadowTexelSizes);
        Shader.SetGlobalTexture(ShadowMapArrayID, shadowArray);



        if (shadowSlot == 0)
        {
            Shader.SetGlobalFloat(PcfRadiusID, pcfRadius);
            Shader.SetGlobalFloat(PcfSpreadID, pcfSpread);
            Shader.SetGlobalFloat(ShadowModeID, (float)shadowMode);
            Shader.SetGlobalFloat(PcssLightSizeID, pcssLightSize);
            Shader.SetGlobalFloat(PcssSearchID, pcssSearchTexels);
            Shader.SetGlobalFloat(PcssMaxID, pcssMaxTexels);
        }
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

        if (camera == lightCamera)
        {
            UpdateShadowCamera();
            
            Shader.SetGlobalVector(CurrentCamPosID, lightCamera.transform.position);
            Shader.SetGlobalVector(CurrentCamFwdID, lightCamera.transform.forward);
            Shader.SetGlobalVector(CurrentNearFarID, new Vector4(lightCamera.nearClipPlane, lightCamera.farClipPlane, 0f, 0f));
        }
        PublishShadowData();
    }

    

    void OnGUI()
    {
        if(showDebugTexture && shadowMap != null)
        {
            GUI.DrawTexture(new Rect(10 + shadowSlot * 266, 10, 256, 256), shadowMap, ScaleMode.ScaleToFit, false);
        }
    }
}
