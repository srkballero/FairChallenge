using UnityEngine;

public class Folder : MonoBehaviour
{
    public GameObject CloseFolder;
    public GameObject FolderPage1;
    public GameObject FolderPage2;
    
    private AudioSource source;
    private AudioClip soundPage;
    
    
    public void OpenFolderPage1()
    {
        CloseFolder.SetActive(false);
        FolderPage1.SetActive(true);
        FolderPage2.SetActive(false);
        source.PlayOneShot(soundPage);

    }
    
    public void NormalFolder()
    {
        CloseFolder.SetActive(true);
        FolderPage1.SetActive(false);
        FolderPage2.SetActive(false);
        
    }
    
    public void OpenFolderPage2()
    {
        CloseFolder.SetActive(false);
        FolderPage1.SetActive(false);
        FolderPage2.SetActive(true);
        source.PlayOneShot(soundPage);

    }


    
    void Start()
    {
       NormalFolder();
       
       source = gameObject.AddComponent<AudioSource>();

       soundPage = Resources.Load<AudioClip>("Audio/page flip");
    }

}
