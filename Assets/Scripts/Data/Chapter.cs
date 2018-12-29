using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Chapter data class.
	/// </summary>
	[System.Serializable]
	public class Chapter
	{
		/// <summary>
		/// The verses from the chapter.
		/// </summary>
		[SerializeField]
		List<string> verses;

		/// <summary>
		/// Gets or sets the chapter verses.
		/// </summary>
		/// <value>The chapter verses.</value>
		public List<string> Verses {
			get { return this.verses; }
			set { this.verses = value; }
		}

		/// <summary>
		/// Retrieve a verse given its index.
		/// </summary>
		/// <returns>The given verse.</returns>
		/// <param name="verseNumber">Verse index number.</param>
		public string GetVerse (int verseNumber)
		{
			return this.verses [verseNumber];
		}
	}
}