using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Bible text controller for the loading canvas.
	/// </summary>
	public class LoadingCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The loading canvas' children tree.
		/// </summary>
		GameObject loadingCanvasTree;

		/// <summary>
		/// The bible text object.
		/// </summary>
		Text bibleText;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			loadingCanvasTree = transform.Find ("LoadingCanvasTree").gameObject;
			bibleText = loadingCanvasTree.transform.Find ("BibleText").GetComponent<Text> ();
		}

		/// <summary>
		/// Configure loading canvas and show/hide.
		/// </summary>
		/// <param name="show">If set to <c>true</c> show the canvas, hide it otherwise.</param>
		/// <param name="text">Text to be shown on BibleText object.</param>
		public void ShowLoadingCanvas (bool show, string text = "")
		{
			if (show) { 
				bibleText.text = text;
				if (loadingCanvasTree.transform.localScale.x == 0)
					loadingCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			} else {
				loadingCanvasTree.transform.DOScale (Vector3.zero, loadingCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			}
		}
	}
}