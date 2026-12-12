using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchCam : MonoBehaviour
{
    // Vari�veis
    public Camera[] cameras;// Armazenar as cameras utilizadas
    public int numeroCameras;// Referencia a camera selecionada
    public int numeroMaximo;// Total de cameras utilizadas


    // Start is called before the first frame update
    void Start()
    {
        numeroMaximo = cameras.Length;
        numeroCameras = 1;// Referencia da c�mera selecionada

        // Para cada c�mera identificada dentro do invent�rio
        foreach(Camera obj in cameras)
        {
            // Selecionar a c�mera e desativar
            obj.gameObject.SetActive(false);
        }

        // Usar o index dentro da array para ativar uma das c�meras
        cameras[numeroCameras - 1].gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("q") && numeroCameras < numeroMaximo)
        {
            numeroCameras++;// Add +1 na vari�vel

            foreach(Camera obj in cameras)
            {
                obj.gameObject.SetActive(false);
            }
            cameras[numeroCameras - 1].gameObject.SetActive(true);
        }
        if(Input.GetKeyDown("q") && numeroCameras == numeroMaximo)
        {
            foreach(Camera obj in cameras)
            {
                obj.gameObject.SetActive(false);
            }
            cameras[numeroCameras - 1].gameObject.SetActive(true);

            numeroCameras = 0;
        }
    }
}

