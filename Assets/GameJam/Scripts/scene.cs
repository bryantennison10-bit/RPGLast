using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class scene : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SetupSceneLighting();
    }
    
    void SetupSceneLighting()
    {
        // Set up ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.5f, 0.5f); // Gray sky light
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f); // Gray equator
        RenderSettings.ambientGroundColor = new Color(0.3f, 0.3f, 0.3f); // Darker ground
        
        // Alternatively, use flat ambient light (simpler)
        // RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        // RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f);
        
        // Check if a Directional Light exists
        Light directionalLight = FindObjectOfType<Light>();
        
        if (directionalLight == null || directionalLight.type != LightType.Directional)
        {
            // Create a new Directional Light
            GameObject lightGO = new GameObject("Directional Light");
            directionalLight = lightGO.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
            
            // Set light properties for better visibility
            lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            directionalLight.color = Color.white;
            directionalLight.intensity = 1.5f; // Increased intensity
            directionalLight.shadows = LightShadows.Soft;
            
            Debug.Log("Directional Light created for the scene");
        }
        else
        {
            // If light exists, make sure it's properly configured
            directionalLight.intensity = Mathf.Max(directionalLight.intensity, 1.5f);
            directionalLight.color = Color.white;
            Debug.Log("Directional Light configured");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
