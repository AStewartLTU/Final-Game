using UnityEngine;

public class OnyxBarrierItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        OnyxBarrier barrier =
            other.GetComponentInParent<OnyxBarrier>();

        if (barrier == null)
        {
            return;
        }

        bool upgraded = barrier.UpgradeBarrier();

        if (upgraded)
        {
            Debug.Log("Onyx Barrier Upgrade collected!");

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound(
                    AudioManager.Instance.upgradePickupSound
                );
            }

            Destroy(gameObject);
        }
    }
}