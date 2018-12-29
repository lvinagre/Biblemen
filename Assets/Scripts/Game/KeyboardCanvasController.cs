using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Bible text controller for the loading canvas.
	/// </summary>
	public class KeyboardCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The keyboard canvas' children tree.
		/// </summary>
		GameObject keyboardCanvasTree;

		/// <summary>
		/// The default keyboard canvas position.
		/// </summary>
		[SerializeField]
		Vector3 defaultPosition;

		/// <summary>
		/// Keyboard shown switch.
		/// </summary>
		bool isShown = false;

		/// <summary>
		/// The letter buttons.
		/// </summary>
		Transform letterButtons;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			keyboardCanvasTree = transform.Find ("KeyboardCanvasTree").gameObject;
			keyboardCanvasTree.transform.Find ("Fence").GetComponent<Button> ().onClick.AddListener (ToggleKeyboard);
			letterButtons = keyboardCanvasTree.transform.Find ("Viewport").transform.Find ("Letters");
			defaultPosition = keyboardCanvasTree.transform.position;
		}

		/// <summary>
		/// Keyboard canvas show/hide.
		/// </summary>
		/// <param name="show">If set to <c>true</c> show the canvas, hide it otherwise.</param>
		public void ShowKeyboard (bool show)
		{
			if (show) { 
				keyboardCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			} else {
				keyboardCanvasTree.transform.DOMove (defaultPosition, keyboardCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			}
			isShown = show;
		}

		/// <summary>
		/// Toogles the keyboard.
		/// </summary>
		void ToggleKeyboard ()
		{
			if (isShown) { 
				keyboardCanvasTree.transform.DOMove (defaultPosition, keyboardCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			} else {
				keyboardCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			}
			isShown = !isShown;
		}

		/// <summary>
		/// Disables the letters.
		/// </summary>
		public void DisableLetters ()
		{
			foreach (Transform letter in letterButtons.transform) {
				if (letter.GetComponent<Image> ().enabled)
					letter.GetComponent<Button> ().interactable = false;
			}
		}

		/// <summary>
		/// Disables the letters.
		/// </summary>
		public void EnableLetters ()
		{
			foreach (Transform letter in letterButtons.transform) {
				if (letter.GetComponent<Image> ().enabled)
					letter.GetComponent<Button> ().interactable = true;
			}
		}

		public void ResetLetters ()
		{
			foreach (Transform letter in letterButtons.transform) {
				letter.GetComponent<Image> ().enabled = true;
				letter.GetComponent<Button> ().interactable = true;
			}
		}
	}
}