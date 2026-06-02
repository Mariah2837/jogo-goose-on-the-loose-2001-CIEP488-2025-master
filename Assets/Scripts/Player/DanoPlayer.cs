using UnityEngine;
using UnityEngine.SocialPlatforms;

public class DanoPlayer : MonoBehaviour
{
    [SerializeField] int vida;
    [SerializeField] MoverPlayer moverPlayer;
    [SerializeField] GameObject efeitoDano;
    [SerializeField] GameObject efeitoMorte;

    public AudioClip audioClipDano;
    public AudioClip audioClipMorte;
    private AudioSource audioSource;
    [SerializeField] GameObject patoMorte;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Dano()
    {
        //Verificar se o jogo acabou
        if (CanvasGameMng.Instance.FimDeJogo == true) return;

        //Diminuir a vida
        vida--;

        //Tocar o audio
        audioSource.PlayOneShot(audioClipDano);

        //Atualizar UI vida
        CanvasGameMng.PainelVidaPlayer.AtualizarVidaUI(vida);

        //verificar se a vida acabou
        if (vida == 0)
        {

            MatarPlayer();
        }
        else 
        {
            GameObject novoEfeito = Instantiate(efeitoDano);
            novoEfeito.transform.position = transform.position;
        }
    }

    public void MatarPlayer()
    {
        vida = 0;

        GameObject novoEfeito = Instantiate(efeitoMorte);
        novoEfeito.transform.position = transform.position;

        // Tocar o audio
        audioSource.PlayOneShot(audioClipMorte);

        patoMorte.SetActive(false);
  

        //Atualizar UI vida
        CanvasGameMng.PainelVidaPlayer.AtualizarVidaUI(vida);

        //Game Over
        CanvasGameMng.PainelGameOver.GameOver();
    }
}
