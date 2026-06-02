using UnityEngine;

public class ColetarOvo : MonoBehaviour
{
    [SerializeField] GameObject efeitoOvo;

    public AudioClip audioClip;
    private AudioSource audioSource;
    private bool coletou;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider colisao)
    {
        if (colisao.gameObject.tag == "Player" && coletou == false)
        {
            //Definir que coletou 
            coletou = true;

            //Incrementar ovo 
            CanvasGameMng.PainelTopo.IncrementarOvo();

            //Instanciar o efeito do ovo
            GameObject novoEfeito = Instantiate(efeitoOvo);
            novoEfeito.transform.position = transform.position;

            //Tocar o audio
            audioSource.PlayOneShot(audioClip);

            //Ocultar o sprite
            GetComponentInChildren<MeshRenderer>().enabled = false;
        }
    }
}
