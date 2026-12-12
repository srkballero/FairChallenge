using UnityEngine;
using UnityEngine.UI;

public class Book : MonoBehaviour
{
public GameObject BookClose;
public GameObject BookPhasePage1;
public GameObject BookPhasePage2;
public GameObject PhoneActivate;
public GameObject ClosePhone;
public GameObject DissapearVueltaCasa;
public GameObject NormalScene;
public Image BookLigth;
    
private AudioSource source;
private AudioClip soundPage;
    
public void NormalBook()
{
    PhoneActivate.SetActive(false);
    BookClose.SetActive(false);
    BookPhasePage1.SetActive(false);
    BookPhasePage2.SetActive(false);
    ClosePhone.SetActive(false);
    DissapearVueltaCasa.SetActive(true);
    NormalScene.SetActive(true);
    
}
    
public void OpenBookPage1()
{
    PhoneActivate.SetActive(false);
    BookClose.SetActive(true);
    BookPhasePage1.SetActive(true);
    BookPhasePage2.SetActive(false);
    ClosePhone.SetActive(false);
    DissapearVueltaCasa.SetActive(true);
    NormalScene.SetActive(true);
    source.PlayOneShot(soundPage);

}
    
public void OpenBookPage2()
{
    PhoneActivate.SetActive(false);
    BookClose.SetActive(true);
    BookPhasePage1.SetActive(false);
    BookPhasePage2.SetActive(true);
    ClosePhone.SetActive(false);
    DissapearVueltaCasa.SetActive(true);
    NormalScene.SetActive(true);
    source.PlayOneShot(soundPage);

}

public void OpenPhone()
{
    PhoneActivate.SetActive(true);
    BookClose.SetActive(false);
    BookPhasePage1.SetActive(false);
    BookPhasePage2.SetActive(false);
    ClosePhone.SetActive(true);
    DissapearVueltaCasa.SetActive(false);
    NormalScene.SetActive(false);

}

public void ReturnBookShelf()
{
    PhoneActivate.SetActive(false);
    BookClose.SetActive(false);
    BookPhasePage1.SetActive(false);
    BookPhasePage2.SetActive(true);
    ClosePhone.SetActive(false);
    DissapearVueltaCasa.SetActive(true);
    NormalScene.SetActive(true);

}

public void LigthBook()
{
    BookLigth.color = Color.green;
}


    
void Start()
{
    source = gameObject.AddComponent<AudioSource>();

    soundPage = Resources.Load<AudioClip>("Audio/pages flipping 3");
    
    NormalBook();
}

}