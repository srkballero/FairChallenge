using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ButtonSequence : MonoBehaviour
{
    public TMP_Text Code;
    public GameObject FinalContent;
    public GameObject returnHome;
    public GameObject Lastdoor;
    private bool fallo = false;
    
    [Header("9 buttons")]
    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;
    public Button button5;
    public Button button6;
    public Button button7;
    public Button button8;
    public Button button9;

    private int RealCode;
    private string CodeText;
    private int DigitsRemeaning;
    private string UserCode;

    [Header("Next Scene")]
    
    private int[] realSecuence = { 2, 4, 6, 3 };
    private int progreso = 0;
    
    private AudioSource source;
    private AudioClip soundWIN;
    private AudioClip soundNumber;
    void Start()
    {
        button1.onClick.AddListener(() => Press(1));
        button2.onClick.AddListener(() => Press(2));
        button3.onClick.AddListener(() => Press(3));
        button4.onClick.AddListener(() => Press(4));
        button5.onClick.AddListener(() => Press(5));
        button6.onClick.AddListener(() => Press(6));
        button7.onClick.AddListener(() => Press(7));
        button8.onClick.AddListener(() => Press(8));
        button9.onClick.AddListener(() => Press(9));
        CodeText = "____";
        Code.text = CodeText;
        DigitsRemeaning = 4;
        UserCode = "";
        source = gameObject.AddComponent<AudioSource>();

        soundWIN = Resources.Load<AudioClip>("Audio/right code");
        soundNumber = Resources.Load<AudioClip>("Audio/insert a number");
    }

    void Press(int numberButton)
    {
        Debug.Log("Button pressed: " + numberButton);
        source.PlayOneShot(soundNumber);
        UserCode += numberButton.ToString();
        
        DigitsRemeaning-- ;

        string currentcode = UserCode;

        for (int i = 0; i < DigitsRemeaning; i++)
        {
            currentcode += "_";
        }
            
        Code.text = currentcode;
        

        if (!fallo && numberButton == realSecuence[progreso])
        {
            progreso++;
        }
        else
        {
            fallo = true;
        }

        if (UserCode.Length >= 4)
        {
            if (!fallo)
            {
                
                ChangeScene();
                
            }
            else
            {
                Debug.Log("Wrong password, restarted.");
                progreso = 0;
                fallo = false;
                Code.text = "____";
                UserCode = "";
                DigitsRemeaning = 4;
            }
        }
    }

    void ChangeScene()
    {
        source.PlayOneShot(soundWIN);
        returnHome.SetActive(false);
        FinalContent.SetActive(true);
        Lastdoor.SetActive(true);
        
    }
    
    
}
