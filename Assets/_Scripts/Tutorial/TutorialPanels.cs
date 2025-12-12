using UnityEngine;

public class TutorialPanels : MonoBehaviour
{

    [SerializeField] private GameObject painelTutorialInicial;
    private GameObject painelTutorialInicialBackground;

    [SerializeField] private GameObject painelTutorialVoce;
    private GameObject painelTutorialVoceBackground;

    [SerializeField] private GameObject painelTutorialComandos;
    private GameObject painelTutorialComandosBackground;

    [SerializeField] private GameObject painelTutorialBotaoRun;
    private GameObject painelTutorialBotaoRunBackground;

    [SerializeField] private GameObject painelTutorialObjetivo;
    private GameObject painelTutorialObjetivoBackground;

    [SerializeField] private GameObject playerImage;
    void Start()
    {
        // Inicializa os painéis de tutorial e seus backgrounds mas tem que deixar como filhos para manter a hierarquia organizada
        painelTutorialInicialBackground = painelTutorialInicial.transform.GetChild(0).gameObject;
        painelTutorialVoceBackground = painelTutorialVoce.transform.GetChild(0).gameObject;
        painelTutorialComandosBackground = painelTutorialComandos.transform.GetChild(0).gameObject;
        painelTutorialBotaoRunBackground = painelTutorialBotaoRun.transform.GetChild(0).gameObject;
        painelTutorialObjetivoBackground = painelTutorialObjetivo.transform.GetChild(0).gameObject;
    }

    public void abrirTutorialVoce()
    {
        painelTutorialInicial.SetActive(false);
        painelTutorialInicialBackground.SetActive(false);

        painelTutorialVoce.SetActive(true);
        painelTutorialVoceBackground.SetActive(true);
    }

    public void abrirTutorialObjetivo()
    {
        painelTutorialVoce.SetActive(false);
        playerImage.SetActive(false);
        painelTutorialVoceBackground.SetActive(false);

        painelTutorialObjetivo.SetActive(true);
        painelTutorialObjetivoBackground.SetActive(true);
    }


    public void abrirTutorialComandos()
    {
        painelTutorialObjetivo.SetActive(false);
        painelTutorialObjetivoBackground.SetActive(false);

        painelTutorialComandos.SetActive(true);
        painelTutorialComandosBackground.SetActive(true);
    }

    public void abrirTutorialBotaoRun()
    {
        painelTutorialComandos.SetActive(false);
        painelTutorialComandosBackground.SetActive(false);


        painelTutorialBotaoRun.SetActive(true);
        painelTutorialBotaoRunBackground.SetActive(true);
    }

    public void fecharTutorial()
    {
        painelTutorialBotaoRun.SetActive(false);
        painelTutorialBotaoRunBackground.SetActive(false);
    }

}
