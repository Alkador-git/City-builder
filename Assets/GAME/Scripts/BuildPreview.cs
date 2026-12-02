using UnityEngine;
using UnityEngine.Rendering;
// L'aperçu de la case visée : une plaque transparente qui suit la souris, verte si on peut construire, rouge sinon.
public class BuildPreview : MonoBehaviour
{
    [Header("Matériaux transparents")]
    [SerializeField] private Material _validMaterial;
    [SerializeField] private Material _invalidMaterial;
    private bool _isValid;
    private void Start()
    {
        // Rien n'est visé au lancement : on cache l'aperçu
        SetVisible(false);
        ApplyMaterial(_validMaterial);
        _isValid = true;
    }
    public void SetVisible(bool isVisible)
    {
        gameObject.SetActive(isVisible);
    }
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
    public void SetValid(bool isValid)
    {
        // On ne change les matériaux que si l'état change, pas à chaque image
        if (isValid == _isValid)
        {
            return;
        }
        _isValid = isValid;
        if (isValid)
        {
            ApplyMaterial(_validMaterial);
        }
        else
        {
            ApplyMaterial(_invalidMaterial);
        }
    }
    // Remplace tous les matériaux de l'aperçu par le matériau transparent
    private void ApplyMaterial(Material material)
    {
        foreach (Renderer meshRenderer in GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = new Material[meshRenderer.sharedMaterials.Length];
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = material;
            }
            meshRenderer.sharedMaterials = materials;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}