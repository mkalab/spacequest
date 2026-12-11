using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class FlashWhite : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private Material defaultMaterial;
    private Material whiteMaterial;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultMaterial = spriteRenderer.material;

        // Load by Addressables
        Addressables.LoadAssetAsync<Material>("Materials/mWhite").Completed += OnMaterialLoaded;
    }

    private void OnMaterialLoaded(AsyncOperationHandle<Material> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            whiteMaterial = handle.Result;
            Debug.Log("Material loaded: " + whiteMaterial.name);
        }
        else
        {
            Debug.LogError("Failed to load material!");
        }
    }

    public void Flash()
    {
        if (whiteMaterial == null) return;

        spriteRenderer.material = whiteMaterial;
        Invoke(nameof(ResetDefaultMaterial),0.2f);
    }

    // IEnumerator ResetMaterial()
    // {
    //     yield return new WaitForSeconds(0.2f);
    //     spriteRenderer.material = defaultMaterial;
    // }

    public void ResetDefaultMaterial()
    {
        spriteRenderer.material = defaultMaterial;
    }
}
