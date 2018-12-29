using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Advertisement controller.
	/// Handle ads canvas and execute actions.
	/// </summary>
	public class AdsCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The ads canvas' children tree.
		/// </summary>
		GameObject adsCanvasTree;

		/// <summary>
		/// The view ads button.
		/// </summary>
		Button viewButton;

		/// <summary>
		/// The bible button.
		/// </summary>
		Button bibleButton;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			adsCanvasTree = transform.Find ("AdsCanvasTree").gameObject;
			viewButton = adsCanvasTree.transform.Find ("ViewAdButton").GetComponent<Button> ();
			bibleButton = adsCanvasTree.transform.Find ("Bible").GetComponent<Button> ();
		}

		/// <summary>
		/// Show the previous set error.
		/// </summary>
		public void DisplayAds (bool show, UnityAction viewButtonAction = null, UnityAction bibleButtonAction = null)
		{
			if (viewButtonAction == null) {
				viewButton.onClick.RemoveAllListeners ();
				viewButton.interactable = false;
			} else {
				viewButton.onClick.AddListener (viewButtonAction);
				viewButton.interactable = true;
			}
			

			if (bibleButtonAction == null) {
				bibleButton.onClick.RemoveAllListeners ();
				bibleButton.interactable = false;
			} else {
				bibleButton.onClick.AddListener (bibleButtonAction);
				bibleButton.interactable = true;
			}
			
			if (show) {
				adsCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			} else {
				adsCanvasTree.transform.DOScale (Vector3.zero, adsCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			}
		}
	}
}