using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StatueSolidifier : MonoBehaviour
{
    [SerializeField] private float _fadeDuration = 2.0f;
    private List<Material> _allMaterials = new List<Material>();

    void Awake()
    {
        InitializeMaterials();
        SetAlpha(0f);
    }

    public void SetSolidImmediate()
    {
        StopAllCoroutines();

        if (_allMaterials == null || _allMaterials.Count == 0) InitializeMaterials();

        SetAlpha(1f);

        if (TryGetComponent<Collider>(out var col)) col.enabled = true;
    }

    public void InitializeMaterials()
    {
        if (_allMaterials == null) _allMaterials = new List<Material>();
        _allMaterials.Clear();

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        if (renderers == null) return;

        foreach (Renderer rend in renderers)
        {
            if (rend == null || rend.materials == null) continue;
            foreach (Material mat in rend.materials)
            {
                if (mat != null) _allMaterials.Add(mat);
            }
        }
    }

    private void SetAlpha(float alpha)
    {
        if (_allMaterials == null) return;
        foreach (Material mat in _allMaterials)
        {
            if (mat == null) continue;
            if (mat.HasProperty("_BaseColor"))
            {
                Color c = mat.GetColor("_BaseColor");
                mat.SetColor("_BaseColor", new Color(c.r, c.g, c.b, alpha));
            }
        }
    }

    public void StartSolidify()
    {
        StopAllCoroutines();
        StartCoroutine(SolidifyRoutine());
    }

    private IEnumerator SolidifyRoutine()
    {
        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            SetAlpha(Mathf.Lerp(0f, 1f, elapsed / _fadeDuration));
            yield return null;
        }
        SetSolidImmediate();
    }
}