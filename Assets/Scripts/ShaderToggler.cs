using UnityEngine;

public class ShaderToggler : MonoBehaviour
{
    [SerializeField] private GameObject[] shaderObjects;

    void Start()
    {

        shaderObjects = GameObject.FindGameObjectsWithTag("ShaderBasedTexturing");
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ToggleShader(false);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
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
                    mat.EnableKeyword("Boolean");
                else
                    mat.DisableKeyword("Boolean");
            }
        }
    }
}