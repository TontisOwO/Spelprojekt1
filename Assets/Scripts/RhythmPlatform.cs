using UnityEngine;

public class RhythmPlatform : MonoBehaviour
{
    [SerializeField] private BoxCollider2D myCollider, trigger;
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
        trigger.size = myCollider.size - indent / transform.localScale;
        canSwitch = true;
        if (startOff) { myCollider.enabled = false; }
        if (myCollider.enabled)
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
        BPM = gameManager.BPM;
        realFrequency = 60 * Beat / BPM;
        //timer = gameManager.data.timer;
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
                if ((myCollider.enabled && beatCounter == beatsOn) || (!myCollider.enabled && beatCounter == beatsOff))
                {
                    beatCounter = 0;
                    Action();
                }
                if (myCollider.enabled)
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
        /*if (oneWay)
        {
            if (!collider.enabled)
            {
                canSwitch = true;
            }
            if (entered)
            {
                canSwitch = false;
            }
        }*/
        myCollider.enabled = !myCollider.enabled;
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
