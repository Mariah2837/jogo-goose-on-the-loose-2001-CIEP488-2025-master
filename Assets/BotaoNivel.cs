using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BotaoNivel : MonoBehaviour
{
    [SerializeField] int idNivel;
    [SerializeField] GameObject cadeado;
    [SerializeField] Image imgOvoFinal;
    [SerializeField] Image imgGansoFinal;
    [SerializeField] Sprite[] sptsOvos;
    [SerializeField] Sprite[] sptsGanso;
    [SerializeField] TextMeshProUGUI txtNivel;
    private bool estaDesbloqueado;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Obter a info do botão bloqueado ou desbloqueado
        estaDesbloqueado = DBMng.ObterLevelDesbloqueado(idNivel);

        //verificar se está bloqueado
        cadeado.SetActive(!estaDesbloqueado);

        //Obter o ganso e o ovo final
        int iconeGansoFinal = DBMng.ObterGansoFinalLevel(idNivel);
        int iconeOvoFinal = DBMng.ObterOvoFinalLevel(idNivel);

        imgOvoFinal.gameObject.SetActive(!(iconeOvoFinal == 4 || iconeOvoFinal == 0));
        imgGansoFinal.gameObject.SetActive(!(iconeGansoFinal == 4 || iconeGansoFinal == 0));

        //Interromper o Start caso o level esteja bloqueado
        if (estaDesbloqueado == false) return;   

        //Colocar a imagem no sprite
        imgGansoFinal.sprite = sptsGanso[iconeGansoFinal];
        imgOvoFinal.sprite = sptsOvos[iconeOvoFinal];

        //Definir o texto do botão com o id do nivel
        txtNivel.text = $"{idNivel}";
    }
}
