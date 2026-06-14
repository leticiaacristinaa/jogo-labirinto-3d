using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TextMeshProUGUI textoRecordes;

    void Start()
    {
        float r1 = PlayerPrefs.GetFloat("recorde_Fase1", 0f);
        float r2 = PlayerPrefs.GetFloat("recorde_Fase2", 0f);
        float r3 = PlayerPrefs.GetFloat("recorde_Fase3", 0f);

        string t1 = r1 > 0 ? r1.ToString("F1") + "s" : "--";
        string t2 = r2 > 0 ? r2.ToString("F1") + "s" : "--";
        string t3 = r3 > 0 ? r3.ToString("F1") + "s" : "--";

        textoRecordes.text = "Fase 1: " + t1 + "   Fase 2: " + t2 + "   Fase 3: " + t3;
    }

    public void Jogar()
    {
        SceneManager.LoadScene("Fase1");
    }
}