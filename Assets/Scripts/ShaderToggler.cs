using UnityEngine;
using UnityEngine.InputSystem;

public class ShaderToggler : MonoBehaviour
{
    [SerializeField] private GameObject[] shaderObjects;

    void Start()
    {

        shaderObjects = GameObject.FindGameObjectsWithTag("ShaderBasedTexturing");
    }
    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Debug.Log("off");
            ToggleShader(false);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Debug.Log("on");
            ToggleShader(true);
        }
    }

    void ToggleShader(bool state)
    {
        foreach (GameObject obj in shaderObjects)
        {
            Renderer rend = obj.GetComponent<Renderer>();

            if (rend == null)
                continue;

            foreach (Material mat in rend.materials)
            {
                if (state)
                    mat.EnableKeyword("_BOOLEAN");
                else
                    mat.DisableKeyword("_BOOLEAN");
            }
        }
    }
}