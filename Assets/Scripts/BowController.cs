using UnityEngine;

public class BowController : MonoBehaviour
{
    [Header("Bow Stuff")]
    public float maxDrawTime = 2f;
    public float drawTime = 0f;

    public float drawStrength = 0f;

    public bool isDrawing = false;

    [Header("Arrow Thingy")]
    public GameObject arrowPrefab;
    public Transform arrowSpawnPoint;
    public BowStringController bowString;
    public float minArrowSpeed = 10f;
    public float maxArrowSpeed = 50f;

    public float MaxPullDistance = -0.3f;

    [Header("Aiming Arrow")]
    public GameObject aimingArrow;
    public Transform arrowRestPosition;

    public CameraKick cameraKick;

    [Header("Shoot Bar")]

    public ShootBar shootBar;

    [Header("BowSounds")]
    
    public AudioSource bowAudioSource;
    public AudioClip bowDrawSound;
    public AudioClip bowReleaseSound;

    void Start()
    {
        aimingArrow.SetActive(false);
        shootBar.UpdateBar(0f);
    }

    void Update()
    {
        if (MultiplayerManager.Instance!= null &&
            MultiplayerManager.Instance.roundFinished)
        {
            return;
        }

        if (GameManager.Instance.targetHit &&
            !GameManager.Instance.allowShootingAfterTargetHit)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            isDrawing = true;
            drawTime = 0f;

            aimingArrow.SetActive(true);

            bowAudioSource.PlayOneShot(bowDrawSound);
        }

        if ( isDrawing && Input.GetMouseButton(0))
        {
            drawTime += Time.deltaTime;
            drawStrength = Mathf.Clamp01(drawTime / maxDrawTime);
            bowString.SetDrawAmount(drawStrength);

            aimingArrow.transform.position =
                arrowRestPosition.position +
                arrowRestPosition.forward * (drawStrength * MaxPullDistance);

            shootBar.UpdateBar(drawStrength);
        }

        if (isDrawing && Input.GetMouseButtonUp(0))
        {
            isDrawing = false;

            bowAudioSource.Stop();
            bowAudioSource.PlayOneShot(bowReleaseSound);

            ShootArrow();

            cameraKick.Kick();
            bowString.ReleaseString();

            shootBar.UpdateBar(0f);

            drawTime = 0f;
            drawStrength = 0f;

            

            

            Debug.Log("Bow Out! Draw Time:" + drawTime);
            Debug.Log("DrawStrength:" + drawStrength);
        }
    }

    void ShootArrow()
    {

        if (GameManager.Instance.targetHit &&
            !GameManager.Instance.allowShootingAfterTargetHit)
            return;
        
        float arrowSpeed = Mathf.Lerp(minArrowSpeed, maxArrowSpeed, drawStrength);
        
        GameObject arrow = Instantiate(
            arrowPrefab,
            aimingArrow.transform.position,
            aimingArrow.transform.rotation
        );

        

        ArrowController arrowController = arrow.GetComponent<ArrowController>();

        arrowController.IgnoreCollisionWith(
            GetComponentInParent<CharacterController>()
        );

        Collider[] bowColliders = GetComponentsInChildren<Collider>();
        Collider[] arrowColliders = arrow.GetComponentsInChildren<Collider>();

        foreach (Collider bowCollider in bowColliders)
        {
            foreach (Collider arrowCollider in arrowColliders)
            {
                Physics.IgnoreCollision(arrowCollider, bowCollider);
            }
        }

        aimingArrow.SetActive(false);
        aimingArrow.transform.position = arrowRestPosition.position;

        

        arrowController.Launch(arrowSpeed);

    GameManager.Instance.RegisterAttempt();

    if (MultiplayerManager.Instance != null)
        {
            MultiplayerManager.Instance.RegisterAttempts();
        }

    }
}
