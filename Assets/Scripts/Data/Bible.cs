using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace com.lvinagre.biblemen
{
	/// <summary>
	/// Bible data class.
	/// </summary>
	[System.Serializable]
	public class Bible
	{
		/// <summary>
		/// The Bible books.
		/// </summary>
		[SerializeField]
		List<Book> books;

		/// <summary>
		/// Gets or sets the Bible books.
		/// </summary>
		/// <value>The list of books.</value>
		public List<Book> Books {
			get { return this.books; }
			set { this.books = value; }
		}

		/// <summary>
		/// Retrieve a boot given its index.
		/// </summary>
		/// <returns>The given book.</returns>
		/// <param name="bookNumber">Book index number.</param>
		public Book GetBook (int bookNumber)
		{
			return this.books [bookNumber];
		}
	}
}