using UnityEngine;
using UnityEngine.InputSystem.DualShock.LowLevel;

public class CreadorObjetp : MonoBehaviour
{
    [SerializeField]
    GameObject PrefabsReference;
    GameObject pelotaActual;

    void Start()
    {
       pelotaActual = CreadorPelota(Vector3.zero);
    }

    GameObject CreadorPelota(Vector3 position)
    {
        GameObject pelotaTemp = Instantiate(PrefabsReference, position, Quaternion.identity);
        // Leantween.scale(pelotaTemp, Vector3.zero, 0.0f);
        //Leantween.scale(pelotaTemp, Vector3.one, 0.25f.setEaseInElastic);

        return pelotaTemp;
    }


    void Update()
    {
       

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        pelotaActual.SetActive(false);
        if (Physics.Raycast(ray, out hit))
        {
            pelotaActual.transform.position = hit.point + Vector3.up * 0.47f;
            if (Input.GetMouseButtonUp(0))
            {
                CreadorPelota(pelotaActual.transform.position);
            }
        }
       
        pelotaActual.SetActive(true);
    }
}
