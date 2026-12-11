using UnityEngine;

public class SemaforoEnum : MonoBehaviour
{
   public enum EstadoEnumSemaforo
    {
        enRojo,
        enVerde,
        enAmarillo
    }

    [SerializeField]
    EstadoEnumSemaforo estadoSemaforo = EstadoEnumSemaforo.enRojo;

    float timer = 0f;
    [SerializeField]
    GameObject luzRoja, luzVerde, luzNaranja;

    private void Start()
    {
        //poner luces rojo
        SetLuces(false, false, true);
    }

    void Update()
    {
        timer+= Time.deltaTime;
        switch(estadoSemaforo)
        {
            case EstadoEnumSemaforo.enRojo:
                EjecutarSemaforoRojo();
                break;
            case EstadoEnumSemaforo.enAmarillo:
                EjecutarSemaforoNaranja();
                //lo que hace el estado
                break;
            case EstadoEnumSemaforo.enVerde:
                EjecutarSemaforoverde();
                break;
        }
    }

  
    void SetLuces(bool verde, bool naranja, bool rojo)
    {
        luzVerde.SetActive(verde);
        luzRoja.SetActive(rojo);
        luzNaranja.SetActive(naranja);


    }

    void EjecutarSemaforoRojo()
    {
        if (timer > 10f)
        { // Poner luz verde
            estadoSemaforo = EstadoEnumSemaforo.enRojo;
            SetLuces (true, false, false);
            timer = 0.0f;
        }

    }
     void EjecutarSemaforoNaranja()
    {
        if (timer > 2f)
        { // Poner luz verde
            estadoSemaforo = EstadoEnumSemaforo.enAmarillo;
            SetLuces (false, false, true);
            timer = 0.0f;
        }

    }

    void EjecutarSemaforoverde()
    {
        if (timer > 15f)
        { // Poner luz verde
            estadoSemaforo = EstadoEnumSemaforo.enVerde;
            SetLuces(false, true, false);
            timer = 0.0f;
        }

    }
}
