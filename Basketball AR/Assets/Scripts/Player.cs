using UnityEngine;


public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 analogicoEsquerdo = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.Touch);
        Debug.Log(analogicoEsquerdo);

        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            Debug.Log("Botão A pressionado!");
        }
    }
}
