using UnityEngine;

public class ChavePortao : MonoBehaviour
{
    [SerializeField] Fechadura fechaduraPortao;
    [SerializeField] GameObject efeitoChave;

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
            //Informo que peguei a chave do portao
            fechaduraPortao.ColetouChave();

            GameObject novoEfeito = Instantiate(efeitoChave);
            novoEfeito.transform.position = transform.position;

            //Tocar o audio
            audioSource.PlayOneShot(audioClip);

            //Ocultar o sprite
            GetComponentInChildren<MeshRenderer>().enabled = false;
        }
    }
}
