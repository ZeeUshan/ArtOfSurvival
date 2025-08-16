using UnityEngine;

public class LoadingScreeb : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("TurnLoadingScreenOff",2f);
    }

    void TurnLoadingScreenOff()
    {
        this.gameObject.SetActive(false);
    }
}
