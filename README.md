# Labirinto 3D

Jogo de labirinto em perspectiva top-down desenvolvido com Unity 6. Controle uma bola pelos corredores, encontre a saída e avance pelas fases com dificuldade crescente.

**Autora:** Leticia — Engenharia de Software, Uni-FACEF

---

## Sumário

- [Sobre o jogo](#sobre-o-jogo)
- [Como jogar](#como-jogar)
- [Screenshots](#screenshots)
- [Gameplay](#gameplay)
- [Funcionalidades](#funcionalidades)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Como executar](#como-executar)

---

## Sobre o jogo

Labirinto 3D é um puzzle de navegação em três fases onde o jogador controla uma esfera azul vista de cima. O objetivo é simples: encontrar a saída verde no menor tempo possível. A cada fase o labirinto fica maior, os caminhos mais enganosos e a bola responde mais rápido aos comandos — tornando o controle progressivamente mais desafiador.

O projeto foi desenvolvido inteiramente com primitivos nativos do Unity (cubos, esferas e planos), sem nenhum asset externo.

> **Engine:** Unity 6.3 LTS (6000.3.11f1)  
> **Linguagem:** C#  
> **Input:** Unity Input System (novo sistema)

---

## Como jogar

```
W  ou  ↑    →   Mover para frente
S  ou  ↓    →   Mover para trás
A  ou  ←    →   Mover para a esquerda
D  ou  →    →   Mover para a direita
R           →   Reiniciar a fase atual
```

Chegue ao cubo verde para avançar de fase. Ao completar as 3 fases a tela de vitória é exibida com todos os seus tempos.

---

## Screenshots

**Menu principal**

![Menu](screenshots/menu.png)

**Fase 1 — labirinto inicial**

![Fase 1](screenshots/fase1.png)

**Fase 3 — labirinto avançado**

![Fase 3](screenshots/fase3.png)

---

## Gameplay

Vídeo completo com menu, as 3 fases e tela de vitória:

[![Assistir gameplay](https://img.youtube.com/vi/qTdjsJxejf4/0.jpg)](https://www.youtube.com/watch?v=qTdjsJxejf4)

---

## Funcionalidades

### 1. Sistema de fases com timer e recordes

Cada fase registra o tempo que o jogador levou para encontrar a saída. Ao tocar no cubo verde, o tempo é comparado ao recorde anterior salvo com `PlayerPrefs` — se for melhor, o recorde é atualizado. Os três recordes ficam visíveis no menu principal para motivar o jogador a melhorar.

A progressão entre fases é automática via `SceneManager.LoadScene`, usando o índice da cena atual mais um. Ao terminar a Fase 3, a cena de vitória é carregada.

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public TextMeshProUGUI textoTimer;
    public TextMeshProUGUI textoRecorde;
    public GameObject painelConcluido;

    private float timer = 0f;
    private bool contando = true;
    private string chaveRecorde;

    public static float[] velocidadesPorFase = { 5f, 8f, 12f };
    public static float velocidadeAtual = 5f;

    void Awake()
    {
        instancia = this;
        int fase = SceneManager.GetActiveScene().buildIndex - 1;
        if (fase >= 0 && fase < velocidadesPorFase.Length)
            velocidadeAtual = velocidadesPorFase[fase];
    }

    void Start()
    {
        chaveRecorde = "recorde_" + SceneManager.GetActiveScene().name;
        float recorde = PlayerPrefs.GetFloat(chaveRecorde, 0f);
        textoRecorde.text = recorde > 0 ? "Recorde: " + recorde.ToString("F1") + "s" : "Sem recorde";
    }

    void Update()
    {
        if (!contando) return;
        timer += Time.deltaTime;
        textoTimer.text = "Tempo: " + timer.ToString("F1") + "s";
    }

    public void ConcluirFase()
    {
        contando = false;
        painelConcluido.SetActive(true);

        float recorde = PlayerPrefs.GetFloat(chaveRecorde, Mathf.Infinity);
        if (timer < recorde)
            PlayerPrefs.SetFloat(chaveRecorde, timer);

        int proximaFase = SceneManager.GetActiveScene().buildIndex + 1;
        if (proximaFase < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(proximaFase);
        else
            SceneManager.LoadScene("Vitoria");
    }

    public void Reiniciar() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void IrParaMenu() => SceneManager.LoadScene("Menu");
}
```

**Resultado em jogo:**

![Timer e recordes](screenshots/timer_recorde.png)

---

### 2. Dificuldade progressiva por velocidade da bola

A velocidade da bola aumenta automaticamente a cada fase sem nenhuma configuração manual. O `GameManager` lê o índice da cena atual no `Awake` e define a velocidade correspondente em um array estático: Fase 1 recebe `5f`, Fase 2 `8f` e Fase 3 `12f`.

O script `ControleBola` aplica `AddForce` no `Rigidbody` usando esse valor e limita a velocidade máxima com `rb.linearVelocity.magnitude` para evitar que a bola passe pelas paredes em alta velocidade.

```csharp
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
        rb.AddForce(movimento * GameManager.velocidadeAtual);

        // Limita velocidade máxima para evitar atravessar paredes
        if (rb.linearVelocity.magnitude > GameManager.velocidadeAtual)
            rb.linearVelocity = rb.linearVelocity.normalized * GameManager.velocidadeAtual;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Saida"))
            GameManager.instancia.ConcluirFase();
    }
}
```

**Resultado em jogo:**

### Fase 1:
![Velocidade progressiva fase 1](screenshots/velocidade_fase_1.gif)

### Fase 3:
![Velocidade progressiva fase 1](screenshots/velocidade_fase_3.gif)

---

## Estrutura do projeto

```
Assets/
  Scenes/
    Menu.unity
    Fase1.unity
    Fase2.unity
    Fase3.unity
    Vitoria.unity
  Scripts/
    ControleBola.cs
    GameManager.cs
    MenuManager.cs
    VitoriaManager.cs
  Materials/
    MatChao.mat
    MatParede.mat
    MatBola.mat
    MatSaida.mat
  Audio/
    musica_menu.mp3
```

---

## Como executar

**Pré-requisito:** Unity 6.3 LTS ou superior

```bash
git clone https://github.com/SEU_USUARIO/labirinto-3d.git
```

1. Abra o Unity Hub
2. Clique em **Open** e selecione a pasta clonada
3. Aguarde a importação terminar
4. Abra a cena `Assets/Scenes/Menu.unity`
5. Pressione **Play**

Nenhum pacote ou asset externo precisa ser instalado. O projeto usa apenas recursos nativos do Unity.