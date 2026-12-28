using UnityEngine;

public class PoleSoundOnce : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private bool played;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (played || !other.CompareTag("Player")) return;

        played = true;
        AudioManager.Instance.PlaySfx(clip);
    }
}