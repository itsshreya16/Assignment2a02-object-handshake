using UnityEngine;

public class Caller : MonoBehaviour
{
    public Receiver receiver;   // MUST show in Inspector

    void Start()
    {
        Debug.Log("Hello Friend");

        if (receiver != null)
        {
            receiver.OnCalled();
        }
        else
        {
            Debug.LogError("Receiver not assigned!");
        }
    }
}
