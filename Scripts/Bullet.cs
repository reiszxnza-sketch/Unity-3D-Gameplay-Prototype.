using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Vari�veis
    public Transform bulletPoint;// Ponto de origem
    public GameObject bulletPrefab;// Proj�til 
    public float bulletSpeed;// Velocidade

    // Update is called once per frame
    void Update()
    {
        // Checar se foi pressionado o bot�o esquerdo do mouse
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            // Instanciar a vari�vel "tiro" com o objeto bulletPrefab (projetil)
            var tiro = Instantiate(bulletPrefab);

            // Posicionar o disparo no ponto de origem
            tiro.transform.position = bulletPoint.position;

            // Impulsionar o disparo usando velocidade e dire��o
            tiro.GetComponent<Rigidbody>().velocity =
                bulletPoint.forward * bulletSpeed;

            // Destruir o tiro ap�s 5 segundos do disparo
            Destroy(tiro, 5);

        }
    }
}

