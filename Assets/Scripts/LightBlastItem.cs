
using UnityEngine;

public class LightBlastItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        LightBlast lightBlast =
            other.GetComponentInParent<LightBlast>();

        if (lightBlast == null)
        {
            return;
        }

        bool upgraded = lightBlast.UpgradeFireRate();

        if (upgraded)
        {
            Debug.Log("Light Blast Upgrade collected!");

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(150);
            }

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
