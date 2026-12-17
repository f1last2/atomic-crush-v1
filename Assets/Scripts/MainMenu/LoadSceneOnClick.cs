using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Bouton « Commencer » : ouvre le niveau en cours.</summary>
public class LoadSceneOnClick : MonoBehaviour {

	[SerializeField] Text PlayText;
	public AppController appController;


    void Start()
    {
		appController = FindObjectOfType<AppController>();

        PlayText.text = "COMMENCER";
    }

    public void LoadByIndex() 
	{
		int scene = appController.ACTUAL_LEVEL + 1;
		if (scene >= SceneManager.sceneCountInBuildSettings) scene = 2; // ancienne sauvegarde hors limites
		appController.ACTUAL_LEVEL = scene - 1;
		SceneManager.LoadScene(scene);
	} 
}
