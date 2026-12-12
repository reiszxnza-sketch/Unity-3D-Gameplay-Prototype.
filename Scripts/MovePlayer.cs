using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayer : MonoBehaviour
{
    // Variáveis
    private Rigidbody controller;
    public Animator anim;
    public float speed;
    public float root = 45;
    private Vector3 moveDirection;
    public float x;
    public float y;
    private float jumpForce;
    public bool isGrounded = false;
    [SerializeField] private LayerMask layer;
    public float areaCollision;
    [SerializeField] private Vector3 collisionPosition;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");

        transform.Rotate(new Vector3(0, mouseX * root *
            Time.deltaTime, 0));

        if(!isGrounded && controller.velocity.y < 0)
        {
            anim.SetBool("varPulo", false);
        }

        Mover();
    }

    private void Mover()
    {
        // Criar uma esfera no personagem para identificar o chão
        var groundCheck = Physics.OverlapSphere(transform.position
            + collisionPosition, areaCollision, layer);

        // Checar se está identificando o chão
        if(groundCheck.Length != 0)
        {
            x = Input.GetAxis("Horizontal");
            y = Input.GetAxis("Vertical");

            isGrounded = true;
        }
        else
        {
            anim.SetBool("varFrente", false);
            anim.SetBool("varTras", false);
            anim.SetBool("varEsq", false);
            anim.SetBool("varDir", false);

            isGrounded = false;
        }

        // Configurar o direcionador do personagem
        moveDirection = new Vector3(x, 0, y);

        // Qual animação vai executar a partir da mov
        if(x == 0 && y == 0)// Parado
        {
            anim.SetBool("varFrente", false);
            anim.SetBool("varTras", false);
            anim.SetBool("varEsq", false);
            anim.SetBool("varDir", false);
        }

        if(y > 0)// Frente
        {
            speed = 5.0f;
            anim.SetBool("varFrente", true);
            anim.SetBool("varTras", false);
            anim.SetBool("varEsq", false);
            anim.SetBool("varDir", false);
        }

        if(y < 0)// Atrás
        {
            speed = 2.0f;
            anim.SetBool("varFrente", false);
            anim.SetBool("varTras", true);
            anim.SetBool("varEsq", false);
            anim.SetBool("varDir", false);
        }

        if(x < 0 && y == 0)// Esquerda
        {
            speed = 2.0f;
            anim.SetBool("varFrente", false);
            anim.SetBool("varTras", false);
            anim.SetBool("varEsq", true);
            anim.SetBool("varDir", false);
        }

        if(x > 0 && y == 0)// Direita
        {
            speed = 2.0f;
            anim.SetBool("varFrente", false);
            anim.SetBool("varTras", false);
            anim.SetBool("varEsq", false);
            anim.SetBool("varDir", true);
        }
        
        // Configurar o direcionador com base no corpo do player
        moveDirection = transform.TransformDirection(moveDirection);

        // Configurar a locomoção do personagem
        transform.position += moveDirection * speed * Time.deltaTime;

        if (isGrounded && Input.GetButton("Jump"))
        {
            anim.SetBool("varPulo", true);

            Invoke("Pular", 0.5f);
        }
    }

    private void Pular()
    {
        jumpForce = 2.6f;
        controller.velocity = new Vector3(0f, jumpForce, 0f);

        anim.SetBool("varFrente", false);
        anim.SetBool("varTras", false);
        anim.SetBool("varEsq", false);
        anim.SetBool("varDir", false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(transform.position + collisionPosition,
            areaCollision);
    }
}

