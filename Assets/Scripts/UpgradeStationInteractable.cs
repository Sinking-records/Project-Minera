using UnityEngine;

public class UpgradeStationInteractable : Interactable
{
    [SerializeField] private UpgradeStation upgradeStation;
    [SerializeField] private UpgradeStationUI upgradeUI;

    protected override void Interact()
    {
        if (upgradeStation == null ||
            upgradeUI == null)
        {
            Debug.LogWarning(
                "Upgrade station references are missing."
            );

            return;
        }

        upgradeUI.Open(upgradeStation);
    }
}