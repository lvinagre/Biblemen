using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace com.lvinagre.utils
{
	/// <summary>
	/// Network class.
	/// Handle network uses.
	/// </summary>
	public class Ntw
	{
		/// <summary>
		/// The default timeout for http requets.
		/// </summary>
		const int defaultTimeout = 60;

		/// <summary>
		/// Gets a json from a URL and converts it to to an object given a type (T).
		/// </summary>
		/// <returns>Execute result action with the object on success or error action with a error message on failure.</returns>
		/// <param name="url">the URL to get the json from.</param>
		/// <param name="result">Action to be taken on successfully saving.</param>
		/// <param name="progress">Progress action to be executed while the download in in progress with the download progress value (float).</param>
		/// <param name="error">Action to be taken on failed saving.</param>
		/// <typeparam name="T">The type of object to be converted to.</typeparam>
		public static IEnumerator GetJson2Obj<T> (string url, Action<T> result, Action<float> progress, Action<String> error)
		{
			using (UnityWebRequest www = UnityWebRequest.Get (url)) {
				www.timeout = defaultTimeout;
				www.SendWebRequest ();

				while (!www.isDone && string.IsNullOrEmpty (www.error)) {
					progress (www.downloadProgress);
					yield return null;
				}
				
				if (!string.IsNullOrEmpty (www.error)) {
					error (www.error);
					yield break;
				}
				
				try {
					result (JsonUtility.FromJson<T> (www.downloadHandler.text));
				} catch (Exception e) {
					error (e.Message);
					yield break;
				}
			}
		}

		/// <summary>
		/// Gets a json from a URL and converts it to to an object given a type (T).
		/// </summary>
		/// <returns>Execute result action with the object on success or error action with a error message on failure.</returns>
		/// <param name="url">the URL to get the json from.</param>
		/// <param name="result">Action to be taken on successfully saving.</param>
		/// <param name="progress">Progress action to be executed while the download in in progress with the download progress value (float).</param>
		/// <param name="error">Action to be taken on failed saving.</param>
		/// <typeparam name="T">The type of object to be converted to.</typeparam>
		public static IEnumerator GetByteData (string url, Action<byte[]> result, Action<float> progress, Action<String> error)
		{
			using (UnityWebRequest www = UnityWebRequest.Get (url)) {
				www.timeout = defaultTimeout;
				www.SendWebRequest ();

				while (!www.isDone && string.IsNullOrEmpty (www.error)) {
					progress (www.downloadProgress);
					yield return null;
				}

				if (!string.IsNullOrEmpty (www.error)) {
					error (www.error);
					yield break;
				}

				try {
					result (www.downloadHandler.data);
				} catch (Exception e) {
					error (e.Message);
					yield break;
				}
			}
		}
	}
}