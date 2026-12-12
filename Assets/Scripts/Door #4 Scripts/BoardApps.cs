using UnityEngine;

public class BoardApps : MonoBehaviour
{
    public GameObject Info;
    public GameObject InfoChallenge;
    public GameObject Challege;
    public GameObject Board;
    public GameObject VueltaCasa;


    public void ReturnBoard()
    {
        Info.SetActive(false);
        InfoChallenge.SetActive(false);
        Challege.SetActive(false);
        Board.SetActive(true);
        VueltaCasa.SetActive(true);
    }
    
    public void EnterInfo()
    {
        Info.SetActive(true);
        InfoChallenge.SetActive(false);
        Challege.SetActive(false);
        Board.SetActive(false);
        VueltaCasa.SetActive(false);
    }
    
      
    public void EnterInfoChallenge()
    {
        Info.SetActive(false);
        InfoChallenge.SetActive(true);
        Challege.SetActive(false);
        Board.SetActive(false);
        VueltaCasa.SetActive(false);
    }
    
       
    public void EnterChallenge()
    {
        Info.SetActive(false);
        InfoChallenge.SetActive(false);
        Challege.SetActive(true);
        Board.SetActive(false);
        VueltaCasa.SetActive(false);
    }
    
    private void Start()
    {
        ReturnBoard();
    }
}
