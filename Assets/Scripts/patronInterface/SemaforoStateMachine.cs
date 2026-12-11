using UnityEngine;

public class SemaforoStateMachine : MonoBehaviour
{
    [SerializeField]
    public GameObject luzRoja, luzNaranja, luzVerde;

    IEstadoSemafaro estadoActualSemaforo;

    private void Start()
    {
        CambiarEstado(new EstadoRojo());
    }

    // Update is called once per frame
    void Update()
    {
        if (estadoActualSemaforo!=null)
        {
            estadoActualSemaforo.Ejecutar(this);
        }
    }

    public void CambiarEstado(IEstadoSemafaro nuevoEstado)
    {
        if (estadoActualSemaforo != null)
        {
            estadoActualSemaforo.Salir(this);
        }
        estadoActualSemaforo = nuevoEstado;
        estadoActualSemaforo.Entrar(this);  

    }

    public void SetLuces(bool verde, bool naranja, bool rojo)
    {
        luzVerde.SetActive(verde);
        luzRoja.SetActive(rojo);
        luzNaranja.SetActive(naranja);


    }
}
