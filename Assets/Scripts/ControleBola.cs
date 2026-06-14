using UnityEngine;
using UnityEngine.InputSystem;

public class ControleBola : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontal = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontal = 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            vertical = 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            vertical = -1f;

        Vector3 movimento = new Vector3(horizontal, 0f, vertical);
        rb.AddForce(movimento * GameManager.velocidadeAtual * 10f);

        // Limita velocidade máxima
        if (rb.linearVelocity.magnitude > GameManager.velocidadeAtual)
            rb.linearVelocity = rb.linearVelocity.normalized * GameManager.velocidadeAtual;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Saida"))
            GameManager.instancia.ConcluirFase();
    }
}