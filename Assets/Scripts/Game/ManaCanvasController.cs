using com.lvinagre.utils;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Mana Canvas controller.
	/// Handle amount counting and animations.
	/// </summary>
	public class ManaCanvasController : MonoBehaviour
	{
		/// <summary>
		/// The mana amount text.
		/// </summary>
		Text manaAmountText, manaError;

		/// <summary>
		/// The animated arrows
		/// </summary>
		DOTweenAnimation arrowUp, arrowDown;

		/// <summary>
		/// Find the references for the objects on start.
		/// </summary>
		void Awake ()
		{
			GameObject manaCanvasTree = transform.Find ("ManaCanvasTree").gameObject;
			manaAmountText = manaCanvasTree.transform.Find ("ManaAmountText").GetComponent<Text> ();
			manaError = manaCanvasTree.transform.Find ("ManaError").GetComponent<Text> ();
			arrowUp = manaCanvasTree.transform.Find ("AnimArrowUp").GetComponent<DOTweenAnimation> ();
			arrowDown = manaCanvasTree.transform.Find ("AnimArrowDown").GetComponent<DOTweenAnimation> ();
		}

		/// <summary>
		/// Updates mana amount on screen.
		/// </summary>
		/// <param name="amount">Current mana amount.</param>
		public void SetManaAmount (string amount)
		{
			manaAmountText.text = amount;
		}

		/// <summary>
		/// Animates the arrow up.
		/// </summary>
		public void AnimateArrowUp ()
		{
			arrowUp.DORestart ();
		}

		/// <summary>
		/// Animates the arrow down.
		/// </summary>
		public void AnimateArrowDown ()
		{
			arrowDown.DORestart ();
		}

		public void SetError (bool show)
		{
			if (show) {
				manaError.enabled = true;
			} else {
				manaError.enabled = false;
			}
			
		}
	}
}