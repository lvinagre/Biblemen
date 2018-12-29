using com.lvinagre.utils;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// End controller.
	/// Show Canvas when game ends.
	/// </summary>
	public class EndCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The error canvas' children tree.
		/// </summary>
		GameObject endCanvasTree;

		/// <summary>
		/// The verse.
		/// </summary>
		Text verse;

		/// <summary>
		/// The success sentence.
		/// </summary>
		Text successSentence;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			endCanvasTree = transform.Find ("EndCanvasTree").gameObject;
			verse = endCanvasTree.transform.Find ("Verse").GetComponent<Text> ();
			successSentence = endCanvasTree.transform.Find ("SuccessSentence").GetComponent<Text> ();
		}

		/// <summary>
		/// Sets the error and action.
		/// </summary>
		/// <param name="error">The error to show.</param>
		/// <param name="clickAction">Action to be executed on button click.</param>
		public void SetEndCanvas (string tmpVerse, string message)
		{
			verse.text = tmpVerse;
			successSentence.text = i18n.GetString ("key_endSuccess") + message;
		}

		/// <summary>
		/// Show the previous set error.
		/// </summary>
		public void DisplayCanvas (bool show)
		{
			if (show) {
				endCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			} else {
				endCanvasTree.transform.DOScale (Vector3.zero, endCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			}
		}
	}
}