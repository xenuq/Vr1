using UnityEngine;

/// Продукт с линиями разреза. Нож (тег "Knife") должен пройти через все точки.
/// Продукту нужен XRGrabInteractable; на каждой линии — Collider с isTrigger.
public class CuttableIngredient : MonoBehaviour
{
    public GameObject[] cutMarkers;       // красные линии на продукте
    public GameObject preparedVersion;    // нарезанный вариант (префаб)
    public RecipeManager recipe;

    int hits;

    void OnEnable() { hits = 0; foreach (var m in cutMarkers) m.SetActive(true); }

    /// Вызывать из триггера на каждой линии (OnTriggerEnter с ножом).
    public void MarkerHit(GameObject marker)
    {
        if (!marker.activeSelf) return;
        marker.SetActive(false);
        if (++hits < cutMarkers.Length) return;

        Instantiate(preparedVersion, transform.position, transform.rotation);
        Destroy(gameObject);
        recipe.Advance();
    }
}
