using UnityEngine;

public class SemaforoSimple : MonoBehaviour
{
    [SerializeField]
    GameObject redLight;
    [SerializeField]
    GameObject OrangeLight;
    [SerializeField]
    GameObject GreenLight;

    float contador = 0f;

    void Start()
    {
        EncenderLuces(false, false, true);
    }

    void EncenderLuces(bool greenStatus, bool orangeStatus, bool redStatus)
    {
        redLight.SetActive(redStatus);
        OrangeLight.SetActive(orangeStatus);
        GreenLight.SetActive(greenStatus);
    }

    void Update()
    {
        contador += Time.deltaTime;

        if (contador >= 10f && redLight.activeSelf == true) { 
          EncenderLuces(true, false, false);
            contador = 0f; 
        }
        if (contador >= 15f && GreenLight.activeSelf == true) 
        {
            EncenderLuces(false,true, false);   
            contador = 0f;
        }
        if (contador >= 2.0f && OrangeLight.activeSelf == true) 
        {
            EncenderLuces(false, false, true );
            contador = 0f;
        }

    }
}
