using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Door2 : MonoBehaviour
{
    [Header("Objects")]
    public RectTransform mapArea;
    public RectTransform sample;
    public RectTransform zone;
    public Image holdBar;

    [Header("Texts")]
    public TMP_Text regimeText;
    public TMP_Text tempText;
    public TMP_Text pressureText;
    public TMP_Text messageText;

    [Header("Difficulty")]
    public float drift = 0.28f;       
    public float followSpeed = 4f;    
    public float holdTime = 4f;       
    
    [Header("Ligths")]
    public GameObject redligth;
    public GameObject greenligth;
    
    Vector2 pos = new Vector2(0.005f, 0.02f);
    Vector2 zoneCentre;
    const float zoneHalfW = 0.06f;
    const float zoneHalfH = 0.07f;

    float zoneClock;
    float holdTimer;
    bool dragging;
    bool finished;
    
    private AudioSource source;
    private AudioClip soundWIN;
    private AudioClip soundMoving;
    private AudioClip soundLight;

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();

        soundWIN = Resources.Load<AudioClip>("Audio/the particle hold for 4 seconds");
        soundMoving = Resources.Load<AudioClip>("Audio/drag the particle");
        soundLight = Resources.Load<AudioClip>("Audio/light of the doors");

        ConfigureMapObject(sample);
        ConfigureMapObject(zone);

        MoveZone();
        PlaceObjects();
        UpdateTexts();

        messageText.text =
            "Drag the sample into the Jupiter zone and hold it there.";
    }

    void ConfigureMapObject(RectTransform item)
    {
        item.anchorMin = Vector2.zero;
        item.anchorMax = Vector2.zero;
        
        item.pivot = new Vector2(0.5f, 0.5f);
    }

    void Update()
    {
        if (finished) return;

        MoveZone();
        HandleDrag();
        ApplyDrift();
        PlaceObjects();
        CheckZone();
        UpdateTexts();
    }
    
    void MoveZone()
    {
        zoneClock += Time.deltaTime;
        zoneCentre = new Vector2(
            0.52f + Mathf.Sin(zoneClock * 1.5f) * 0.029f,
            0.87f + Mathf.Cos(zoneClock * 1.25f) * 0.048f);
    }
    
    void HandleDrag()
    {
        Vector2 mouse = MouseOnMap();

        if (Input.GetMouseButtonDown(0) && Vector2.Distance(mouse, pos) < 0.08f)
        {
             dragging = true;
             source.PlayOneShot(soundMoving);

        }
           

        if (Input.GetMouseButtonUp(0))
            dragging = false;

        if (dragging)
            pos = Vector2.Lerp(pos, mouse, followSpeed * Time.deltaTime);
     
    }
    
    Camera GetUICamera()
    {
        Canvas canvas = mapArea.GetComponentInParent<Canvas>();

        if (canvas == null)
            return null;

        Canvas rootCanvas = canvas.rootCanvas;

        return rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : rootCanvas.worldCamera;
    }

    Vector2 MouseOnMap()
    {
        bool valid = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mapArea,
            Input.mousePosition,
            GetUICamera(),
            out Vector2 local
            
        );

        if (!valid)
            return pos;

        Rect r = mapArea.rect;

        return new Vector2(
            (local.x - r.xMin) / r.width,
            (local.y - r.yMin) / r.height
        );
    }
    
    void ApplyDrift()
    {
        pos -= new Vector2(drift, drift * 1.1f) * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, 0.005f, 1f);
        pos.y = Mathf.Clamp(pos.y, 0.02f, 1f);
    }

   
    void PlaceObjects()
    {
        Rect r = mapArea.rect;
        sample.anchoredPosition = new Vector2(pos.x * r.width, pos.y * r.height);
        zone.anchoredPosition = new Vector2(zoneCentre.x * r.width, zoneCentre.y * r.height);
        zone.sizeDelta = new Vector2(zoneHalfW * 2 * r.width, zoneHalfH * 2 * r.height);
    }

    void CheckZone()
    {
        bool inside = Mathf.Abs(pos.x - zoneCentre.x) <= zoneHalfW &&
                      Mathf.Abs(pos.y - zoneCentre.y) <= zoneHalfH;

        if (inside)
        {
            holdTimer += Time.deltaTime;
            messageText.text = "Inside Jupiter! Hold it there...";
        }
        else
        {
            holdTimer = 0;
            messageText.text = Hint();
        }

        holdBar.fillAmount = holdTimer / holdTime;

        if (holdTimer >= holdTime)
        {
            source.PlayOneShot(soundWIN);
            finished = true;
            dragging = false;
            messageText.text = "You recreated the inside of Jupiter: hot, extremely " +
                               "compressed matter called warm dense matter. Digit: 4";
            redligth.SetActive(false);
            greenligth.SetActive(true);
            source.PlayOneShot(soundLight);
        }
    }

    string Hint()
    {
        if (pos.x < zoneCentre.x - zoneHalfW) return "Not hot enough. Move right.";
        if (pos.x > zoneCentre.x + zoneHalfW) return "Too hot. Move left.";
        if (pos.y < zoneCentre.y - zoneHalfH) return "Not squeezed enough. Move up.";
        return "Too much pressure. Move down.";
    }

    
    float TemperatureC(float x)
    {
        float lo = Mathf.Log10(293.15f);     
        float hi = Mathf.Log10(1000273.15f);  
        return Mathf.Pow(10, lo + x * (hi - lo)) - 273.15f;
    }

    
    string PressureText(float y)
    {
        float atm = Mathf.Pow(10, y * 8f);
        if (atm >= 1000000f) return (atm / 1000000f).ToString("0.#") + " million atm";
        if (atm >= 1000f)    return (atm / 1000f).ToString("0.#") + " thousand atm";
        return atm.ToString("0") + " atm";
    }

    string Regime()
    {
        if (pos.y >= 0.75f && pos.x >= 0.28f) return "Warm dense matter";
        if (pos.x >= 0.434f) return "Plasma";
        if (pos.y >= 0.75f)  return "Compressed solid";
        return "Solid, liquid or gas";
    }

    void UpdateTexts()
    {
        regimeText.text   = "Regime: " + Regime();
        tempText.text     = "Temperature: " + TemperatureC(pos.x).ToString("N0") + " °C";
        pressureText.text = "Pressure: " + PressureText(pos.y);
    }
}
