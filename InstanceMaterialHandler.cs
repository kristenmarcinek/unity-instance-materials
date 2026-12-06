using UnityEngine;

public class InstanceMaterialHandler : MonoBehaviour
{
    private void Awake()
    {
        // Find all renderers present in child GameObjects
        // If material attached to root/parent, change GetComponentsInChildren to simply GetComponent
        foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
        {
            // Find all the shared materials (materials used on more than one GameObject) of this object
            Material[] sharedMaterials = renderer.sharedMaterials;
            // Create array for new materials with the same length of elemetns as sharedMaterials[]
            Material[] instanceMaterials = new Material[sharedMaterials.Length];

            // Iterate through each material found
            for (int materialIndex = 0; materialIndex < sharedMaterials.Length; materialIndex++)
            {
                Material sharedMaterial = sharedMaterials[materialIndex];
                if (sharedMaterial != null)
                {
                    // Instantiate a new version of the shared material and place it in the instanceMaterials array
                    instanceMaterials[materialIndex] = Instantiate(sharedMaterial);
                    instanceMaterials[materialIndex].name = sharedMaterial.name + " (Instance)";
                }
            }
            
            // Set the materials of each of this GameObject's renderers to the instance materials
            renderer.materials = instanceMaterials;
        }
    }
}
