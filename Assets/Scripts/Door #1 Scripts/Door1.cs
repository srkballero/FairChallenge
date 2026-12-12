using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Door1 : MonoBehaviour
{
    
    public float startSpeed = 90f;        
    public float speedMultiplier = 1.3f;  
    public float hitZone = 15f;

    public GameObject button;
    
    public TMP_Text chargeText;
    public TMP_Text missesText;
    public TMP_Text messageText;
    
    [Header("Ligths")]
    public GameObject redligth;
    public GameObject greenligth;
    
    int[] steps = { 2, 9, 21, 32, 18, 8 };

    float speed;      
    int charge;       
    int hitCount;     
    int misses;       
    bool finished;    
    
    private AudioSource source;
    private AudioClip soundError;
    private AudioClip soundCorrect;
    private AudioClip soundLight;
    

    void Start()
    {
        source = gameObject.AddComponent<AudioSource>();

        soundError = Resources.Load<AudioClip>("Audio/Error Door1");
        soundCorrect = Resources.Load<AudioClip>("Audio/the particle goes faster");
        soundLight = Resources.Load<AudioClip>("Audio/light of the doors");
        
        ResetChallenge();
        messageText.text = "Click when the ion passes through the foil!";
        
        Button uiButton = button.GetComponent<Button>();
        if (uiButton != null)
        {
            uiButton.onClick.AddListener(CheckHit);
        }

    }

    void Update()
    {
        if (finished) return;
        
        transform.Rotate(0, 0, -speed * Time.deltaTime);
        
     
    }

    void CheckHit()
    {
       
        float distance = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, 0f));

        if (distance <= hitZone)
            Hit();
        else
            Miss();
    }

    void Hit()
    {
        charge += steps[hitCount];
        hitCount++;
        speed *= speedMultiplier;
        source.PlayOneShot(soundCorrect);

        if (charge >= 90)
        {
            finished = true;
            messageText.text = "Charge +90! Only 2 electrons are left. Digit: 2";
            redligth.SetActive(false);
            greenligth.SetActive(true);
            source.PlayOneShot(soundLight);
        }
        else
        {
            messageText.text = "Hit! The inner electrons are held tighter, so the ion speeds up.";
        }
        UpdateTexts();
    }

    void Miss()
    {
        misses++;
        source.PlayOneShot(soundError);
        
        if (misses >= 3)
        {
            ResetChallenge();
            messageText.text = "3 misses! The ion lost its energy. Try again.";
        }
        else
        {
            messageText.text = "Missed! The foil only strips electrons while the ion is inside it.";
            UpdateTexts();
        }
    }

    void ResetChallenge()
    {
        speed = startSpeed;
        charge = 0;
        hitCount = 0;
        misses = 0;
        finished = false;
        transform.rotation = Quaternion.Euler(0, 0, 180);  
        UpdateTexts();
    }

    void UpdateTexts()
    {
        chargeText.text = "Charge: +" + charge;
        missesText.text = "Misses: " + misses + " / 3";
    }
}