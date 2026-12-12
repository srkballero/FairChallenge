using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Door3 : MonoBehaviour
{
    [Header("Interface objects")]
    public RectTransform area;
    public RectTransform ship;
    public RectTransform shield;
    public Image ionModel;
    public Button startButton;

    [Header("Text")]
    public TMP_Text healthText;
    public TMP_Text timeText;
    public TMP_Text blockedText;
    public TMP_Text messageText;

    [Header("Mision")]
    public float missionTime = 20f;
    public int maxHealth = 3;

    [Header("Movement of ions")]
    public float startSpeed = 100f;
    public float speedIncrease = 3f;
    public float startInterval = 1.4f;
    public float minInterval = 0.65f;

    [Header("Shield")]
    public float keySpeed = 180f;
    public float shieldRadius = 65f;
    public float ionRadius = 12f;


    [Range(10f, 300f)]
    public float shieldArc = 110f;

    public float shieldArtOffset = 0f;
    public float shipRadius = 25f;
    
    [Header("Ligths")]
    public GameObject redligth;
    public GameObject greenligth;
    
    private AudioSource source;
    private AudioClip soundHit;
    private AudioClip soundShield;
    private AudioClip soundLight;
    
    [Header("Buttons")]
    public Button leftButton;
    public Button rightButton;

    private bool turnLeft;
    private bool turnRight;
   class FlyingIon
    {
        public RectTransform rect;
        public Vector2 position;
        public float speed;
        public bool crossedShield;
    }

    readonly List<FlyingIon> ions = new List<FlyingIon>();

    Canvas canvas;
    Image shipImage;
    Color originalShipColor;

    Vector3 lastMouse;
    float aimAngle;
    float timeLeft;
    float spawnTimer;
    float flashTimer;

    int health;
    int blocked;
    bool running;

    void Start()
    {
        
        source = gameObject.AddComponent<AudioSource>();

        soundHit = Resources.Load<AudioClip>("Audio/hit the SHIP");
        soundShield = Resources.Load<AudioClip>("Audio/ions hit the SHIELD");
        soundLight = Resources.Load<AudioClip>("Audio/light of the doors");
        
        canvas = area.GetComponentInParent<Canvas>();
        shipImage = ship.GetComponent<Image>();

        if (shipImage != null)
            originalShipColor = shipImage.color;

        ionModel.gameObject.SetActive(false);

        startButton.onClick.AddListener(StartMission);
        SetupHoldButton(leftButton, true);
        SetupHoldButton(rightButton, false);
        
        lastMouse = Input.mousePosition;
        ResetValues();

        messageText.text =
            "Click Start mission. Use the mouse or the arrow keys.";
    }

    public void StartMission()
    {
        if (running)
            return;

        ClearIons();
        ResetValues();

        running = true;
        startButton.gameObject.SetActive(false);

        messageText.text =
            "¡Incoming radiation! Protect the ship with the shield.";
    }
    
    void SetupHoldButton(Button button, bool isLeft)
    {
        if (button == null)
            return;

        EventTrigger trigger = button.gameObject.GetComponent<EventTrigger>();

        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry down = new EventTrigger.Entry();
        down.eventID = EventTriggerType.PointerDown;
        down.callback.AddListener((data) =>
        {
            if (isLeft)
                turnLeft = true;
            else
                turnRight = true;
        });
        trigger.triggers.Add(down);

        EventTrigger.Entry up = new EventTrigger.Entry();
        up.eventID = EventTriggerType.PointerUp;
        up.callback.AddListener((data) =>
        {
            if (isLeft)
                turnLeft = false;
            else
                turnRight = false;
        });
        trigger.triggers.Add(up);

        EventTrigger.Entry exit = new EventTrigger.Entry();
        exit.eventID = EventTriggerType.PointerExit;
        exit.callback.AddListener((data) =>
        {
            if (isLeft)
                turnLeft = false;
            else
                turnRight = false;
        });
        trigger.triggers.Add(exit);
    }
    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;

            if (flashTimer <= 0f && shipImage != null)
                shipImage.color = originalShipColor;
        }

        if (!running)
            return;

        RotateShield();

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);

        if (timeLeft <= 0f)
        {
            EndMission(true);
            return;
        }

        float elapsed = missionTime - timeLeft;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnIon(elapsed);

            spawnTimer = Mathf.Max(
                minInterval,
                startInterval - elapsed * 0.035f
            );
        }

        MoveIons();
        UpdateTexts();
    }
    
    void UpdateShieldPose()
    {
        shield.anchorMin = area.pivot;
        shield.anchorMax = area.pivot;

        float radians = aimAngle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        );

        
        shield.anchoredPosition =
            ShipPosition() + direction * shieldRadius;

       
        shield.localRotation = Quaternion.Euler(
            0f,
            0f,
            aimAngle + shieldArtOffset
        );
    }


    void RotateShield()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || turnLeft)
        {
            aimAngle += keySpeed * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || turnRight)
        {
            aimAngle -= keySpeed * Time.deltaTime;
        }
        else if (Input.mousePosition != lastMouse)
        {
            Camera uiCamera =
                canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                area,
                Input.mousePosition,
                uiCamera,
                out Vector2 mouseLocal))
            {
                Vector2 direction = mouseLocal - ShipPosition();

                if (direction.sqrMagnitude > 0.01f)
                {
                    aimAngle = Mathf.Atan2(
                        direction.y,
                        direction.x
                    ) * Mathf.Rad2Deg;
                }
            }
        }

        lastMouse = Input.mousePosition;

        UpdateShieldPose();
    }

    Vector2 ShipPosition()
    {
        return area.InverseTransformPoint(ship.position);
    }

    void SpawnIon(float elapsed)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);

        Vector2 direction = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        );

        Vector2 center = ShipPosition();
        Rect bounds = area.rect;

        float xDistance = direction.x > 0f
            ? (bounds.xMax - center.x) / direction.x
            : direction.x < 0f
                ? (bounds.xMin - center.x) / direction.x
                : float.PositiveInfinity;

        float yDistance = direction.y > 0f
            ? (bounds.yMax - center.y) / direction.y
            : direction.y < 0f
                ? (bounds.yMin - center.y) / direction.y
                : float.PositiveInfinity;

        float distance = Mathf.Min(xDistance, yDistance);
        Vector2 position = center + direction * distance;

        Image copy = Instantiate(ionModel, area, false);
        RectTransform rect = copy.rectTransform;

        rect.anchorMin = area.pivot;
        rect.anchorMax = area.pivot;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.localRotation = Quaternion.identity;

        copy.raycastTarget = false;
        copy.gameObject.SetActive(true);

        ions.Add(new FlyingIon
        {
            rect = rect,
            position = position,
            speed = startSpeed + elapsed * speedIncrease,
            crossedShield = false
        });
    }

    void MoveIons()
    {
        Vector2 center = ShipPosition();

        for (int i = ions.Count - 1; i >= 0; i--)
        {
            FlyingIon ion = ions[i];

            ion.position = Vector2.MoveTowards(
                ion.position,
                center,
                ion.speed * Time.deltaTime
            );

            ion.rect.anchoredPosition = ion.position;

            Vector2 direction = ion.position - center;
            float distance = direction.magnitude;

            if (!ion.crossedShield && distance <= + ionRadius + ionRadius)
            {
                ion.crossedShield = true;

                float incomingAngle = Mathf.Atan2(
                    direction.y,
                    direction.x
                ) * Mathf.Rad2Deg;

                float difference = Mathf.Abs(
                    Mathf.DeltaAngle(aimAngle, incomingAngle)
                );

                if (difference <= shieldArc * 0.5f)
                {
                    source.PlayOneShot(soundShield);
                    blocked++;
                    RemoveIon(i);
                    continue;
                }
            }

            if (distance <= shipRadius)
            {
                RemoveIon(i);
                health--;
                source.PlayOneShot(soundHit);

                if (shipImage != null)
                {
                    shipImage.color = Color.red;
                    flashTimer = 0.2f;
                }

                if (health <= 0)
                {
                    EndMission(false);
                    return;
                }

                messageText.text =
                    "¡Impact! Cover the trajectory of the incoming ions.";
            }
        }
    }

    void RemoveIon(int index)
    {
        Destroy(ions[index].rect.gameObject);
        ions.RemoveAt(index);
    }

    void ClearIons()
    {
        foreach (FlyingIon ion in ions)
        {
            if (ion.rect != null)
                Destroy(ion.rect.gameObject);
        }

        ions.Clear();
    }

    void ResetValues()
    {
        running = false;
        health = maxHealth;
        blocked = 0;
        timeLeft = missionTime;
        spawnTimer = 0.8f;
        flashTimer = 0f;

        aimAngle = 0f;
        UpdateShieldPose();

        if (shipImage != null)
            shipImage.color = originalShipColor;

        UpdateTexts();
    }

    void EndMission(bool won)
    {
        running = false;
        ClearIons();

        if (won)
        {
            redligth.SetActive(false);
            greenligth.SetActive(true);
            source.PlayOneShot(soundLight);

            messageText.text = "¡Mission completed! Ions blocked: "
                               + blocked + ". Digit: 6";
        }
        else
        {
            messageText.text =
                "Too much radiation. Press Start mission to retry.";
        }

        startButton.gameObject.SetActive(true);
        UpdateTexts();
    }
    
    void UpdateTexts()
    {
        healthText.text = "Health: " + health + " / " + maxHealth;
        timeText.text = "Time: " + Mathf.CeilToInt(timeLeft) + " s";
        blockedText.text = "Blocked: " + blocked;
    }

    void OnDisable()
    {
        turnLeft = false;
        turnRight = false;

        running = false;
        ClearIons();

        if (startButton != null)
            startButton.gameObject.SetActive(true);
    }

    void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(StartMission);
    }
}