using UnityEngine;

public class Core : MonoBehaviour
{
    public Health HealthCompo { get; private set; }

    [SerializeField] private IngameUI _ingameUi;
    private void Awake()
    {
        HealthCompo = GetComponent<Health>();
    }

    private void Start()
    {
        HealthCompo.ResetHealth();
    }
    public void IncreaseHealth()
    {
        if (HealthCompo.CurrentHealth >= 4) return;

        HealthCompo.ResetHealth(true);
        _ingameUi.HpIconChange(-2);
    }
}
