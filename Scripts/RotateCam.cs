using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateCam : MonoBehaviour
{
    // Eixos a serem utilizados, sensibilidade de rotação
    // e angulo de rotação em vertical
    float mouseX, mouseY, sensi = 10.0f, xRotation;

    // Referência do personagem
    public Transform player;


    // Start is called before the first frame update
    void Start()
    {
        // Travar o mouse na tela assim que o jogo começar
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Pegar os eixos de rotação, aplicar sensibilidade e "estabilizar"
        mouseX = Input.GetAxis("Mouse X") * sensi * Time.deltaTime;// Horizontal
        mouseY = Input.GetAxis("Mouse Y") * sensi * Time.deltaTime;// Vertical


        player.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}

