using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Door4 : MonoBehaviour
{
    [Header("Zone and Trap")]
    public RectTransform area;
    public RectTransform trap;
    public Button startButton;

    [Header("Sample images of the scene")]
    public Image antiprotonModel;
    public Image positronModel;
    public Image protonModel;
    public Image electronModel;

    [Header("Text")]
    public TMP_Text atomsText;
    public TMP_Text livesText;
    public TMP_Text trapText;
    public TMP_Text messageText;

    [Header("Objective")]
    [Min(1)] public int atomsNeeded = 3;
    [Min(1)] public int maxLives = 3;

    [Header("Movement")]
    public float followSpeed = 10f;
    public float antimatterSpeed = 80f;
    public float matterSpeed = 115f;

    [Header("Distances in area units")]
    public float trapRadius = 25f;
    public float particleRadius = 10f;
    public float spawnSeparation = 120f;

    [Header("Protection")]
    public float safeTime = 1.2f;

    [Header("Cursor")]
    public bool hideCursor = true;
    
    [Header("Ligths")]
    public GameObject redligth;
    public GameObject greenligth;

    private AudioSource source;
    private AudioClip soundOrange;
    private AudioClip soundBlue;
    private AudioClip soundLight;

    
    enum Kind
    {
        Antiproton,
        Positron,
        Proton,
        Electron
    }

    class MovingParticle
    {
        public RectTransform rect;
        public Kind kind;
        public Vector2 position;
        public Vector2 velocity;
    }

    readonly List<MovingParticle> particles =
        new List<MovingParticle>();

    Canvas canvas;
    Image trapImage;
    Color originalTrapColor;

    Vector2 trapPosition;
    float safeTimer;

    int atoms;
    int lives;

    bool hasAntiproton;
    bool hasPositron;
    bool running;

    bool cursorChanged;
    bool previousCursorVisible;

    void Start()
    {
        canvas = area.GetComponentInParent<Canvas>();

        trapImage = trap.GetComponent<Image>();
        source = gameObject.AddComponent<AudioSource>();

        soundOrange = Resources.Load<AudioClip>("Audio/hits the orange particle");
        soundBlue = Resources.Load<AudioClip>("Audio/hits the blue particles");
        soundLight = Resources.Load<AudioClip>("Audio/light of the doors");


        if (trapImage != null)
        {
            originalTrapColor = trapImage.color;
            trapImage.raycastTarget = false;
        }

        antiprotonModel.gameObject.SetActive(false);
        positronModel.gameObject.SetActive(false);
        protonModel.gameObject.SetActive(false);
        electronModel.gameObject.SetActive(false);

        trap.anchorMin = area.pivot;
        trap.anchorMax = area.pivot;
        trap.pivot = new Vector2(0.5f, 0.5f);

        startButton.onClick.AddListener(StartTrap);

        ResetValues();

        messageText.text =
            "Press Start trap. Collect an antiproton and a positron..";
    }

    public void StartTrap()
    {
        if (running)
            return;

        ClearParticles();
        ResetValues();

        running = true;
        startButton.gameObject.SetActive(false);

        if (hideCursor)
        {
            previousCursorVisible = Cursor.visible;
            Cursor.visible = false;
            cursorChanged = true;
        }

        for (int i = 0; i < 2; i++)
        {
            CreateParticle(Kind.Antiproton);
            CreateParticle(Kind.Positron);
        }

        for (int i = 0; i < 3; i++)
        {
            CreateParticle(Kind.Proton);
            CreateParticle(Kind.Electron);
        }

        trap.SetAsLastSibling();

        messageText.text =
            "Trap activated. Collect antimatter and avoid protons and electrons.";
    }

    void Update()
    {
        if (!running)
            return;

        FollowMouse();

        safeTimer = Mathf.Max(
            0f,
            safeTimer - Time.deltaTime
        );

        UpdateTrapAppearance();

        for (int i = particles.Count - 1; i >= 0; i--)
        {
            MovingParticle particle = particles[i];

            MoveParticle(particle);

            float contactDistance =
                trapRadius + particleRadius;

            if (Vector2.Distance(
                trapPosition,
                particle.position
            ) <= contactDistance)
            {
                TouchParticle(particle);

                if (!running)
                    return;
            }
        }

        UpdateTexts();
    }

    void FollowMouse()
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
            Vector2 target = ClampToArea(
                mouseLocal,
                trapRadius
            );

            float smoothing =
                1f - Mathf.Exp(-followSpeed * Time.deltaTime);

            trapPosition = Vector2.Lerp(
                trapPosition,
                target,
                smoothing
            );

            trapPosition = ClampToArea(
                trapPosition,
                trapRadius
            );

            trap.anchoredPosition = trapPosition;
        }
    }

    Image GetModel(Kind kind)
    {
        switch (kind)
        {
            case Kind.Antiproton:
                return antiprotonModel;

            case Kind.Positron:
                return positronModel;

            case Kind.Proton:
                return protonModel;

            default:
                return electronModel;
        }
    }

    bool IsAntimatter(Kind kind)
    {
        return kind == Kind.Antiproton
            || kind == Kind.Positron;
    }

    void CreateParticle(Kind kind)
    {
        Image copy = Instantiate(
            GetModel(kind),
            area,
            false
        );

        copy.raycastTarget = false;

        RectTransform rect = copy.rectTransform;

        rect.anchorMin = area.pivot;
        rect.anchorMax = area.pivot;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.localRotation = Quaternion.identity;

        MovingParticle particle = new MovingParticle
        {
            rect = rect,
            kind = kind
        };

        RespawnParticle(particle);

        copy.gameObject.SetActive(true);
        particles.Add(particle);
    }

    void RespawnParticle(MovingParticle particle)
    {
        Vector2 bestPosition = area.rect.center;
        float bestDistance = -1f;
        
        for (int attempt = 0; attempt < 40; attempt++)
        {
            Vector2 candidate = RandomPosition();

            float distance = Vector2.Distance(
                candidate,
                trapPosition
            );

            if (distance > bestDistance)
            {
                bestPosition = candidate;
                bestDistance = distance;
            }

            if (distance >= spawnSeparation)
                break;
        }

        particle.position = bestPosition;

        float angle = Random.Range(0f, Mathf.PI * 2f);

        float speed = IsAntimatter(particle.kind)
            ? antimatterSpeed
            : matterSpeed;

        particle.velocity = new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)
        ) * (speed * Random.Range(0.8f, 1.3f));

        particle.rect.anchoredPosition = particle.position;
    }

    Vector2 RandomPosition()
    {
        Rect bounds = area.rect;

        float marginX = Mathf.Clamp(
            particleRadius, 0f, bounds.width * 0.5f
        );

        float marginY = Mathf.Clamp(
            particleRadius, 0f, bounds.height * 0.5f
        );

        return new Vector2(
            Random.Range(
                bounds.xMin + marginX,
                bounds.xMax - marginX
            ),
            Random.Range(
                bounds.yMin + marginY,
                bounds.yMax - marginY
            )
        );
    }

    Vector2 ClampToArea(Vector2 position, float margin)
    {
        Rect bounds = area.rect;

        float marginX = Mathf.Clamp(
            margin, 0f, bounds.width * 0.5f
        );

        float marginY = Mathf.Clamp(
            margin, 0f, bounds.height * 0.5f
        );

        return new Vector2(
            Mathf.Clamp(
                position.x,
                bounds.xMin + marginX,
                bounds.xMax - marginX
            ),
            Mathf.Clamp(
                position.y,
                bounds.yMin + marginY,
                bounds.yMax - marginY
            )
        );
    }

    void MoveParticle(MovingParticle particle)
    {
        Vector2 next = particle.position
            + particle.velocity * Time.deltaTime;

        Vector2 limited = ClampToArea(
            next,
            particleRadius
        );

        if (!Mathf.Approximately(next.x, limited.x))
            particle.velocity.x *= -1f;

        if (!Mathf.Approximately(next.y, limited.y))
            particle.velocity.y *= -1f;

        particle.position = limited;
        particle.rect.anchoredPosition = limited;
    }

    void TouchParticle(MovingParticle particle)
    {
        if (IsAntimatter(particle.kind))
            CatchAntimatter(particle);
        else
            TouchMatter(particle);
    }

    void CatchAntimatter(MovingParticle particle)
    {
        if (particle.kind == Kind.Antiproton)
        {
            if (hasAntiproton)
                return;

            hasAntiproton = true;
            source.PlayOneShot(soundOrange);

        }
        else
        {
            if (hasPositron)
                return;

            hasPositron = true;
            source.PlayOneShot(soundOrange);

        }

        RespawnParticle(particle);

        if (hasAntiproton && hasPositron)
        {
            atoms++;

            hasAntiproton = false;
            hasPositron = false;

            if (atoms >= atomsNeeded)
            {
                EndChallenge(true);
                return;
            }

            messageText.text =
                "¡Pair completed! Missing "
                + (atomsNeeded - atoms)
                + " antiatoms.";
        }
        else
        {
            messageText.text = hasAntiproton
                ? "Captured antiproton. Search for a positron."
                : "Positron captured. Searching for an antiproton.";
        }
    }

    void TouchMatter(MovingParticle particle)
    {
        if (safeTimer > 0f)
            return;

        lives--;
        safeTimer = safeTime;

        hasAntiproton = false;
        hasPositron = false;
        source.PlayOneShot(soundBlue);

        RespawnParticle(particle);

        if (lives <= 0)
        {
            EndChallenge(false);
            return;
        }

        messageText.text =
            "Contact with matter! You lose a life, and the capture remains pending.";
    }

    void UpdateTrapAppearance()
    {
        if (trapImage == null)
            return;

        Color color = originalTrapColor;

        if (safeTimer > 0f)
        {
            color.a *=
                Mathf.PingPong(Time.time * 6f, 1f) < 0.5f
                ? 0.3f
                : 1f;
        }

        trapImage.color = color;
    }

    void ResetValues()
    {
        running = false;

        atoms = 0;
        lives = maxLives;
        safeTimer = 0f;

        hasAntiproton = false;
        hasPositron = false;

        trapPosition = ClampToArea(
            area.rect.center,
            trapRadius
        );

        trap.anchoredPosition = trapPosition;

        if (trapImage != null)
            trapImage.color = originalTrapColor;

        startButton.gameObject.SetActive(true);

        UpdateTexts();
    }

    void EndChallenge(bool won)
    {
        running = false;

        ClearParticles();
        RestoreCursor();
       
        if (trapImage != null)
            trapImage.color = originalTrapColor;

        startButton.gameObject.SetActive(true);

        UpdateTexts();

        if (won)
        {
            redligth.SetActive(false);
            greenligth.SetActive(true);
            source.PlayOneShot(soundLight);

            messageText.text = "Challenge completed! You have formed "
                               + atoms + " antiatoms. Digit: 3";
        }
        else
        {
            messageText.text =
                "No lives left. Avoid the matter and try again.";
        }

    }

    void ClearParticles()
    {
        foreach (MovingParticle particle in particles)
        {
            if (particle.rect != null)
                Destroy(particle.rect.gameObject);
        }

        particles.Clear();
    }

    void UpdateTexts()
    {
        atomsText.text =
            "Antiatoms: " + atoms + " / " + atomsNeeded;

        livesText.text =
            "Lives: " + lives + " / " + maxLives;

        string contents = "empty";

        if (hasAntiproton)
            contents = "antiproton";
        else if (hasPositron)
            contents = "positron";

        trapText.text = "Trap: " + contents;
    }

    void RestoreCursor()
    {
        if (!cursorChanged)
            return;

        Cursor.visible = previousCursorVisible;
        cursorChanged = false;
    }

    void OnDisable()
    {
        running = false;

        ClearParticles();
        RestoreCursor();

        if (trapImage != null)
            trapImage.color = originalTrapColor;

        if (startButton != null)
            startButton.gameObject.SetActive(true);
    }

    void OnDestroy()
    {
        RestoreCursor();

        if (startButton != null)
            startButton.onClick.RemoveListener(StartTrap);
    }
}