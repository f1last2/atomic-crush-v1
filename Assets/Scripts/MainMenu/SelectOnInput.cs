using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Sélectionne le premier bouton du menu quand on utilise le clavier.</summary>
public class SelectOnInput : MonoBehaviour {

	public EventSystem eventSystem;
	public GameObject selectedObject;

	private bool buttonSelected;
	
	void Update () {
        // Check for arrow keys too.
		if (Input.GetAxisRaw("Vertical") != 0 && buttonSelected == false)
		{
			eventSystem.SetSelectedGameObject(selectedObject);
			buttonSelected = true;
		}
	}

	private void OnDisable() 
	{
		buttonSelected = false;
	}
}
