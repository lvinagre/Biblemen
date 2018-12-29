using UnityEngine;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Guess controller.
	/// Control click from UI letters.
	/// </summary>
	public class GuessController : MonoBehaviour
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
		public void GuessLetter (string letters)
		{
			gameController.GameGuessWord (letters.ToCharArray ());
		}
	}
}