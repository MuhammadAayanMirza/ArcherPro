using UnityEngine;

public class NPC : MonoBehaviour
{
    public GameObject NPCText;
    public GameObject EnterText;

    private bool playerInRange = false;
    private bool NPCTextOpen = false;
    
    void Start()
    {
        NPCText.SetActive(false);
        EnterText.SetActive(false);
    }

    void Update()
    {
        if (!playerInRange)
            return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            NPCTextOpen = !NPCTextOpen;

            NPCText.SetActive(NPCTextOpen);

            EnterText.SetActive(!NPCTextOpen);

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (!NPCTextOpen)
                EnterText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            NPCTextOpen = false;

            NPCText.SetActive(false);
            EnterText.SetActive(false);
        }
    }



}
