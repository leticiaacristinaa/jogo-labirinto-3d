using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;
    public GameObject painelConcluido;
    public TextMeshProUGUI textoTimer;
    public TextMeshProUGUI textoRecorde;

    private float timer = 0f;
    private bool contando = true;
    private string chaveRecorde;

    // Velocidade aumenta a cada fase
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
        if (recorde > 0)
            textoRecorde.text = "Recorde: " + recorde.ToString("F1") + "s";
        else
            textoRecorde.text = "Sem recorde";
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

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrParaMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}