using com.lvinagre.utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Bootstrap controller.
	/// Controls game initialization.
	/// </summary>
	public class BootstrapController : MonoBehaviour
	{
		/// <summary>
		/// Reference for Game Controller
		/// </summary>
		GameController gameController;

		/// <summary>
		/// The canvas references.
		/// </summary>
		GameObject errorCanvas, loadingCanvas;

		/// <summary>
		/// Set up initial language and fill the Game Controller reference.
		/// </summary>
		void Start ()
		{
			i18n.SetupInitialLanguage ();
			gameController = GameObject.Find ("GameController").GetComponent<GameController> ();
			errorCanvas = GameObject.Find ("ErrorCanvas");
			loadingCanvas = GameObject.Find ("LoadingCanvas");
		}

		/// <summary>
		/// Bootstrap Game based on user selection.
		/// 1 - Set game language
		/// 2 - Load Bible (look for local file. If not, try to get from network)
		/// </summary>
		/// <param name="language">Language to be used in-game.</param>
		public void BootstrapGame (string language)
		{
			i18n.SetLanguage (language);
			// Enable loading screen
			loadingCanvas.GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (true);
			StartCoroutine (
				FS.LoadJsonFile2Obj<Bible> (
					Application.persistentDataPath + "/" + i18n.GetString ("key_bookFileName"),
					fsLoadResult => {
						gameController.bible = fsLoadResult;
						loadingCanvas.GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (true, gameController.ShowRandomBibleVerse ());
						StartCoroutine (LevelLoader.LoadLevel ("Start", gameController.loadingDelay));
					},
					fsLoadError => {
						StartCoroutine (
							Ntw.GetJson2Obj<Bible> (
								"https://gitlab.com/lvinagre/BibleMen/raw/master/Assets/Books/" + i18n.GetString ("key_bookFileName"),
								ntwResult => {
									gameController.bible = ntwResult;
									loadingCanvas.GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (true, gameController.ShowRandomBibleVerse ());
									StartCoroutine (
										FS.SaveObj2JsonFile<Bible> (
											ntwResult,
											Application.persistentDataPath + "/" + i18n.GetString ("key_bookFileName"),
											fsSaveResult => {
												StartCoroutine (LevelLoader.LoadLevel ("Start", gameController.loadingDelay));
											},
											error => {
												StartCoroutine (LevelLoader.LoadLevel ("Start", gameController.loadingDelay));
											}
										)
									);
								},
								ntwProgress => {
									loadingCanvas.GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (true, System.String.Format ("{0:0.##} %", ntwProgress * 100));
								},
								ntwError => {
									errorCanvas.GetComponent<ErrorCanvasController> ().SetError (
										i18n.GetString ("key_error_bibleLoading"),
										() => {
											loadingCanvas.GetComponent<LoadingCanvasController> ().ShowLoadingCanvas (false);
											errorCanvas.GetComponent<ErrorCanvasController> ().DisplayError (false);
										}
									);
									errorCanvas.GetComponent<ErrorCanvasController> ().DisplayError (true);
								}
							)
						);
					}
				)
			);
		}
	}
}