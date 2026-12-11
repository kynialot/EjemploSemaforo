//L clase base de ñps estados 
// todos los estados tendran lo que dice aqui
//Es una plantilla de los estados

    public interface IEstadoSemafaro
    {
        void Entrar(SemaforoStateMachine semaforo);
        void Ejecutar(SemaforoStateMachine semaforo);
        void Salir(SemaforoStateMachine semaforo);



    }

