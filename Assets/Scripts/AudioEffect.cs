using UnityEngine;

public class AudioEffect : MonoBehaviour
{
    private static AudioEffect _instance;

    public static AudioEffect Instance { get { return _instance; } }


    private void Awake()
    {
       if( _instance == null )
        {
            //audioEffect._instance = this;

            






        }
       
    }
    


   
}
