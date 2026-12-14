using UnityEngine;

public class RhythmPlatform : MonoBehaviour
{
    [SerializeField] private BoxCollider2D collider, trigger;
    private SpriteRenderer spriteRenderer;
    [SerializeField] Sprite PlatformOn, PlatformOff;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private Vector2 indent = new Vector2(0.2f, 0.2f);

    [SerializeField] private float timer, startOffset, BPM;
    private float realFrequency;
    [SerializeField] private int Beat = 1, beatsOn = 1, beatsOff = 1;
    [SerializeField] private int beatCounter;
    [SerializeField] private bool startOff;
    private bool canSwitch;

    Color halfTransparent;

    [SerializeField] bool oneWay;
    //bool entered;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        halfTransparent = new Color(1, 1, 1, 0.1f);
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        trigger.size = collider.size - indent / transform.localScale;
        canSwitch = true;
        if (startOff) { collider.enabled = false; }
        if (collider.enabled)
        {
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = halfTransparent;
        }
        BPM = gameManager.BPM;
        realFrequency = 60 * Beat / BPM;
        timer -= startOffset;
    }

    void Update()
    {
        if (gameManager.playing == true)
        {
            timer += Time.deltaTime;
            while (timer > realFrequency && canSwitch && realFrequency > 0)
            {
                timer -= realFrequency;
                beatCounter++;
                if ((collider.enabled && beatCounter == beatsOn) || (!collider.enabled && beatCounter == beatsOff))
                {
                    beatCounter = 0;
                    Action();
                }
                if (collider.enabled)
                {
                    if (PlatformOff != null && PlatformOn != null)
                    {
                        spriteRenderer.sprite = PlatformOn;
                    }
                    else
                    {
                        spriteRenderer.color = Color.white;
                    }
                }
                else
                {
                    if (PlatformOff != null && PlatformOn != null)
                    {
                        spriteRenderer.sprite = PlatformOff;
                    }
                    else
                    {
                        spriteRenderer.color = halfTransparent;
                    }
                }
            }
        }
    }

    protected virtual void Action()
    {
        //if (oneWay)
        //{
        //    if (!collider.enabled)
        //    {
        //        canSwitch = true;
        //    }
        //    if (entered)
        //    {
        //        canSwitch = false;
        //    }
        //}
        collider.enabled = !collider.enabled;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (oneWay /*&& collider.enabled*/)
        {
            //entered = true;
            return;
        }
        canSwitch = false;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        canSwitch = true;
        //entered = false;
    }
}
