using UnityEngine;

public class DoorFunction : MonoBehaviour
{
    [Header("Content Sections")]
    public GameObject StartContent;
    public GameObject FirstDoorContent;
    public GameObject SecondDoorContent;
    public GameObject ThirdDoorContent;
    public GameObject FourthDoorContent;
    public GameObject ReStartContent;
    public GameObject LastDoorContent;
    public GameObject FinalScreen;
    
    public void ShowDoor1()
    {
        FirstDoorContent.SetActive(true);
        SecondDoorContent.SetActive(false);
        ThirdDoorContent.SetActive(false);
        FourthDoorContent.SetActive(false);
        StartContent.SetActive(false);
        ReStartContent.SetActive(true);
        LastDoorContent.SetActive(false);
    }

    public void ShowDoor2()
    {
        FirstDoorContent.SetActive(false);
        SecondDoorContent.SetActive(true);
        ThirdDoorContent.SetActive(false);
        FourthDoorContent.SetActive(false);
        StartContent.SetActive(false);  
        ReStartContent.SetActive(true);
        LastDoorContent.SetActive(false);
    }


    public void ShowDoor3()
    {
        FirstDoorContent.SetActive(false);
        SecondDoorContent.SetActive(false);
        ThirdDoorContent.SetActive(true);
        FourthDoorContent.SetActive(false);
        StartContent.SetActive(false);
        ReStartContent.SetActive(true);
        LastDoorContent.SetActive(false);
    }
    public void ShowDoor4()
    {
        FirstDoorContent.SetActive(false);
        SecondDoorContent.SetActive(false);
        ThirdDoorContent.SetActive(false);
        FourthDoorContent.SetActive(true);
        StartContent.SetActive(false);
        ReStartContent.SetActive(true);
        LastDoorContent.SetActive(false);
    }
    
    public void ShowLastDoor()
    {
        FirstDoorContent.SetActive(false);
        SecondDoorContent.SetActive(false);
        ThirdDoorContent.SetActive(false);
        FourthDoorContent.SetActive(false);
        StartContent.SetActive(false);
        ReStartContent.SetActive(true);
        LastDoorContent.SetActive(true);
    }
    public void ShowContent()
    {
        FirstDoorContent.SetActive(false);
        SecondDoorContent.SetActive(false);
        ThirdDoorContent.SetActive(false);
        FourthDoorContent.SetActive(false);
        StartContent.SetActive(true);
        ReStartContent.SetActive(false);
        LastDoorContent.SetActive(false);
        FinalScreen.SetActive(false);
    }


    private void Start()
    {
        ShowContent();
    }
}