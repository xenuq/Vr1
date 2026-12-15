using UnityEngine;

/// Зона кастрюли: принимает продукты и воду. Ингредиентам задать тег и поле id.
public class PotZone : MonoBehaviour
{
    public RecipeManager recipe;
    public string expectedIngredient = "prepared_carrot";   // что нужно на текущем шаге
    public string errorMessage = "Сначала нарежь продукт";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(expectedIngredient)) { Destroy(other.gameObject); recipe.Advance(); }
        else recipe.Fail(errorMessage);
    }
}
