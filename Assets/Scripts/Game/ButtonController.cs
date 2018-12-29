using com.lvinagre.utils;
using UnityEngine;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Button controller.
	/// Control click from UI buttons.
	/// </summary>
	public class ButtonController : MonoBehaviour
	{
		/// <summary>
		/// Reference for Game Controller
		/// </summary>
		GameController gameController;

		/// <summary>
		/// Fill the Game Controller reference.
		/// </summary>
		void Awake ()
		{
			gameController = GameObject.Find ("GameController").GetComponent<GameController> ();
		}

		/// <summary>
		/// Loads a level with loading and delay.
		/// </summary>
		/// <param name="level">Level to load.</param>
		public void LoadLevelWithLoadingAndDelay (string level)
		{
			gameController.transform.Find ("bgSound").GetComponent<AudioSource> ().Stop ();
			GameObject.Find ("LoadingCanvas").GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (true, gameController.ShowRandomBibleVerse ());
			StartCoroutine (LevelLoader.LoadLevel (level, gameController.loadingDelay));
		}
	}
}