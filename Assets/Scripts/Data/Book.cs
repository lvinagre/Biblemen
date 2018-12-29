using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Book data class.
	/// </summary>
	[System.Serializable]
	public class Book
	{
		/// <summary>
		/// The book abbreviated name.
		/// </summary>
		[SerializeField]
		string abbrev;

		/// <summary>
		/// The book name.
		/// </summary>
		[SerializeField]
		string name;

		/// <summary>
		/// The book chapters.
		/// </summary>
		[SerializeField]
		List<Chapter> chapters;

		/// <summary>
		/// Gets or sets the book abbreviated name.
		/// </summary>
		/// <value>The book abbreviated name</value>
		public string Abbrev {
			get { return this.abbrev; }
			set { this.abbrev = value; }
		}

		/// <summary>
		/// Gets or sets the book name.
		/// </summary>
		/// <value>The book name.</value>
		public string Name {
			get { return this.name; }
			set { this.name = value; }
		}

		/// <summary>
		/// Gets or sets the book chapters.
		/// </summary>
		/// <value>The list of chapters.</value>
		public List<Chapter> Chapters {
			get { return this.chapters; }
			set { this.chapters = value; }
		}

		/// <summary>
		/// Retrieve a chapter given its index.
		/// </summary>
		/// <returns>The given chapter.</returns>
		/// <param name="chapterNumber">Chapter index number.</param>
		public Chapter GetChapter (int chapterNumber)
		{
			return this.chapters [chapterNumber];
		}
	}
}