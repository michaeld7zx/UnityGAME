using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class nave : MonoBehaviour
{
    public Rigidbody player;
    public TMP_Text vida;
    public TMP_Text pontos;

    private int pontosValor = 0;
    private int vidaValor = 3;
    bool fim = false;

    void Start()
    {
        AtualizarUI();
    }
    void reinicio()
    {
        SceneManager.LoadScene("Nivel 1");
    }
    public void acabou()
    {
        fim = true;
        Invoke("reinicio", 5f);
        reinicio();
        Debug.Log("perdeuuu playboy!");
    }
    void Update()
    {
        player.AddForce(0, 0, 4);

        if (Keyboard.current.aKey.isPressed)
        {
            player.AddForce(-8, 0, 0);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            player.AddForce(8, 0, 0);
        }
        if (transform.position.y < 0)
        {
            Invoke("reinicio", 5f);
            acabou();
        }
    }

    private void OnCollisionEnter(Collision quem)
    {
        if (quem.collider.CompareTag("fim"))
        {
     
                SceneManager.LoadScene("fim");
          
        }
        if (quem.collider.CompareTag("obst"))
        {
            vidaValor--;
            if (vidaValor <= 0)
            {
                SceneManager.LoadScene("perdeu");
            }
            AtualizarUI();
        }
        if (quem.collider.CompareTag("Earth"))
        {
            SceneManager.LoadScene("passou");
        }
    }

    private void OnTriggerEnter(Collider qual)
    {
        if (qual.CompareTag("gem"))
        {
            transform.localScale -= new Vector3(0.1f, 0.1f, 0.1f);
            pontosValor += 10;
            AtualizarUI();
            Destroy(qual.gameObject);
        }
    }

    void AtualizarUI()
    {
        pontos.text = "Pontos: " + pontosValor;
        vida.text = "Vidas: " + vidaValor;
    }
}