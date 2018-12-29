using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Advertisements;

namespace com.lvinagre.utils
{
	/// <summary>
	/// Ads class.
	/// Handles advertisement/monetization related content.
	/// </summary>
	public class Ads
	{
		/// <summary>
		/// Initialize game ads. This is not required if the project is setup from the Editor.
		/// </summary>
		/// <param name="gameId">Game ID from Unity Monetization.</param>
		/// <param name="testMode">If set to <c>true</c>, uses test mode.</param>
		public static IEnumerator Initialize (string gameId, Action initializedAction)
		{    
			if (Advertisement.isSupported) {
				Advertisement.Initialize (gameId);
				yield return new WaitUntil (() => Advertisement.isInitialized);
				initializedAction ();
			} else {
				yield return null;
			}
		}

		/// <summary>
		/// Shows ads and handle callback.
		/// </summary>
		/// <param name="placementId">Placement identifier from Unity Monetization.</param>
		/// <param name="resultAction">Result action after ad.</param>
		public static void ShowAd (string placementId, Action<ShowResult> resultAction)
		{
			ShowOptions options = new ShowOptions ();
			options.resultCallback = resultAction;
			Advertisement.Show (placementId, options);
		}
	}
}