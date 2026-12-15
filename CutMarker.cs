using UnityEngine;

/// Вешается на каждую линию разреза (Collider с isTrigger).
public class CutMarker : MonoBehaviour
{
    public CuttableIngredient ingredient;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knife")) ingredient.MarkerHit(gameObject);
    }
}
