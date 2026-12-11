using UnityEngine;

public class EstadoAmbar : IEstadoSemafaro
{
    float timer = 0f;
    public void Ejecutar(SemaforoStateMachine semaforo)
    {
        timer += Time.deltaTime;
        if (timer > 2f)
        {
            //cambiar a Naranja
            semaforo.CambiarEstado(new EstadoRojo());
        }
    }

    public void Entrar(SemaforoStateMachine semaforo)
    {
        semaforo.SetLuces(false, true, false);
    }

    public void Salir(SemaforoStateMachine semaforo)
    {
        timer = 0.0f;
        semaforo.SetLuces(false, false, false);
    }
}
