using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField] float restoreAngle = 70f;
    [SerializeField] float addIntensity = 3f;

    [SerializeField] private AudioClip _audioClip;

    [SerializeField] private AudioSource _audioSource;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // The flashlight is a child of the Player, so search the children.
            FlashLightSystem flashlight = other.GetComponentInChildren<FlashLightSystem>();
            if (flashlight == null)
            {
                return;
            }
            flashlight.RestoreLightAngle(restoreAngle);
            flashlight.AddLightIntensity(addIntensity);

            _audioSource.clip + _audioClip;
            _audioSource.Play();

            Destroy(gameObject);
        }
    }
}
