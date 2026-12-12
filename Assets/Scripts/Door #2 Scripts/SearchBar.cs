using UnityEngine;

public class SearchBar : MonoBehaviour
{
    
    public GameObject InfoContent;
    public GameObject InfoChallengeContent;
    public GameObject ChallengeContent;
    public GameObject ReturnInfo;
    public GameObject NoVueltaCasa;
   

    public void InfoContentWEB()
    {
        InfoContent.SetActive(true);
        InfoChallengeContent.SetActive(false);
        ChallengeContent.SetActive(false);
        ReturnInfo.SetActive(false);
        NoVueltaCasa.SetActive(true);
    }

    public void InfoChallengeContentWEB()
    {
        InfoContent.SetActive(false);
        InfoChallengeContent.SetActive(true);
        ChallengeContent.SetActive(false);
        ReturnInfo.SetActive(false);
        NoVueltaCasa.SetActive(true);
    }


    public void ChallengeContentWEB()
    {
        InfoContent.SetActive(false);
        InfoChallengeContent.SetActive(false);
        ChallengeContent.SetActive(true);
        ReturnInfo.SetActive(true);
        NoVueltaCasa.SetActive(false);
       
    }
    
    public void ReturnToPC()
    {
        InfoContent.SetActive(true);
        InfoChallengeContent.SetActive(false);
        ChallengeContent.SetActive(false);
        ReturnInfo.SetActive(false);
        NoVueltaCasa.SetActive(true);
        
    }

    private void Start()
    {
        InfoContentWEB();
    }
}