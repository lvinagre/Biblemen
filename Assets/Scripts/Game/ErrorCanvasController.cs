using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Error controller.
	/// Show unhandlable error and execute actions.
	/// </summary>
	public class ErrorCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The error canvas' children tree.
		/// </summary>
		GameObject errorCanvasTree;

		/// <summary>
		/// The error text object.
		/// </summary>
		Text errorText;

		/// <summary>
		/// The error button.
		/// </summary>
		Button errorButton;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			errorCanvasTree = transform.Find ("ErrorCanvasTree").gameObject;
			errorText = errorCanvasTree.transform.Find ("ErrorText").GetComponent<Text> ();
			errorButton = errorCanvasTree.transform.Find ("ErrorButton").GetComponent<Button> ();
		}

		/// <summary>
		/// Sets the error and action.
		/// </summary>
		/// <param name="error">The error to show.</param>
		/// <param name="clickAction">Action to be executed on button click.</param>
		public void SetError (string error, UnityAction clickAction)
		{
			errorText.text = error;
			errorButton.onClick.AddListener (clickAction);
		}

		/// <summary>
		/// Show the previous set error.
		/// </summary>
		public void DisplayError (bool show)
		{
			if (show) {
				errorCanvasTree.GetComponent<DOTweenAnimation> ().DORestart ();
			} else {
				errorCanvasTree.transform.DOScale (Vector3.zero, errorCanvasTree.GetComponent<DOTweenAnimation> ().duration);
			}
		}
	}
}