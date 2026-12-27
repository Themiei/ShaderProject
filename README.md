# Custom Shaders and Lighting

A Unity rendering project where the lighting, shadows and stylised shading are written by hand in HLSL rather than using Unity's built-in lighting. Made for my shader programming module at Nanyang Polytechnic (Oct – Dec 2026).

<!-- Add a screenshot or GIF of the scene here, e.g. ![Scene](Docs/scene.png) -->

## Features

- **Custom lighting system.** A light manager sends up to several directional, point and spot lights to the shaders each frame, with range, attenuation and spot-light cone settings.
- **Shadow mapping from scratch.** Each light renders its own depth map at 2048 × 2048, with up to 4 shadow-casting lights. There are three filtering modes you can switch between at runtime: hard shadows, PCF (soft edges) and PCSS (softness that grows with distance from the caster).
- **Toon shader** (`CustomShaderV2`), with:
  - Cel-shaded lighting with specular highlights
  - Normal mapping
  - SDF face shadows, which follow the head's direction for anime-style faces
  - Rim lighting
  - An outline pass
- **Grass.** Blades are placed procedurally, drawn with GPU instancing, and sway in the wind with adjustable direction, strength and speed.
- **Dithering post-process.** It reduces colours to a set number of levels with pixelation, plus an optional two-colour palette mode.
- **Orbit camera** and an on-screen controls panel.

## Controls

| Action | Input |
| --- | --- |
| Orbit the camera | Hold right mouse button and drag |
| Zoom | Mouse scroll wheel |
| Turn lights on or off | 1, 2, 3, 4 |
| Select a light | Tab |
| Rotate the selected light | Arrow keys |
| Shadows on or off | S |
| Change shadow mode (Hard, PCF, PCSS) | M |

## Running the project

1. Install **Unity 6000.3.22f1** (Unity 6) through Unity Hub.
2. Clone this repository and open the folder in Unity Hub.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Code layout

| File | Role |
| --- | --- |
| `Assets/Shaders/CustomShaderV2.shader` | Main lit toon shader |
| `Assets/Shaders/ShadowDepth.shader` | Writes depth for each light's shadow map |
| `Assets/Shaders/GrassShader.shader` | Instanced, wind-animated grass |
| `Assets/Shaders/DitheringAttempt.shader` | Dithering and pixelation post-process |
| `Assets/Shaders/RGBAssignmentShader.shader` | Earlier lit shader |
| `Assets/Scripts/LightManager.cs`, `LightObject.cs` | Gather the scene's lights and send them to the shaders |
| `Assets/Scripts/ShadowMapRenderer.cs` | Renders the shadow maps and handles filtering modes |
| `Assets/Scripts/FaceDirectionDriver.cs` | Sends the head's direction to the face SDF shading |
| `Assets/Scripts/GrassSpawner.cs` | Places the grass blades |
| `Assets/Scripts/OrbitCamera.cs`, `SceneInteraction.cs` | Camera and keyboard controls |

## Built with

Unity 6, Universal Render Pipeline, HLSL, C# and the Input System.
