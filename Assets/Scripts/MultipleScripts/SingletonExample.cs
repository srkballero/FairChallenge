using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SingletonExample : MonoBehaviour
{
    // A static variable shares a single value across all copies of the class.
    // If there were multiple IdleTimer scripts the Instance variable would have the same value in all of them
    static SingletonExample Instance;
    
    // Any public variable or function can be accessed by writing SingletonExample.Instance.*name of the variable*
    public float maxIdleTime; 
    // In the Editor, write the exact name of the scene you want to be loaded if the panel is idle for too long
    public string homeSceneName;

    private Vector3 lastMousePosition;
    private float idleTime;
    
    void Start()
    {
        // Structure used when defining a singleton, first test
        // if there is no value already "stored" in the Instance variable
        if(Instance == null)
        {
            // If there isn't, store a reference to this instance of the class
            // and tell Unity not to destroy this object when switching scenes
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If the value of Instance is not null then there is already an object with the SingletonExample
            // script assigned to it, so we need to destroy this one to ensure there are no conflicts
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        // Continuously count up, and only reset the timer if the
        // user interacts with any part of the screen
        idleTime += Time.deltaTime;

        if (AnyInput())
            idleTime = 0;

        // If the idleTime exceeds the defined maximum idle
        // time then go back to the home scene
        if (idleTime > maxIdleTime)
        {
            idleTime = 0;
            SceneManager.LoadScene(homeSceneName);
        }
    }

    private bool AnyInput()
    {
        // Any key or mouse button held, or any finger on the screen
        if (Input.anyKey || Input.touchCount > 0) 
            return true;

        // Checks if the cursor's current position is different from the previous frame,
        // meaning that the user moved it (useful for testing in the editor)
        bool moved = (Input.mousePosition - lastMousePosition).sqrMagnitude > 1f;
        lastMousePosition = Input.mousePosition;
        return moved;

    }
}
