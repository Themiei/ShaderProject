using UnityEngine;
using UnityEngine.InputSystem;
using static ShadowMapRenderer;

public class SceneInteraction : MonoBehaviour
{
    [SerializeField] private LightObject[] lights;
    [SerializeField] private ShadowMapRenderer[] shadow;
    [SerializeField] private float rotateSpeed = 60f;
    private Key[] keys = new Key[] { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };
    private bool shadowsEnabled = true;
    private int selectedLight = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float yaw = 0;
        float pitch = 0;
        var kb = Keyboard.current;
        if (kb == null)
            return;
        for (int i = 0; i < Mathf.Min(lights.Length, keys.Length); i++)
        {
            if (kb[keys[i]].wasPressedThisFrame)
            {
                lights[i].gameObject.SetActive(!lights[i].gameObject.activeSelf);
            }
        }

        if (kb[Key.S].wasPressedThisFrame)
        {
            shadowsEnabled = !shadowsEnabled;
            foreach (var s in shadow)
            {
                s.enabled = shadowsEnabled;
            }
        }

        if (kb[Key.M].wasPressedThisFrame && shadow.Length > 0)
        {
            ShadowMode current = shadow[0].Mode;
            int mode = (int)current;
            int nextNode = (mode + 1) % System.Enum.GetNames(typeof(ShadowMode)).Length;
            foreach (var s in shadow)
            {
                s.Mode = (ShadowMode)nextNode;
            }
        }

        if (kb[Key.Tab].wasPressedThisFrame && lights.Length > 0)
        {
            selectedLight = (selectedLight + 1) % lights.Length;
        }

        if (kb[Key.LeftArrow].isPressed)
        {
            yaw = -1;
        } else if(kb[Key.RightArrow].isPressed)
        {
            yaw = 1;
        }

        if (kb[Key.UpArrow].isPressed)
        {
            pitch = 1;
        } else if(kb[Key.DownArrow].isPressed)
        {
            pitch = -1;
        }

        yaw *= rotateSpeed * Time.deltaTime;
        pitch *= rotateSpeed * Time.deltaTime;

        if(lights.Length > 0)
        {
            lights[selectedLight].transform.Rotate(Vector3.up, yaw, Space.World);
            lights[selectedLight].transform.Rotate(Vector3.right, pitch, Space.Self);
        }
    }

    void OnGUI()
    {
        float w = 260;
        int totalLines = lights.Length + 4;
        float h = 30 + totalLines * 20;
        float line = 0;
        float boxY = Screen.height - h - 10;

        GUI.Box(new Rect(10, boxY, w, h), "Controls");

        for (int i = 0; i < lights.Length; i++)
        {
            string marker = (i == selectedLight) ? "> " : "  ";
            bool on = lights[i].gameObject.activeSelf;
            GUI.Label(new Rect(20, boxY + 25 + line * 20, w - 20, 20),
                      $"{marker}{i + 1}: {lights[i].name} – {(on ? "ON" : "OFF")}");
            line++;
        }

        if(shadow.Length > 0)
        {
            GUI.Label(new Rect(20, boxY + 25 + line * 20, w - 20, 20), $"Shadow Mode: {shadow[0].Mode}");
            line++;
            GUI.Label(new Rect(20, boxY + 25 + line * 20, w - 20, 20), $"Shadows Enabled: {shadowsEnabled}");
            line++;
        }

        GUI.Label(new Rect(20, boxY + 25 + line * 20, w - 20, 20), "Tab: select   Arrows: rotate");
        line++;
        GUI.Label(new Rect(20, boxY + 25 + line * 20, w - 20, 20), "Right-drag: orbit   Scroll: zoom");

    }
}
