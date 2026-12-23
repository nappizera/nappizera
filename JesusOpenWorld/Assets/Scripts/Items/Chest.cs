using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Loot")]
    public int minBlessings = 10;
    public int maxBlessings = 50;
    public GameObject[] possibleItems; // Weapon/accessory prefabs
    public float itemDropChance = 0.3f;

    [Header("Visual")]
    public Animator animator;
    public GameObject closedModel;
    public GameObject openModel;
    public ParticleSystem openEffect;
    public AudioClip openSound;

    public bool IsOpened { get; private set; }

    void Start()
    {
        if (closedModel) closedModel.SetActive(true);
        if (openModel) openModel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !IsOpened)
        {
            UIManager.Instance?.ShowNotification("Pressione E para abrir", 2f);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !IsOpened && Input.GetKeyDown(KeyCode.E))
        {
            OpenChest();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIManager.Instance?.ShowNotification("", 0.1f); // Clear
        }
    }

    public void OpenChest()
    {
        if (IsOpened) return;

        IsOpened = true;

        if (animator) animator.SetTrigger("Open");
        if (closedModel) closedModel.SetActive(false);
        if (openModel) openModel.SetActive(true);
        if (openEffect) openEffect.Play();
        if (openSound) AudioSource.PlayClipAtPoint(openSound, transform.position);

        // Give blessings
        int blessings = Random.Range(minBlessings, maxBlessings + 1);
        BlessingSystem.Instance?.AddBlessings(blessings, "Baú");

        // Chance for item
        if (Random.value < itemDropChance && possibleItems.Length > 0)
        {
            GameObject item = Instantiate(possibleItems[Random.Range(0, possibleItems.Length)], transform.position + Vector3.up, Quaternion.identity);
            // Item pickup logic would go here
        }

        UIManager.Instance?.ShowNotification($"Baú aberto! +{blessings} Bênçãos", 3f);
    }

    public void ForceOpen()
    {
        IsOpened = true;
        if (closedModel) closedModel.SetActive(false);
        if (openModel) openModel.SetActive(true);
    }
}