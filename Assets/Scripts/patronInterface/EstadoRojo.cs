using System.Threading;
using UnityEngine;

public class EstadoRojo : IEstadoSemafaro
{
    float timer = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        timer = timer + Time.deltaTime;
        if (timer > 10f) 
        {
            //cambiar a verde
            semaforo.CambiarEstado(new EstadoVerde());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, false, true);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer = 0.0f;
            semaforo.SetLuces(false, false, false);
    }
}