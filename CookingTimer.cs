using TMPro;
using UnityEngine;

/// Таймер над кастрюлей. Идёт только на нужном нагреве, иначе ставится на паузу.
public class CookingTimer : MonoBehaviour
{
    public float duration = 10f;
    public HeatLevel requiredHeat = HeatLevel.Medium;
    public StoveKnob stove;
    public TMP_Text label;               // TextMeshPro в World Space над кастрюлей
    public RecipeManager recipe;

    float remaining;
    bool running;

    public void Begin() { remaining = duration; running = true; label.gameObject.SetActive(true); }

    void Update()
    {
        if (!running) return;
        if (stove.heat != requiredHeat) { label.text = "Пауза: нужен " + requiredHeat; return; }

        remaining -= Time.deltaTime;
        label.text = Mathf.CeilToInt(Mathf.Max(0, remaining)) + " с";
        if (remaining <= 0) { running = false; recipe.Advance(); }
    }
}
