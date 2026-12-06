
using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class LightManager : MonoBehaviour
{

    public static readonly List<LightObject> All = LightObject.All;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SendToShader();
    }

    void SendToShader()
    {
        const int MaxLights = 4;
        const int MaxShadows = 4;
        Vector4[] lightPos = new Vector4[MaxLights];
        Vector4[] lightDir = new Vector4[MaxLights];
        Vector4[] lightColor = new Vector4[MaxLights];
        Vector4[] attenuations = new Vector4[MaxLights];
        Vector4[] spots = new Vector4[MaxLights];

        List<LightObject> sorted = new List<LightObject>(LightObject.All);
        sorted.Sort((a, b) => Key(a).CompareTo(Key(b)));
        int count = Mathf.Min(sorted.Count, MaxLights);

        for (int i = 0; i < count; i++)
        {
            LightObject light = sorted[i];
            Vector3 position = light.transform.position;
            Vector3 direction = light.Direction;

            //light pos alpha is type
            lightPos[i] = new Vector4(position.x, position.y, position.z, (float)light.Type);
            //light dir alpha is range
            lightDir[i] = new Vector4(direction.x, direction.y, direction.z, light.LightRange);
            lightColor[i] = light.FinalColor;
            attenuations[i] = new Vector4(light.Attenuation.x, light.Attenuation.y, light.Attenuation.z, 0);
            //spot light params: x = cutoff, y = inner cutoff, z = shadow slot + 1, w = unused
            spots[i] = new Vector4(light.SpotLightCutOff, light.SpotLightInnerCutOff, light.ShadowSlot, 0);


        }

        Shader.SetGlobalFloat("_customLightCount", count);
        Shader.SetGlobalVectorArray("_lightPositions", lightPos);
        Shader.SetGlobalVectorArray("_lightDirections", lightDir);
        Shader.SetGlobalVectorArray("_lightColors", lightColor);
        Shader.SetGlobalVectorArray("_lightAttenuations", attenuations);
        Shader.SetGlobalVectorArray("_spotLightParams", spots);

    }

    int Key(LightObject light)
    {
        return light.ShadowSlot == 0 ? 99 : light.ShadowSlot;
    }
}

