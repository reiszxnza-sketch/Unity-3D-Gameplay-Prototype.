using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Variáveis
    public Transform bulletPoint;// Ponto de origem
    public GameObject bulletPrefab;// Projétil 
    public float bulletSpeed;// Velocidade

    // Update is called once per frame
    void Update()
    {
        // Checar se foi pressionado o botão esquerdo do mouse
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            // Instanciar a variável "tiro" com o objeto bulletPrefab (projetil)
            var tiro = Instantiate(bulletPrefab);

            // Posicionar o disparo no ponto de origem
            tiro.transform.position = bulletPoint.position;

            // Impulsionar o disparo usando velocidade e direção
            tiro.GetComponent<Rigidbody>().velocity =
                bulletPoint.forward * bulletSpeed;

            // Destruir o tiro após 5 segundos do disparo
            Destroy(tiro, 5);

        }
    }
}

