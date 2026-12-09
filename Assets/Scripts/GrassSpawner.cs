using Unity.VisualScripting;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class GrassSpawner : MonoBehaviour
{
    [SerializeField] Material GrassMaterial;
    [SerializeField] Mesh bladeMesh;
    [SerializeField] int count;
    [SerializeField] Vector2 heightRange;
    [SerializeField] Vector2 widthRange;
    [SerializeField] int seed;

    Matrix4x4[] matrices;
    Bounds bounds;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void GenerateBlades()   
    {
        if (count <= 0) { matrices = null; return; }

        var rng = new System.Random(seed);

        matrices = new Matrix4x4[count];
        bounds = new Bounds(transform.position, Vector3.zero);

        for (int i = 0; i < count; i++)
        {
            
            float x = (float)rng.NextDouble() - 0.5f;
            float y = (float)rng.NextDouble() - 0.5f;

            
            Vector3 groundPoint = transform.TransformPoint(new Vector3(x, y, 0f));

            
            float height = Mathf.Lerp(heightRange.x, heightRange.y, (float)rng.NextDouble());
            float width = Mathf.Lerp(widthRange.x, widthRange.y, (float)rng.NextDouble());

            
            Vector3 position = groundPoint + Vector3.up * (height * 0.5f);

            
            Quaternion rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f);

            matrices[i] = Matrix4x4.TRS(position, rotation, new Vector3(width, height, 1f));

            bounds.Encapsulate(groundPoint);
        }

        bounds.Expand(new Vector3(1f, heightRange.y * 2f, 1f));
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.hasChanged)
        {
            GenerateBlades();
            transform.hasChanged = false;
        }

        
        if (matrices == null || GrassMaterial == null || bladeMesh == null) 
            return;


        RenderParams rp = new RenderParams(GrassMaterial)
        {
            worldBounds = bounds,                       
            layer = gameObject.layer,                         
            shadowCastingMode = ShadowCastingMode.Off   
        };

        
        Graphics.RenderMeshInstanced(rp, bladeMesh, 0, matrices);
    }

    void OnEnable()
    {
        GenerateBlades();

    }

    void OnValidate()
    {
        GenerateBlades();
    }
}
