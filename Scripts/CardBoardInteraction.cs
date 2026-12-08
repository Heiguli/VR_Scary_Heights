
using UnityEngine;

public class CardboardInteraction : MonoBehaviour
{
    public ForcePush twistStone;
    public GameObject crystal;
    public GameObject victoryText;
    public AudioSource completionSound;

    public float interactionDistance = 3f;
    public float crystalDwellTime = 2f;
    public float rockDwellTime = 1.5f;

    private float rockTimer = 0f;
    private float dwellTimer = 0f;

    private bool rockActivated = false;
    private bool completed = false;

    void Update()
    {
#if UNITY_ANDROID && !UNITY_EDITOR

        Camera cam = Camera.main;

        if (cam == null)
            return;

        Ray ray = new Ray(
            cam.transform.position,
            cam.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            // Rock interaction
            ForcePush rock =
                hit.collider.GetComponentInParent<ForcePush>();

            if (rock != null && rock == twistStone)
            {
                rockTimer += Time.deltaTime;

                if (rockTimer >= rockDwellTime && !rockActivated)
                {
                    rockActivated = true;
                    rock.Interact();
                }
            }
            else
            {
                rockTimer = 0f;
                rockActivated = false;
            }

            // Crystal interaction
            if (!completed && crystal != null &&
                (hit.collider.gameObject == crystal ||
                hit.collider.transform.IsChildOf(crystal.transform)))
            {
                dwellTimer += Time.deltaTime;

                if (dwellTimer >= crystalDwellTime)
                    CompleteExperience();
            }
            else
            {
                dwellTimer = 0f;
            }
        }
        else
        {
            rockTimer = 0f;
            dwellTimer = 0f;
            rockActivated = false;
        }

#endif
    }

    void CompleteExperience()
    {
        completed = true;

        if (completionSound != null)
            completionSound.Play();

        if (victoryText != null)
            victoryText.SetActive(true);

        if (crystal != null)
            crystal.SetActive(false);
    }
}
