using UnityEngine;
using UnityEngine.UI;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Background controller.
	/// Handle random background.
	/// </summary>
	public class BackgroundController : MonoBehaviour
	{
		/// <summary>
		/// The backgrounds.
		/// </summary>
		[SerializeField]
		Sprite[] backgrounds;

		/// <summary>
		/// Sets a random background on Awake.
		/// </summary>
		void Awake ()
		{
			SetRandomBackground ();
		}

		/// <summary>
		/// Sets a random background.
		/// </summary>
		public void SetRandomBackground ()
		{
			GetComponent<Image> ().sprite = backgrounds [Random.Range (0, backgrounds.Length)];
		}
	}
}