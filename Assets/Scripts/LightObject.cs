using UnityEditor;
using UnityEngine;
using System.Collections.Generic;


using System.IO;
using NUnit.Framework;
[ExecuteInEditMode]
public class LightObject : MonoBehaviour
{
    [ContextMenu("Format Materials", false)]
    void FormatMaterials()
    {
        var assets = AssetDatabase.FindAssetGUIDs("", new string[] { materialFolder });

        mat.Clear();

        foreach(GUID guid in assets)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Directory.Exists(path))
                continue;

            Material obj = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (!obj)
                continue;

            mat.Add(obj);
        }
    }
    


    [SerializeField] Vector3 direction = new Vector3(0, -1, 0);
    [SerializeField] Color lightColor;
    [SerializeField] float smoothness;
    [SerializeField] Type type;
    [SerializeField][UnityEngine.Range(0f, 10f)] private float intensity;
    [SerializeField] private Vector3 attenuation = new Vector3(1f, 0.09f, 0.032f);
    [SerializeField] private float spotLightCutOff;
    [SerializeField] private float spotLightInnerCutOff;
    [SerializeField] private string materialFolder;

    [SerializeField]
    private List<Material> mat = new();
    public enum Type
    {
        DIRECTIONAL = 0,
        POINT = 1,
        SPOT = 2
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        direction = transform.rotation * new Vector3(0, -1, 0);
        direction = direction.normalized;

        SendToShader();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 1);
        Gizmos.DrawRay(transform.position, direction * 10.0f);
    }

    private void SendToShader()
    {
        foreach(Material m in mat)
        {
            m.SetVector("_lightPosition", transform.position);
            m.SetVector("_lightDirection", direction);
            m.SetColor("_lightColor", lightColor);
            m.SetFloat("_smoothness", smoothness);
            m.SetInteger("_lightType", (int)type);
            m.SetFloat("_lightIntensity", intensity);
            m.SetVector("_attenuation", attenuation);
            m.SetFloat("_spotLightCutOff", spotLightCutOff);
            m.SetFloat("_spotLightInnerCutOff", spotLightInnerCutOff);
        }
      
    }
}
