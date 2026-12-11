using UnityEngine;

public class EstadoVerde : IEstadoSemafaro
{
    float timer = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        timer += Time.deltaTime;
        if (timer > 15f) 
        {
            //cambiar a Naranja
            semaforo.CambiarEstado(new EstadoAmbar());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(true, false, false);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer = 0.0f;
            semaforo.SetLuces(false, false, false);
    }
}
