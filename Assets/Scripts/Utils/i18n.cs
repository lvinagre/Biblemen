using nl.DTT.LanguageManager.SceneObjects;
using nl.DTT.LanguageManager.Behaviours;
using nl.DTT.Utils.Enums;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace com.lvinagre.utils
{
	/// <summary>
	/// Localisation class.
	/// This is to be used with DTT - Dynamic Text Localisation.
	/// It has configs for English, Spanish and Portuguese.
	/// </summary>
	public class i18n
	{
		/// <summary>
		/// Control Manager first setup.
		/// </summary>
		static bool isSet = false;

		/// <summary>
		/// Setups the initial language from the device language.
		/// </summary>
		public static void SetupInitialLanguage ()
		{
			if (isSet)
				return;

			isSet = true;
			string userLang = Application.systemLanguage.ToString ();
			if (Regex.IsMatch (userLang.ToLower (), ".*en.*")) {
				LanguageManager.SetLanguage (Language.English);
			} else if (Regex.IsMatch (userLang.ToLower (), ".*es.*")) {
				LanguageManager.SetLanguage (Language.Spanish);
			} else if (Regex.IsMatch (userLang.ToLower (), ".*pt.*")) {
				LanguageManager.SetLanguage (Language.Portuguese);
			} else {
				LanguageManager.SetLanguage (Language.English);
			}
			LanguageManager.Instance.LoadTranslations ();
		}

		/// <summary>
		/// Set Language Manager / Game language from user's choice.
		/// </summary>
		/// <param name="language">Language to be used.</param>
		public static void SetLanguage (string language)
		{
			LanguageManager.SetLanguage ((Language)Enum.Parse (typeof(Language), language));
			LanguageManager.Instance.LoadTranslations ();
		}

		/// <summary>
		/// Retrieves a translation for a given map key.
		/// </summary>
		/// <returns>The string for the given key.</returns>
		/// <param name="key">Key to get the translation.</param>
		public static string GetString (string key)
		{
			return LanguageManager.GetTranslation (key);
		}
	}
}