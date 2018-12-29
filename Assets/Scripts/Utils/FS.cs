using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace com.lvinagre.utils
{
	/// <summary>
	/// Filesystem class.
	/// Handle files on disk.
	/// </summary>
	public class FS
	{
		/// <summary>
		/// Check if a file exists.
		/// </summary>
		/// <returns><c>true</c> if  file exists, <c>false</c> otherwise.</returns>
		/// <param name="filename">the file to check.</param>
		public static bool FileExists (String filename)
		{
			if (File.Exists (filename))
				return true;

			return false;
		}

		/// <summary>
		/// Loads a json file to an object given a type (T).
		/// </summary>
		/// <returns>Execute result action with the object on success or error action with a error message on failure.</returns>
		/// <param name="filename">the filename to converts from.</param>
		/// <param name="result">Action to be taken on successful conversion.</param>
		/// <param name="error">Action to be taken on conversion's failure.</param>
		/// <typeparam name="T">The type of object to be converted to.</typeparam>
		public static IEnumerator LoadJsonFile2Obj<T> (String filename, Action<T> result, Action<String> error)
		{
			T tmpObj;
			if (FileExists (filename)) {
				using (StreamReader sr = new StreamReader (filename, System.Text.Encoding.UTF8)) {
					try {
						tmpObj = JsonUtility.FromJson<T> (sr.ReadToEnd ());
					} catch (Exception e) {
						error (e.Message);
						yield break;
					}
				}
				result (tmpObj);
				yield return null;
			} else {
				error (filename + " not found.");
				yield break;
			}
		}

		/// <summary>
		/// Saves an object given a type (T) to a json file. 
		/// </summary>
		/// <returns>Execute result action with the file name on success or error action with a error message on failure.</returns>
		/// <param name="obj">The object to convert from.</param>
		/// <param name="filename">the filename to save to.</param>
		/// <param name="result">Action to be taken on successfully saving.</param>
		/// <param name="error">Action to be taken on failed saving.</param>
		/// <typeparam name="T">The type of object to be converted from.</typeparam>
		public static IEnumerator SaveObj2JsonFile<T> (T obj, String filename, Action<String> result, Action<String> error)
		{
			using (StreamWriter sw = new StreamWriter (filename, false, System.Text.Encoding.UTF8)) {
				try {
					sw.Write (JsonUtility.ToJson (obj));
				} catch (Exception e) {
					error (e.Message);
					yield break;
				}
			}
			result (filename);
			yield return null;
		}

		/// <summary>
		/// Saves data to file. 
		/// </summary>
		/// <returns>Execute result action with the file name on success or error action with a error message on failure.</returns>
		/// <param name="filename">the filename to save to.</param>
		/// <param name="result">Action to be taken on successfully saving.</param>
		/// <param name="error">Action to be taken on failed saving.</param>
		public static IEnumerator SaveByteData2File (byte[] data, String filename, Action<String> result, Action<String> error)
		{
			try {
				File.WriteAllBytes (filename, data);
			} catch (Exception e) {
				error (e.Message);
				yield break;
			}
			result (filename);
			yield return null;
		}
	}
}